using System.Collections.ObjectModel;
using CoffeeShop.Models;
using CoffeeShop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CoffeeShop.ViewModels;

public partial class AdminUsersViewModel : ViewModelBase
{
    private readonly IUserManagementService _userManagement;
    private readonly IDialogService _dialogService;

    public AdminUsersViewModel(UserAccount currentUser, IUserManagementService userManagement, IDialogService dialogService)
    {
        CurrentUser = currentUser;
        _userManagement = userManagement;
        _dialogService = dialogService;
        _ = LoadUsersAsync(null);
    }

    public UserAccount CurrentUser { get; }

    public ObservableCollection<UserAccount> Users { get; } = new();

    public string[] Roles { get; } = { UserRoles.Administrator, UserRoles.User };

    [ObservableProperty]
    private UserAccount? _selectedUser;

    [ObservableProperty]
    private string _loginInput = string.Empty;

    [ObservableProperty]
    private string _fullNameInput = string.Empty;

    [ObservableProperty]
    private string _roleInput = UserRoles.User;

    [ObservableProperty]
    private string _newPasswordInput = string.Empty;

    [ObservableProperty]
    private bool _isBlockedInput;

    partial void OnSelectedUserChanged(UserAccount? value)
    {
        if (value is null)
        {
            ClearForm();
            return;
        }

        LoginInput = value.Login;
        FullNameInput = value.FullName ?? string.Empty;
        RoleInput = value.Role;
        NewPasswordInput = string.Empty;
        IsBlockedInput = value.IsBlocked;
    }

    [RelayCommand]
    private async Task RefreshAsync() => await LoadUsersAsync(SelectedUser?.UserId);

    [RelayCommand]
    private async Task AddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(LoginInput) || string.IsNullOrWhiteSpace(NewPasswordInput))
        {
            await _dialogService.ShowAsync("Обязательные поля", AppMessages.AdminRequiredFields, MessageDialogIcon.Warning);
            return;
        }

        try
        {
            if (await _userManagement.LoginExistsAsync(LoginInput.Trim(), null))
            {
                await _dialogService.ShowAsync("Дубликат логина", AppMessages.DuplicateLogin, MessageDialogIcon.Warning);
                return;
            }

            await _userManagement.AddAsync(LoginInput, NewPasswordInput, RoleInput,
                string.IsNullOrWhiteSpace(FullNameInput) ? null : FullNameInput.Trim());
            await LoadUsersAsync(null);
            ClearForm();
            await _dialogService.ShowAsync("Добавление пользователя", AppMessages.UserAdded, MessageDialogIcon.Success);
        }
        catch (Exception exception)
        {
            await ShowDatabaseErrorAsync(exception);
        }
    }

    [RelayCommand]
    private async Task SaveChangesAsync()
    {
        if (SelectedUser is null)
        {
            await _dialogService.ShowAsync("Редактирование", AppMessages.SelectUser, MessageDialogIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(LoginInput))
        {
            await _dialogService.ShowAsync("Обязательные поля", AppMessages.AdminRequiredFields, MessageDialogIcon.Warning);
            return;
        }

        try
        {
            if (await _userManagement.LoginExistsAsync(LoginInput.Trim(), SelectedUser.UserId))
            {
                await _dialogService.ShowAsync("Дубликат логина", AppMessages.DuplicateLogin, MessageDialogIcon.Warning);
                return;
            }

            await _userManagement.UpdateAsync(SelectedUser.UserId, LoginInput,
                NewPasswordInput, RoleInput,
                string.IsNullOrWhiteSpace(FullNameInput) ? null : FullNameInput.Trim());
            await LoadUsersAsync(SelectedUser.UserId);
            NewPasswordInput = string.Empty;
            await _dialogService.ShowAsync("Редактирование пользователя", AppMessages.UserUpdated, MessageDialogIcon.Success);
        }
        catch (Exception exception)
        {
            await ShowDatabaseErrorAsync(exception);
        }
    }

    [RelayCommand]
    private async Task UnblockUserAsync()
    {
        if (SelectedUser is null)
        {
            await _dialogService.ShowAsync("Снятие блокировки", AppMessages.SelectUser, MessageDialogIcon.Warning);
            return;
        }

        if (!SelectedUser.IsBlocked)
        {
            await _dialogService.ShowAsync("Снятие блокировки", AppMessages.UserNotBlocked, MessageDialogIcon.Information);
            return;
        }

        try
        {
            await _userManagement.UnblockAsync(SelectedUser.UserId);
            await LoadUsersAsync(SelectedUser.UserId);
            IsBlockedInput = false;
            await _dialogService.ShowAsync("Снятие блокировки", AppMessages.UserUnblocked, MessageDialogIcon.Success);
        }
        catch (Exception exception)
        {
            await ShowDatabaseErrorAsync(exception);
        }
    }

    [RelayCommand]
    private void ClearForm() => ClearFormFields();

    private async Task LoadUsersAsync(int? selectedUserId)
    {
        try
        {
            var users = await _userManagement.GetUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
            SelectedUser = selectedUserId.HasValue
                ? Users.FirstOrDefault(user => user.UserId == selectedUserId.Value)
                : null;
        }
        catch (Exception exception)
        {
            await ShowDatabaseErrorAsync(exception);
        }
    }

    private void ClearFormFields()
    {
        LoginInput = string.Empty;
        FullNameInput = string.Empty;
        RoleInput = UserRoles.User;
        NewPasswordInput = string.Empty;
        IsBlockedInput = false;
    }

    private Task ShowDatabaseErrorAsync(Exception exception) => _dialogService.ShowAsync(
        "Ошибка базы данных",
        $"Не удалось выполнить операцию с пользователями: {exception.Message}",
        MessageDialogIcon.Error);
}
