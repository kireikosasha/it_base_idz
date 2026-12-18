using System.Reflection;

namespace Idz.Core.Singletons;

internal static class PrivateConstructor
{
    public static T Invoke<T>()
        where T : class =>
        (T)(typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null)
            ?? throw new InvalidOperationException($"Тип {typeof(T).Name} має містити закритий конструктор без параметрів"))
        .Invoke(null);
}
