namespace CoffeeShop.Services;

public interface IDialogService
{
    Task ShowAsync(string title, string message, MessageDialogIcon icon = MessageDialogIcon.Information);
}
