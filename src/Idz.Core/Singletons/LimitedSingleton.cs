using System.Diagnostics.CodeAnalysis;

namespace Idz.Core.Singletons;

public class LimitedSingleton<T>
    where T : class
{
    private static readonly object Sync = new();
    private static readonly List<T> All = new();
    private static readonly Queue<T> Free = new();
    private static int _capacity = 3;

    protected LimitedSingleton()
    {
    }

    public static int Capacity
    {
        get => _capacity;
        set
        {
            lock (Sync)
            {
                if (All.Count > 0 || value < 1)
                {
                    throw new InvalidOperationException("Кількість об’єктів задається додатним числом до створення першого об’єкта");
                }

                _capacity = value;
            }
        }
    }

    public static IReadOnlyList<T> Instances
    {
        get
        {
            lock (Sync)
            {
                return All.ToArray();
            }
        }
    }

    public static int FreeCount
    {
        get
        {
            lock (Sync)
            {
                return Free.Count;
            }
        }
    }

    public static bool TryAcquire([NotNullWhen(true)] out T? instance)
    {
        lock (Sync)
        {
            if (Free.Count > 0)
            {
                instance = Free.Dequeue();
                return true;
            }

            if (All.Count < _capacity)
            {
                instance = PrivateConstructor.Invoke<T>();
                All.Add(instance);
                return true;
            }

            instance = null;
            return false;
        }
    }

    public static void Release(T instance)
    {
        lock (Sync)
        {
            if (!All.Contains(instance) || Free.Contains(instance))
            {
                throw new InvalidOperationException("Об’єкт не належить пулу або вже звільнений");
            }

            Free.Enqueue(instance);
        }
    }
}
