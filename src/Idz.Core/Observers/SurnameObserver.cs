using System.Text.RegularExpressions;
using Idz.Core.Logging;

namespace Idz.Core.Observers;

public sealed class SurnameObserver : IDocumentObserver
{
    private const string Surname = @"(?<surname>\p{Lu}[\p{Ll}'’ʼ]+(?:-\p{Lu}[\p{Ll}'’ʼ]+)?)";
    private const string Initials = @"(?<first>\p{Lu})\.\s?(?<second>\p{Lu})\.";
    private const string WordStart = @"(?<![\p{L}'’ʼ-])";
    private const string SentenceStart = @"(?<=(?:^|[.!?…])\s*)";
    private const string InsideSentence = @"(?<!(?:^|[.!?…])\s*)";
    private const string SentenceGoesOn = @"(?=[ \t]*(?:\r?\n|[,;:!?)»”—–-])|[ \t]+\p{Ll})";
    private const string WordEnd = @"(?=[\s.,;:!?)»”])";

    private static readonly Regex Name = new(
        $"{WordStart}(?:{InsideSentence}{Surname}\\s+{Initials}|{SentenceStart}{Surname}\\s+{Initials}{SentenceGoesOn}|{Initials}\\s?{Surname}{WordEnd})",
        RegexOptions.Multiline | RegexOptions.Compiled);

    private readonly INotificationSink _sink;

    public SurnameObserver(INotificationSink sink) => _sink = sink;

    public static IEnumerable<string> Find(string text) => Name.Matches(text).Select(Normalize);

    public void Update(EditedDocument document)
    {
        var change = TextChange.Between(document.PreviousText, document.Text);
        if (change is null)
        {
            return;
        }

        var before = Count(document.PreviousText);
        var after = Count(document.Text);
        var end = change.Index + change.Inserted.Length;
        var reported = new HashSet<string>();
        foreach (var match in Name.Matches(document.Text).Where(match => match.Index <= end && change.Index <= match.Index + match.Length))
        {
            var name = Normalize(match);
            if (after[name] > before.GetValueOrDefault(name) && reported.Add(name))
            {
                var line = 1 + document.Text.Take(match.Index).Count(c => c == '\n');
                _sink.Publish(new Notification(DateTime.Now, "surname", new object[] { name, line }));
            }
        }
    }

    private static Dictionary<string, int> Count(string text) =>
        Find(text).GroupBy(name => name).ToDictionary(group => group.Key, group => group.Count());

    private static string Normalize(Match match) =>
        $"{match.Groups["surname"].Value} {match.Groups["first"].Value}. {match.Groups["second"].Value}.";
}
