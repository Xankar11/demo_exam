using Avalonia.Controls;
using Avalonia.Interactivity;
using CoffeeShop.Services;
using CoffeeShop.ViewModels;

namespace CoffeeShop.Views;

public partial class MessageDialog : Window
{
    public MessageDialog() : this("Сообщение", string.Empty, MessageDialogIcon.Information)
    {
    }

    public MessageDialog(string title, string message, MessageDialogIcon icon)
    {
        InitializeComponent();
        DataContext = new MessageDialogViewModel(title, message, icon);
        Title = title;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();
}
