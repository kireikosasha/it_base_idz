using Idz.Core.Files;

namespace Idz.Core.Text;

public interface IWhitespaceCleaner
{
    IReadOnlyList<string> Clean(TextDocument document);
}
