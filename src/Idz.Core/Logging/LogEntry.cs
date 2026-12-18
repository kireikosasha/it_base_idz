namespace Idz.Core.Logging;

public sealed record LogEntry(DateTime Time, int Line, int Column, EditKind Kind, string Text)
{
    public static LogEntry At(DateTime time, string text, int index, EditKind kind, string changed)
    {
        var lineStart = index == 0 ? 0 : text.LastIndexOf('\n', index - 1) + 1;
        var line = 1 + text.Take(index).Count(c => c == '\n');
        return new LogEntry(time, line, index - lineStart + 1, kind, changed);
    }

    public override string ToString() =>
        $"{Time:HH:mm:ss.fff}  рядок {Line}, символ {Column}  {(Kind == EditKind.Insert ? "додавання" : "видалення")}  «{Visible(Text)}»";

    private static string Visible(string text) => text.Replace("\r\n", "↵").Replace("\n", "↵").Replace("\t", "→");
}
