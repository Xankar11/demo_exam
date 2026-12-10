using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace InnValidator.Services;

public sealed class TestReportWriter
{
    public const string Success = "Успешно";
    public const string Failure = "Не успешно";

    private static readonly string[] BookmarkNames = ["Result1", "Result2"];

    private readonly string _path;

    public TestReportWriter(string path)
    {
        _path = path;
    }

    public string Path => _path;

    public static string ResolvePath(string? explicitPath = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath))
            return explicitPath;

        var environmentPath = Environment.GetEnvironmentVariable("INNVALIDATOR_TESTCASE");
        if (!string.IsNullOrWhiteSpace(environmentPath))
            return environmentPath;

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = System.IO.Path.Combine(directory.FullName, "TestCase.docx");
            if (File.Exists(candidate))
                return candidate;

            directory = directory.Parent;
        }

        return System.IO.Path.Combine(Directory.GetCurrentDirectory(), "TestCase.docx");
    }

    public string ApplyResult(string actualResult)
    {
        using var document = WordprocessingDocument.Open(_path, true);
        var body = document.MainDocumentPart?.Document.Body
                   ?? throw new InvalidOperationException("Документ TestCase.docx не содержит текста.");

        var rows = body.Elements<Table>()
            .FirstOrDefault()
            ?.Elements<TableRow>()
            .ToList() ?? throw new InvalidOperationException("В TestCase.docx не найдена таблица тест-кейсов.");

        var expected = new string[BookmarkNames.Length];
        for (var i = 0; i < expected.Length; i++)
        {
            var row = rows.ElementAtOrDefault(i + 2)
                      ?? throw new InvalidOperationException("В таблице нет строки для тест-кейса.");
            var cell = row.Elements<TableCell>().ElementAtOrDefault(1)
                       ?? throw new InvalidOperationException("В строке нет столбца «Ожидаемый результат».");
            expected[i] = CellText(cell);
        }

        var matched = Array.FindIndex(expected,
            value => string.Equals(value, actualResult, StringComparison.OrdinalIgnoreCase));

        var verdict = matched >= 0 ? Success : Failure;
        var updatedRows = matched >= 0 ? [matched] : Enumerable.Range(0, BookmarkNames.Length);
        foreach (var i in updatedRows)
        {
            var bookmark = body.Descendants<BookmarkStart>()
                .FirstOrDefault(b => b.Name?.Value == BookmarkNames[i])
                ?? throw new InvalidOperationException($"В TestCase.docx не найдена закладка {BookmarkNames[i]}.");

            var paragraph = bookmark.Parent
                            ?? throw new InvalidOperationException("Закладка не принадлежит абзацу.");

            foreach (var run in paragraph.Elements<Run>().ToList())
                run.Remove();

            bookmark.InsertAfterSelf(new Run(new Text(verdict)));
        }

        document.MainDocumentPart!.Document.Save();
        return verdict;
    }

    public string[] ReadResults()
    {
        using var document = WordprocessingDocument.Open(_path, false);
        var body = document.MainDocumentPart?.Document.Body
                   ?? throw new InvalidOperationException("Документ TestCase.docx не содержит текста.");

        return BookmarkNames.Select(name =>
        {
            var bookmark = body.Descendants<BookmarkStart>().FirstOrDefault(b => b.Name?.Value == name);
            return bookmark?.Parent is { } paragraph
                ? string.Concat(paragraph.Elements<Run>().SelectMany(r => r.Elements<Text>()).Select(t => t.Text))
                : string.Empty;
        }).ToArray();
    }

    private static string CellText(TableCell cell)
    {
        return string.Concat(cell.Descendants<Text>().Select(t => t.Text)).Trim();
    }
}
