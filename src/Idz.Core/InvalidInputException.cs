namespace Idz.Core;

public sealed class InvalidInputException : Exception
{
    public InvalidInputException(string key, params object[] args) : base(key) => (Key, Args) = (key, args);

    public string Key { get; }

    public object[] Args { get; }
}
