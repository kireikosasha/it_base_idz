using System.Text.RegularExpressions;
using Idz.App.Views;
using Idz.Core.Patterns;

namespace Idz.App.Presenters;

internal sealed class SearchPresenter : Presenter<ISearchView>
{
    private readonly ITextSearch _search;

    public SearchPresenter(ITextSearch search, Texts texts) : base(texts) => _search = search;

    public override void Attach(ISearchView view)
    {
        view.FindRequested += sequence => Guarded(view, () => view.ShowResult(Lines(view, sequence)));
        view.ReplaceRequested += (from, to) => Guarded(view, () => Replace(view, from, to));
        view.FullNameRequested += () => Guarded(view, () => view.ShowResult(First(view, Patterns.FullName, "fullName")));
        view.EmailsRequested += () => Guarded(view, () => view.ShowResult(All(view, Patterns.Email, "emails")));
        view.PhonesRequested += () => Guarded(view, () => view.ShowResult(All(view, Patterns.MobilePhone, "phones")));
        view.FrequencyRequested += () => Guarded(view, () => view.ShowResult(Frequency(view)));
    }

    private IEnumerable<string> Lines(ISearchView view, string sequence)
    {
        var lines = view.Lines;
        var numbers = _search.All(Patterns.Literal(sequence), lines).Select(found => found.Line).Distinct().ToArray();
        return numbers.Length == 0
            ? new[] { Texts["search.none", sequence] }
            : numbers.Select(number => Texts["search.line", number, lines[number - 1]]).Prepend(Texts["search.lines", sequence, numbers.Length]);
    }

    private void Replace(ISearchView view, string from, string to)
    {
        var result = _search.Replace(Patterns.Literal(from), to, view.Lines);
        view.Lines = result.Lines;
        view.ShowResult(new[] { Texts["search.replaced", from, to, result.Count] });
    }

    private IEnumerable<string> First(ISearchView view, Regex pattern, string key)
    {
        var found = _search.First(pattern, view.Lines);
        yield return found is null ? Texts[$"search.{key}None"] : Texts[$"search.{key}", found.Value, found.Line, found.Column];
    }

    private IEnumerable<string> All(ISearchView view, Regex pattern, string key)
    {
        var found = _search.All(pattern, view.Lines);
        return found.Count == 0
            ? new[] { Texts[$"search.{key}None"] }
            : found.Select(item => Texts["search.item", item.Value, item.Line, item.Column]).Prepend(Texts[$"search.{key}", found.Count]);
    }

    private IEnumerable<string> Frequency(ISearchView view)
    {
        var words = _search.Frequency(view.Lines);
        return words.Select(item => Texts["search.word", item.Word, item.Count]).Prepend(Texts["search.frequency", words.Count, words.Sum(item => item.Count)]);
    }
}
