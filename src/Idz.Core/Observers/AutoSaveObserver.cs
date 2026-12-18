using Idz.Core.Files;
using Idz.Core.Formats;

namespace Idz.Core.Observers;

public sealed class AutoSaveObserver : IDocumentObserver
{
    private readonly INotificationSink _sink;

    public AutoSaveObserver(INotificationSink sink) => _sink = sink;

    public static int CompletedParagraphs(string text)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n');
        return lines.Take(lines.Length - 1).Count(line => !string.IsNullOrWhiteSpace(line));
    }

    public void Update(EditedDocument document)
    {
        var paragraphs = CompletedParagraphs(document.Text);
        if (paragraphs <= CompletedParagraphs(document.PreviousText))
        {
            return;
        }

        if (document.FilePath is not { } path)
        {
            _sink.Publish(new Notification(DateTime.Now, "noFile", new object[] { paragraphs }));
            return;
        }

        try
        {
            DocumentFormats.FactoryFor(path).CreateSaver().Save(path, TextDocument.Of(Path.GetFileName(path), document.Lines));
            _sink.Publish(new Notification(DateTime.Now, "saved", new object[] { path, paragraphs, new FileInfo(path).Length }));
        }
        catch (InvalidInputException)
        {
            _sink.Publish(new Notification(DateTime.Now, "failed", new object[] { Path.GetFileName(path) }));
        }
    }
}
