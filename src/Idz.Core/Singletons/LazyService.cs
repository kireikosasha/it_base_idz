namespace Idz.Core.Singletons;

public sealed class LazyService : LazySingleton<LazyService>
{
    private static int _created;

    private LazyService()
    {
        Id = Interlocked.Increment(ref _created);
        Thread.Sleep(50);
    }

    public static int Created => _created;

    public int Id { get; }
}
