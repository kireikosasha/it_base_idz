namespace Idz.Core.Singletons;

public class ClassicSingleton<T>
    where T : class
{
    private static T? _instance;

    protected ClassicSingleton()
    {
    }

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = PrivateConstructor.Invoke<T>();
            }

            return _instance;
        }
    }
}
