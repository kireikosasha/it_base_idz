namespace Idz.Core.Singletons;

public sealed class DbConnection : LimitedSingleton<DbConnection>
{
    private static int _created;

    private DbConnection() => Id = Interlocked.Increment(ref _created);

    public int Id { get; }

    public override string ToString() => $"з’єднання №{Id}";
}
