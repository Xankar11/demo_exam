using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using CoffeeShop.Services;
using CoffeeShop.ViewModels;
using CoffeeShop.Views;

namespace CoffeeShop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();

            var userRepository = new UserRepository(DatabaseSettings.ConnectionString);
            var dialogService = new DialogService();
            var userManagement = new UserManagementService(userRepository);
            var authenticationService = new AuthenticationService(userRepository, new PuzzleService());
            var navigationService = new WindowNavigationService(desktop, userManagement, dialogService);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new LoginViewModel(authenticationService, dialogService, navigationService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}
