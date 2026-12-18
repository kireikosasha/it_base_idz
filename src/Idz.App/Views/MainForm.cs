using Idz.App.Presenters;
using Idz.Core.Files;

namespace Idz.App.Views;

internal sealed class MainForm : Form, IEditorView, ISearchView, INewsView, ILogView, ISingletonView, IObserverView
{
    private readonly Texts _texts;
    private readonly TextBox _editor = new() { Dock = DockStyle.Fill, Multiline = true, AcceptsTab = true, WordWrap = false, ScrollBars = ScrollBars.Both };
    private readonly TextBox _output = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly Label _error = new() { Dock = DockStyle.Top, AutoSize = true, ForeColor = Color.Firebrick, Padding = new Padding(3, 6, 3, 6) };
    private readonly OpenFileDialog _openFileDialog = new();
    private readonly SaveFileDialog _saveFileDialog = new();
    private readonly ToolStripMenuItem _newsItem = new();
    private readonly SaveFileDialog _logDialog = new();
    private string? _filePath;
    private string _lastText = string.Empty;
    private bool _tracking = true;

    public MainForm(EditorPresenter editor, SearchPresenter search, NewsPresenter news, LogPresenter log, SingletonPresenter singleton, ObserverPresenter observers, Texts texts)
    {
        _texts = texts;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Font = new Font("Segoe UI", 10F);
        Size = new Size(1000, 760);
        MinimumSize = new Size(600, 440);
        StartPosition = FormStartPosition.CenterScreen;
        _openFileDialog.Filter = texts["file.filter"];
        _saveFileDialog.Filter = texts["file.saveFilter"];
        _openFileDialog.FileOk += (_, _) => OpenRequested?.Invoke(_openFileDialog.FileName);
        _logDialog.Filter = texts["log.filter"];
        _editor.TextChanged += (_, _) => OnEdited();
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(_editor);
        split.Panel2.Controls.AddRange(new Control[] { _output, _error });
        Controls.AddRange(new Control[] { split, BuildMenu() });
        Load += (_, _) => split.SplitterDistance = split.Height * 3 / 5;
        Disposed += (_, _) =>
        {
            _openFileDialog.Dispose();
            _saveFileDialog.Dispose();
            _logDialog.Dispose();
        };
        FilePath = null;
        editor.Attach(this);
        search.Attach(this);
        news.Attach(this);
        log.Attach(this);
        singleton.Attach(this);
        observers.Attach(this);
    }

    public event Action? NewRequested;
    public event Action<string>? OpenRequested;
    public event Action<string>? SaveRequested;
    public event Action? StatisticsRequested;
    public event Action? CleanRequested;
    public event Action<string>? FindRequested;
    public event Action<string, string>? ReplaceRequested;
    public event Action? FullNameRequested;
    public event Action? EmailsRequested;
    public event Action? PhonesRequested;
    public event Action? FrequencyRequested;
    public event Action<string>? NewsRequested;
    public event Action<string, string>? TextEdited;
    public event Action? ShowLogRequested;
    public event Action? ClearLogRequested;
    public event Action<string>? SaveLogRequested;
    public event Action? ClassicRequested;
    public event Action? LazyRequested;
    public event Action? AcquireRequested;
    public event Action? ReleaseRequested;

    public IReadOnlyList<string> Lines
    {
        get => _editor.Lines;
        set
        {
            _tracking = false;
            _editor.Lines = value.ToArray();
            _tracking = true;
            _editor.Select(0, 0);
        }
    }

    public string? FilePath
    {
        get => _filePath;
        set
        {
            _filePath = value;
            Text = $"{DocumentName} — {_texts["app"]}";
        }
    }

    public TextDocument Document => TextDocument.Of(DocumentName, Lines);

    private string DocumentName => _filePath is null ? _texts["file.untitled"] : Path.GetFileName(_filePath);

    public void ShowResult(IEnumerable<string> lines)
    {
        (_error.Text, _output.Lines) = (string.Empty, lines.ToArray());
        _output.Select(0, 0);
    }

    public void ShowError(string message) => (_error.Text, _output.Text) = (message, string.Empty);

    public void SetBusy(bool busy) => _newsItem.Enabled = !busy;

    private MenuStrip BuildMenu()
    {
        var menu = new MenuStrip();
        menu.Items.AddRange(new ToolStripItem[]
        {
            Submenu("menu.file",
                Item("menu.new", () => NewRequested?.Invoke(), Keys.Control | Keys.N),
                Item("menu.open", () => _openFileDialog.ShowDialog(this), Keys.Control | Keys.O),
                Item("menu.save", () => Save(_filePath), Keys.Control | Keys.S),
                Item("menu.saveAs", () => Save(null), Keys.Control | Keys.Shift | Keys.S),
                new ToolStripSeparator(),
                Item("menu.exit", Close)),
            Submenu("menu.edit",
                Item("menu.undo", _editor.Undo, Keys.Control | Keys.Z),
                Item("menu.cut", _editor.Cut, Keys.Control | Keys.X),
                Item("menu.copy", _editor.Copy, Keys.Control | Keys.C),
                Item("menu.paste", _editor.Paste, Keys.Control | Keys.V),
                Item("menu.selectAll", _editor.SelectAll, Keys.Control | Keys.A),
                new ToolStripSeparator(),
                Item("menu.find", () => Prompt("dialog.find", values => FindRequested?.Invoke(values[0]), "dialog.sequence"), Keys.Control | Keys.F),
                Item("menu.replace", () => Prompt("dialog.replace", values => ReplaceRequested?.Invoke(values[0], values[1]), "dialog.sequence", "dialog.replaceWith"), Keys.Control | Keys.H),
                Item("menu.clean", () => CleanRequested?.Invoke(), Keys.Control | Keys.W)),
            Submenu("menu.statistics", Item("menu.show", () => StatisticsRequested?.Invoke(), Keys.F7)),
            Submenu("menu.search",
                Item("menu.fullName", () => FullNameRequested?.Invoke(), Keys.F2),
                Item("menu.emails", () => EmailsRequested?.Invoke(), Keys.F3),
                Item("menu.phones", () => PhonesRequested?.Invoke(), Keys.F4),
                Item("menu.frequency", () => FrequencyRequested?.Invoke(), Keys.F5)),
            Submenu("menu.news", _newsItem),
            Submenu("menu.log",
                Item("menu.showLog", () => ShowLogRequested?.Invoke(), Keys.F8),
                Item("menu.clearLog", () => ClearLogRequested?.Invoke()),
                Item("menu.saveLog", SaveLog)),
            Submenu("menu.singleton",
                Item("menu.classic", () => ClassicRequested?.Invoke(), Keys.F9),
                Item("menu.lazy", () => LazyRequested?.Invoke(), Keys.F11),
                new ToolStripSeparator(),
                Item("menu.acquire", () => AcquireRequested?.Invoke(), Keys.F12),
                Item("menu.release", () => ReleaseRequested?.Invoke(), Keys.Shift | Keys.F12)),
            Submenu("menu.help", Item("menu.about", About, Keys.F1)),
        });
        _newsItem.Text = _texts["menu.loadNews"];
        _newsItem.ShortcutKeys = Keys.F6;
        _newsItem.Click += (_, _) => Prompt("dialog.news", values => NewsRequested?.Invoke(values[0]), "dialog.newsCount");
        MainMenuStrip = menu;
        return menu;
    }

    private ToolStripMenuItem Submenu(string key, params ToolStripItem[] items) => new(_texts[key], null, items);

    private ToolStripMenuItem Item(string key, Action onClick, Keys shortcut = Keys.None) =>
        new(_texts[key], null, (_, _) => onClick()) { ShortcutKeys = shortcut };

    private void Save(string? path)
    {
        path ??= _saveFileDialog.ShowDialog(this) == DialogResult.OK ? _saveFileDialog.FileName : null;
        if (path is not null)
        {
            SaveRequested?.Invoke(path);
        }
    }

    private void OnEdited()
    {
        var text = _editor.Text;
        if (_tracking)
        {
            TextEdited?.Invoke(_lastText, text);
        }

        _lastText = text;
    }

    private void SaveLog()
    {
        if (_logDialog.ShowDialog(this) == DialogResult.OK)
        {
            SaveLogRequested?.Invoke(_logDialog.FileName);
        }
    }

    private void Prompt(string title, Action<string[]> onOk, params string[] labels)
    {
        using var dialog = new PromptDialog(_texts[title], labels.Select(label => _texts[label]).ToArray(), _texts["dialog.ok"], _texts["dialog.cancel"]);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            onOk(dialog.Values);
        }
    }

    private void About() =>
        MessageBox.Show(this, _texts["about.text"], _texts["about.title"], MessageBoxButtons.OK, MessageBoxIcon.Information);
}
