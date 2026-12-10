using CoffeeShop.Models;
using MySqlConnector;

namespace CoffeeShop.Services;

public sealed class UserRepository : IUserRepository
{
    private const string SelectColumns =
        "user_id, login, password_hash, role, full_name, is_blocked, failed_attempts, created_at";

    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<UserAccount?> GetByLoginAsync(string login)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {SelectColumns} FROM users WHERE login = @login";
        command.Parameters.AddWithValue("@login", login);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadUser(reader) : null;
    }

    public async Task<List<UserAccount>> GetAllAsync()
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {SelectColumns} FROM users ORDER BY user_id";
        await using var reader = await command.ExecuteReaderAsync();
        var users = new List<UserAccount>();
        while (await reader.ReadAsync())
        {
            users.Add(ReadUser(reader));
        }
        return users;
    }

    public async Task<int> RegisterFailureAsync(int userId)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using (var update = connection.CreateCommand())
        {
            update.CommandText = "UPDATE users SET failed_attempts = LEAST(failed_attempts + 1, 3) WHERE user_id = @id";
            update.Parameters.AddWithValue("@id", userId);
            await update.ExecuteNonQueryAsync();
        }
        await using var select = connection.CreateCommand();
        select.CommandText = "SELECT failed_attempts FROM users WHERE user_id = @id";
        select.Parameters.AddWithValue("@id", userId);
        return Convert.ToInt32(await select.ExecuteScalarAsync());
    }

    public Task BlockAsync(int userId) =>
        ExecuteUpdateAsync("UPDATE users SET is_blocked = 1, failed_attempts = 3 WHERE user_id = @id", userId);

    public Task ResetAttemptsAsync(int userId) =>
        ExecuteUpdateAsync("UPDATE users SET failed_attempts = 0 WHERE user_id = @id", userId);

    public Task UnblockAsync(int userId) =>
        ExecuteUpdateAsync("UPDATE users SET is_blocked = 0, failed_attempts = 0 WHERE user_id = @id", userId);

    public async Task<bool> ExistsLoginAsync(string login, int? excludeUserId)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM users WHERE login = @login AND user_id <> @excludeId";
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@excludeId", excludeUserId ?? 0);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task AddAsync(string login, string passwordHash, string role, string? fullName)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO users (login, password_hash, role, full_name) VALUES (@login, @hash, @role, @fullName)";
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@hash", passwordHash);
        command.Parameters.AddWithValue("@role", role);
        command.Parameters.AddWithValue("@fullName", (object?)fullName ?? DBNull.Value);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(int userId, string login, string? passwordHash, string role, string? fullName)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = passwordHash is null
            ? "UPDATE users SET login = @login, role = @role, full_name = @fullName WHERE user_id = @id"
            : "UPDATE users SET login = @login, password_hash = @hash, role = @role, full_name = @fullName WHERE user_id = @id";
        command.Parameters.AddWithValue("@id", userId);
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@role", role);
        command.Parameters.AddWithValue("@fullName", (object?)fullName ?? DBNull.Value);
        if (passwordHash is not null)
        {
            command.Parameters.AddWithValue("@hash", passwordHash);
        }
        await command.ExecuteNonQueryAsync();
    }

    private async Task ExecuteUpdateAsync(string sql, int userId)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", userId);
        await command.ExecuteNonQueryAsync();
    }

    private static UserAccount ReadUser(MySqlDataReader reader) => new()
    {
        UserId = Convert.ToInt32(reader["user_id"]),
        Login = reader.GetString(1),
        PasswordHash = reader.GetString(2),
        Role = reader.GetString(3),
        FullName = reader.IsDBNull(4) ? null : reader.GetString(4),
        IsBlocked = Convert.ToBoolean(reader["is_blocked"]),
        FailedAttempts = Convert.ToInt32(reader["failed_attempts"]),
        CreatedAt = reader.GetDateTime(7)
    };
}
