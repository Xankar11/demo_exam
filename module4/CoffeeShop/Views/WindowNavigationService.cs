using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CoffeeShop.Models;
using CoffeeShop.Services;
using CoffeeShop.ViewModels;

namespace CoffeeShop.Views;

public sealed class WindowNavigationService : INavigationService
{
    private readonly IClassicDesktopStyleApplicationLifetime _desktop;
    private readonly IUserManagementService _userManagement;
    private readonly IDialogService _dialogService;

    public WindowNavigationService(
        IClassicDesktopStyleApplicationLifetime desktop,
        IUserManagementService userManagement,
        IDialogService dialogService)
    {
        _desktop = desktop;
        _userManagement = userManagement;
        _dialogService = dialogService;
    }

    public void OpenRoleWindow(UserAccount user)
    {
        Window roleWindow = user.Role == UserRoles.Administrator
            ? new AdminWindow
            {
                DataContext = new AdminUsersViewModel(user, _userManagement, _dialogService)
            }
            : new UserWindow
            {
                DataContext = new UserInfoViewModel(user)
            };

        var loginWindow = _desktop.MainWindow;
        _desktop.MainWindow = roleWindow;
        roleWindow.Show();
        loginWindow?.Close();
    }
}
