namespace Idz.Core.Singletons;

public class LazySingleton<T>
    where T : class
{
    private static readonly Lazy<T> Holder = new(PrivateConstructor.Invoke<T>, LazyThreadSafetyMode.ExecutionAndPublication);

    protected LazySingleton()
    {
    }

    public static T Instance => Holder.Value;

    public static bool IsCreated => Holder.IsValueCreated;
}
