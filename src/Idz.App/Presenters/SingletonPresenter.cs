using Idz.App.Views;
using Idz.Core.Singletons;

namespace Idz.App.Presenters;

internal sealed class SingletonPresenter : Presenter<ISingletonView>
{
    private const int Threads = 12;
    private readonly Queue<DbConnection> _acquired = new();

    public SingletonPresenter(Texts texts) : base(texts)
    {
    }

    public override void Attach(ISingletonView view)
    {
        view.ClassicRequested += () => view.ShowResult(Classic());
        view.LazyRequested += () => view.ShowResult(Lazy());
        view.AcquireRequested += () => view.ShowResult(Acquire());
        view.ReleaseRequested += () => view.ShowResult(Release());
    }

    private static T[] Concurrently<T>(Func<T> read)
    {
        var results = new T[Threads];
        using var start = new ManualResetEventSlim();
        var threads = Enumerable.Range(0, Threads).Select(index => new Thread(() =>
        {
            start.Wait();
            results[index] = read();
        })).ToList();
        threads.ForEach(thread => thread.Start());
        start.Set();
        threads.ForEach(thread => thread.Join());
        return results;
    }

    private IEnumerable<string> Classic()
    {
        var before = ClassicService.Created;
        var instances = Concurrently(() => ClassicService.Instance);
        return Report("singleton.classic", ClassicService.Created - before, instances.Select(instance => (object)instance), instances.Select(instance => instance.Id))
            .Append(Texts["singleton.after", ClassicService.Instance.Id]);
    }

    private IEnumerable<string> Lazy()
    {
        var created = LazyService.IsCreated;
        var before = LazyService.Created;
        var instances = Concurrently(() => LazyService.Instance);
        return Report("singleton.lazy", LazyService.Created - before, instances.Select(instance => (object)instance), instances.Select(instance => instance.Id))
            .Prepend(Texts["singleton.isCreated", created])
            .Append(Texts["singleton.isCreatedAfter", LazyService.IsCreated]);
    }

    private IEnumerable<string> Report(string header, int constructed, IEnumerable<object> instances, IEnumerable<int> ids)
    {
        yield return Texts[header, Threads];
        yield return Texts["singleton.constructed", constructed];
        yield return Texts["singleton.distinct", instances.Distinct(ReferenceEqualityComparer.Instance).Count()];
        yield return Texts["singleton.ids", string.Join(", ", ids)];
    }

    private IEnumerable<string> Acquire()
    {
        if (DbConnection.TryAcquire(out var connection))
        {
            _acquired.Enqueue(connection);
            yield return Texts["pool.acquired", connection];
        }
        else
        {
            yield return Texts["pool.exhausted", DbConnection.Capacity];
        }

        yield return PoolState();
    }

    private IEnumerable<string> Release()
    {
        if (_acquired.TryDequeue(out var connection))
        {
            DbConnection.Release(connection);
            yield return Texts["pool.released", connection];
        }
        else
        {
            yield return Texts["pool.nothing"];
        }

        yield return PoolState();
    }

    private string PoolState() => Texts["pool.state", DbConnection.Capacity, DbConnection.Instances.Count, DbConnection.FreeCount,
        _acquired.Count == 0 ? Texts["pool.none"] : string.Join(", ", _acquired)];
}
