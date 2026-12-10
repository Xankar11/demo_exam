using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InnValidator.Services;

namespace InnValidator.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public const string ValidMessage = "Корректный ИНН";
    public const string InvalidMessage = "Некорректный ИНН";

    private readonly IInnApiClient _apiClient;
    private readonly TestReportWriter _reportWriter;

    public MainWindowViewModel()
        : this(new InnApiClient(), new TestReportWriter(TestReportWriter.ResolvePath()))
    {
    }

    public MainWindowViewModel(IInnApiClient apiClient, TestReportWriter reportWriter)
    {
        _apiClient = apiClient;
        _reportWriter = reportWriter;
    }

    [ObservableProperty]
    private string inn = string.Empty;

    [ObservableProperty]
    private string resultMessage = string.Empty;

    [ObservableProperty]
    private string statusMessage = "Готово к работе";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isValidInn;

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            Inn = await _apiClient.GetInnAsync();
            ResultMessage = string.Empty;
            StatusMessage = "ИНН получен от эмулятора";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Не удалось получить данные: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitTestAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            IsValidInn = InnValidationService.IsValid(Inn);
            ResultMessage = IsValidInn ? ValidMessage : InvalidMessage;

            var verdict = await Task.Run(() => _reportWriter.ApplyResult(ResultMessage));
            StatusMessage = $"Результат теста в TestCase.docx: {verdict}";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Не удалось записать результат: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
