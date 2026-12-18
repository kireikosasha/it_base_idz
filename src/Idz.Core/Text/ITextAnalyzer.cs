using Idz.Core.Files;

namespace Idz.Core.Text;

public interface ITextAnalyzer
{
    TextStatistics Analyze(TextDocument document);
}
