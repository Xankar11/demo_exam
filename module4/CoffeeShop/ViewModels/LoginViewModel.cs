using CoffeeShop.Models;
using CoffeeShop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CoffeeShop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IDialogService _dialogService;
    private readonly INavigationService _navigationService;

    public LoginViewModel(
        IAuthenticationService authenticationService,
        IDialogService dialogService,
        INavigationService navigationService)
    {
        _authenticationService = authenticationService;
        _dialogService = dialogService;
        _navigationService = navigationService;
        Puzzle = new PuzzleViewModel(new PuzzleService());
    }

    public PuzzleViewModel Puzzle { get; }

    [ObservableProperty]
    private string _login = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task SignInAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            await _dialogService.ShowAsync("Обязательные поля", AppMessages.RequiredFields, MessageDialogIcon.Warning);
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _authenticationService.AuthenticateAsync(Login.Trim(), Password, Puzzle.GetOrder());
            if (result.IsSuccess)
            {
                await _dialogService.ShowAsync("Авторизация", AppMessages.LoginSuccess, MessageDialogIcon.Success);
                _navigationService.OpenRoleWindow(result.User!);
                return;
            }

            var (title, message, icon) = result.FailureKind switch
            {
                LoginFailureKind.Blocked =>
                    ("Доступ запрещён", AppMessages.Blocked, MessageDialogIcon.Error),
                LoginFailureKind.InvalidPuzzle =>
                    ("Неверная капча", AppMessages.InvalidPuzzle, MessageDialogIcon.Warning),
                _ =>
                    ("Ошибка входа", AppMessages.InvalidCredentials, MessageDialogIcon.Warning)
            };
            await _dialogService.ShowAsync(title, message, icon);
            Password = string.Empty;
            Puzzle.Shuffle();
        }
        catch (Exception exception)
        {
            await _dialogService.ShowAsync(
                "Ошибка базы данных",
                $"Не удалось проверить данные пользователя: {exception.Message}",
                MessageDialogIcon.Error);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
