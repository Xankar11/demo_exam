using InnValidator.Services;
using InnValidator.ViewModels;

namespace InnValidator;

public static class SelfTestRunner
{
    public static async Task<int> RunAsync(string[] args)
    {
        var docxArgument = GetArgumentValue(args, "--docx");
        var path = TestReportWriter.ResolvePath(docxArgument);
        var reportWriter = new TestReportWriter(path);
        var viewModel = new MainWindowViewModel(new InnApiClient(), reportWriter);

        Console.WriteLine($"TestCase.docx: {path}");

        var attempts = 0;
        while (attempts++ < 50)
        {
            await viewModel.LoadDataCommand.ExecuteAsync(null);
            if (!string.IsNullOrEmpty(viewModel.Inn) && InnValidationService.IsValid(viewModel.Inn))
                break;
        }

        if (!InnValidationService.IsValid(viewModel.Inn))
        {
            Console.WriteLine($"FAIL: эмулятор не вернул корректный ИНН за {attempts} попыток. {viewModel.StatusMessage}");
            return 1;
        }

        Console.WriteLine($"ИНН из API (попытка {attempts}): {viewModel.Inn}");

        await viewModel.SubmitTestCommand.ExecuteAsync(null);
        Console.WriteLine($"Тест 1: {viewModel.Inn} -> {viewModel.ResultMessage}. {viewModel.StatusMessage}");
        if (viewModel.ResultMessage != MainWindowViewModel.ValidMessage)
            return 1;

        var original = viewModel.Inn;
        var changedLastDigit = original[^1] == '9' ? '0' : (char)(original[^1] + 1);
        viewModel.Inn = original[..^1] + changedLastDigit;

        await viewModel.SubmitTestCommand.ExecuteAsync(null);
        Console.WriteLine($"Тест 2: {viewModel.Inn} -> {viewModel.ResultMessage}. {viewModel.StatusMessage}");
        if (viewModel.ResultMessage != MainWindowViewModel.InvalidMessage)
            return 1;

        var results = reportWriter.ReadResults();
        Console.WriteLine($"Закладки: Result1={results[0]}, Result2={results[1]}");
        if (results[0] != TestReportWriter.Success || results[1] != TestReportWriter.Success)
            return 1;

        Console.WriteLine("SELFTEST PASSED");
        return 0;
    }

    private static string? GetArgumentValue(string[] args, string name)
    {
        var index = Array.FindIndex(args, arg => arg.Equals(name, StringComparison.OrdinalIgnoreCase));
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}
