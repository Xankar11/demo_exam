using CoffeeShop.Models;

namespace CoffeeShop.ViewModels;

public class UserInfoViewModel : ViewModelBase
{
    public UserInfoViewModel(UserAccount currentUser)
    {
        CurrentUser = currentUser;
    }

    public UserAccount CurrentUser { get; }

    public string Greeting => $"Здравствуйте, {CurrentUser.DisplayName}!";

    public string RoleDescription => $"Ваша роль: {CurrentUser.Role}.";

    public string AccessDescription => "Управление пользователями доступно только администратору.";
}
