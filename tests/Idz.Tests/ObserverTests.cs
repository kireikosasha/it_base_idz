using Idz.Core.Formats;
using Idz.Core.Observers;

namespace Idz.Tests;

public sealed class ObserverTests : IDisposable
{
    private readonly string _folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"idz_{Guid.NewGuid():N}")).FullName;
    private readonly RecordingSink _sink = new();
    private readonly EditedDocument _document = new();

    [Theory]
    [InlineData("Звіт виконав Кірейко О. І. у грудні.", "Кірейко О. І.")]
    [InlineData("Звіт виконав Кірейко О.І.", "Кірейко О. І.")]
    [InlineData("Викладач В. В. Мухін перевірив.", "Мухін В. В.")]
    [InlineData("Т.Г.Шевченко, Квітка-Основ’яненко Г. Ф.", "Шевченко Т. Г.|Квітка-Основ’яненко Г. Ф.")]
    [InlineData("Кірейко О. І. виконав роботу.", "Кірейко О. І.")]
    [InlineData("Кірейко О. І.\r\nДругий рядок", "Кірейко О. І.")]
    [InlineData("Викладач В. В.", "")]
    [InlineData("Звіт. Студент О. І. Кірейко", "")]
    public void Find_Text_RecognizesSurnamesWithInitials(string text, string expected)
    {
        // Arrange
        var names = expected.Split('|', StringSplitOptions.RemoveEmptyEntries);

        // Act
        var found = SurnameObserver.Find(text);

        // Assert
        Assert.Equal(names, found);
    }

    [Fact]
    public void SurnameObserver_TypingCharByChar_ReportsNameOnce()
    {
        // Arrange
        _document.Attach(new SurnameObserver(_sink));
        const string text = "Роботу виконав Кірейко О. І. у грудні.\r\nПеревірив В. В. Мухін.";

        // Act
        for (var length = 1; length <= text.Length; length++)
        {
            _document.Change(text[..(length - 1)], text[..length], null);
        }

        // Assert
        Assert.Equal(new[] { "Кірейко О. І.", "Мухін В. В." }, _sink.Received.Select(n => (string)n.Args[0]));
        Assert.Equal(new[] { 1, 2 }, _sink.Received.Select(n => (int)n.Args[1]));
    }

    [Fact]
    public void SurnameObserver_EditElsewhere_DoesNotRepeatKnownName()
    {
        // Arrange
        _document.Attach(new SurnameObserver(_sink));
        const string before = "Кірейко О. І. виконав роботу";

        // Act
        _document.Change(before, before + " з ІДЗ", null);

        // Assert
        Assert.Empty(_sink.Received);
    }

    [Fact]
    public void AutoSaveObserver_NewParagraph_SavesFileThroughFactory()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.html");
        _document.Attach(new AutoSaveObserver(_sink));

        // Act
        _document.Change("Перший абзац", "Перший абзац\r\n", path);

        // Assert
        Assert.Equal(new[] { "Перший абзац" }, new HTMLLoader().Load(path).Lines);
        Assert.Equal("saved", Assert.Single(_sink.Received).Key);
    }

    [Fact]
    public void AutoSaveObserver_TypingInsideParagraph_DoesNotSave()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.txt");
        _document.Attach(new AutoSaveObserver(_sink));

        // Act
        _document.Change("Перший", "Перший абзац", path);
        _document.Change("Перший абзац\r\n", "Перший абзац\r\n\r\n", path);

        // Assert
        Assert.False(File.Exists(path));
        Assert.Empty(_sink.Received);
    }

    [Fact]
    public void AutoSaveObserver_UnsavedDocument_ReportsMissingFile()
    {
        // Arrange
        _document.Attach(new AutoSaveObserver(_sink));

        // Act
        _document.Change("Абзац", "Абзац\r\n", null);

        // Assert
        Assert.Equal("noFile", Assert.Single(_sink.Received).Key);
    }

    [Fact]
    public void Subject_DetachedObserver_IsNotNotified()
    {
        // Arrange
        var observer = new SurnameObserver(_sink);
        _document.Attach(observer);
        _document.Detach(observer);

        // Act
        _document.Change(string.Empty, "Виконав Кірейко О. І.", null);

        // Assert
        Assert.Empty(_sink.Received);
    }

    public void Dispose() => Directory.Delete(_folder, true);
}
