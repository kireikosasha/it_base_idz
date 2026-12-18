using Idz.App.Views;
using Idz.Core.Files;
using Idz.Core.Formats;
using Idz.Core.Text;

namespace Idz.App.Presenters;

internal sealed class EditorPresenter : Presenter<IEditorView>
{
    private readonly ITextAnalyzer _analyzer;
    private readonly IWhitespaceCleaner _cleaner;

    public EditorPresenter(ITextAnalyzer analyzer, IWhitespaceCleaner cleaner, Texts texts) : base(texts) =>
        (_analyzer, _cleaner) = (analyzer, cleaner);

    public override void Attach(IEditorView view)
    {
        view.NewRequested += () => Guarded(view, () => Load(view, null, Array.Empty<string>(), Texts["file.created"]));
        view.OpenRequested += path => Guarded(view, () => Open(view, path));
        view.SaveRequested += path => Guarded(view, () => Save(view, path));
        view.StatisticsRequested += () => Guarded(view, () => view.ShowResult(Describe(view.Document)));
        view.CleanRequested += () => Guarded(view, () => Clean(view));
    }

    private static void Load(IEditorView view, string? path, IReadOnlyList<string> lines, string message)
    {
        (view.FilePath, view.Lines) = (path, lines);
        view.ShowResult(new[] { message });
    }

    private void Open(IEditorView view, string path)
    {
        var factory = DocumentFormats.FactoryFor(path);
        var loader = factory.CreateLoader();
        var document = loader.Load(path);
        (view.FilePath, view.Lines) = (path, document.Lines);
        view.ShowResult(new[] { Texts["file.opened", path], Texts["file.loader", factory.GetType().Name, loader.GetType().Name, document.Lines.Count] });
    }

    private void Save(IEditorView view, string path)
    {
        var factory = DocumentFormats.FactoryFor(path);
        var saver = factory.CreateSaver();
        saver.Save(path, TextDocument.Of(Path.GetFileName(path), view.Lines));
        view.FilePath = path;
        view.ShowResult(new[]
        {
            Texts["file.saved", path],
            Texts["file.saver", factory.GetType().Name, saver.GetType().Name, new FileInfo(path).Length],
        });
    }

    private void Clean(IEditorView view)
    {
        var document = view.Document;
        var lines = _cleaner.Clean(document);
        view.Lines = lines;
        view.ShowResult(new[] { Texts["edit.cleaned", document.Characters, document.Lines.Count, lines.Sum(line => line.Length), lines.Count] });
    }

    private IEnumerable<string> Describe(TextDocument document)
    {
        var stats = _analyzer.Analyze(document);
        yield return Texts["stats.file", document.Name];
        yield return Texts["stats.size", stats.SizeKilobytes, stats.SizeBytes];
        yield return Texts["stats.characters", stats.Characters];
        yield return Texts["stats.words", stats.Words];
        yield return Texts["stats.paragraphs", stats.Paragraphs];
        yield return Texts["stats.emptyLines", stats.EmptyLines];
        yield return Texts["stats.pages", stats.AuthorPages, TextStatistics.AuthorPage];
        yield return Texts["stats.vowels", stats.Vowels];
        yield return Texts["stats.consonants", stats.Consonants];
        yield return Texts["stats.digits", stats.Digits];
        yield return Texts["stats.punctuation", stats.Punctuation];
        yield return Texts["stats.specials", stats.Specials];
        yield return Texts["stats.cyrillic", stats.Cyrillic];
        yield return Texts["stats.latin", stats.Latin];
    }
}
