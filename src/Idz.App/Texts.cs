using System.Globalization;
using YamlDotNet.Serialization;

namespace Idz.App;

internal sealed class Texts
{
    private readonly IReadOnlyDictionary<string, string> _values;

    private Texts(IReadOnlyDictionary<string, string> values) => _values = values;

    public string this[string key, params object[] args] => string.Format(CultureInfo.CurrentCulture, _values[key], args);

    public static Texts Load(string file = "texts.yaml") =>
        new(Flatten(new Deserializer().Deserialize<Dictionary<object, object>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file))))
            .ToDictionary(pair => pair.Key, pair => pair.Value));

    private static IEnumerable<KeyValuePair<string, string>> Flatten(IDictionary<object, object> node, string prefix = "") =>
        node.SelectMany(pair => pair.Value is IDictionary<object, object> child
            ? Flatten(child, $"{prefix}{pair.Key}.")
            : new[] { KeyValuePair.Create($"{prefix}{pair.Key}", $"{pair.Value}") });
}
