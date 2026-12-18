using Idz.Core.Files;

namespace Idz.Core.Text;

public sealed class WhitespaceCleaner : IWhitespaceCleaner
{
    public IReadOnlyList<string> Clean(TextDocument document) => document.Lines
        .Select(line => string.Join(' ', line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)))
        .Where(line => line.Length > 0)
        .ToArray();
}
