using CoffeeShop.Services;

namespace CoffeeShop.ViewModels;

public class MessageDialogViewModel : ViewModelBase
{
    public MessageDialogViewModel(string title, string message, MessageDialogIcon icon)
    {
        Title = title;
        Message = message;

        (IconGlyph, IconBackground, IconForeground) = icon switch
        {
            MessageDialogIcon.Success => ("✓", "#2E7D32", "#FFFFFF"),
            MessageDialogIcon.Warning => ("!", "#F9A825", "#212121"),
            MessageDialogIcon.Error => ("×", "#C62828", "#FFFFFF"),
            _ => ("i", "#1565C0", "#FFFFFF")
        };
    }

    public string Title { get; }

    public string Message { get; }

    public string IconGlyph { get; }

    public string IconBackground { get; }

    public string IconForeground { get; }
}
