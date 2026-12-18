namespace Idz.Core.Formats;

public static class DocumentFormats
{
    private static readonly Dictionary<string, IDocumentFactory> Factories = new(StringComparer.OrdinalIgnoreCase)
    {
        [".txt"] = new TXTFactory(),
        [".html"] = new HTMLFactory(),
        [".htm"] = new HTMLFactory(),
        [".bin"] = new BINFactory(),
    };

    public static IReadOnlyCollection<string> Extensions => Factories.Keys;

    public static IDocumentFactory FactoryFor(string path) =>
        Factories.TryGetValue(Path.GetExtension(path), out var factory)
            ? factory
            : throw new InvalidInputException("unsupported", Path.GetFileName(path), string.Join(", ", Extensions));
}
