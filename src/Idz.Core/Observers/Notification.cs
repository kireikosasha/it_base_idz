namespace Idz.Core.Observers;

public sealed record Notification(DateTime Time, string Key, object[] Args);
