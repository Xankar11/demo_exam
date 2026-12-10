using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CoffeeShop.Services;

namespace CoffeeShop.Views;

public sealed class DialogService : IDialogService
{
    public Task ShowAsync(string title, string message, MessageDialogIcon icon = MessageDialogIcon.Information)
    {
        var dialog = new MessageDialog(title, message, icon);
        var owner = GetOwnerWindow();
        if (owner is null)
        {
            dialog.Show();
            return Task.CompletedTask;
        }
        return dialog.ShowDialog(owner);
    }

    private static Window? GetOwnerWindow()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            return null;
        }

        return desktop.Windows.LastOrDefault(window => window is not MessageDialog && window.IsVisible)
               ?? desktop.MainWindow;
    }
}
