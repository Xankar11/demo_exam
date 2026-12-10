namespace CoffeeShop.Models;

public static class AppMessages
{
    public const string RequiredFields = "Введите логин и пароль. Эти поля обязательны для заполнения.";
    public const string InvalidCredentials = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
    public const string InvalidPuzzle = "Неверно собрано изображение. Поменяйте фрагменты местами и попробуйте ещё раз.";
    public const string LoginSuccess = "Вы успешно авторизовались";
    public const string Blocked = "Вы заблокированы. Обратитесь к администратору";

    public const string DuplicateLogin = "Пользователь с таким логином уже существует. Выберите другой логин.";
    public const string UserAdded = "Пользователь успешно добавлен";
    public const string UserUpdated = "Изменения пользователя сохранены";
    public const string UserUnblocked = "Блокировка пользователя снята";
    public const string SelectUser = "Выберите пользователя в таблице.";
    public const string UserNotBlocked = "Выбранный пользователь не заблокирован.";
    public const string AdminRequiredFields = "Заполните логин и пароль пользователя.";
}
