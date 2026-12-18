namespace Idz.Core.Logging;

public sealed record TextChange(int Index, string Removed, string Inserted)
{
    public static TextChange? Between(string before, string after)
    {
        var prefix = 0;
        var limit = Math.Min(before.Length, after.Length);
        while (prefix < limit && before[prefix] == after[prefix])
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < limit - prefix && before[^(suffix + 1)] == after[^(suffix + 1)])
        {
            suffix++;
        }

        var removed = before[prefix..^suffix];
        var inserted = after[prefix..^suffix];
        return removed.Length == 0 && inserted.Length == 0 ? null : new TextChange(prefix, removed, inserted);
    }
}
