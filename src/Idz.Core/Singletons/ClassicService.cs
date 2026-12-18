namespace Idz.Core.Singletons;

public sealed class ClassicService : ClassicSingleton<ClassicService>
{
    private static int _created;

    private ClassicService()
    {
        Id = Interlocked.Increment(ref _created);
        Thread.Sleep(50);
    }

    public static int Created => _created;

    public int Id { get; }
}
