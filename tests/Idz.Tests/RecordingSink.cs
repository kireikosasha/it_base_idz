using Idz.Core.Observers;

namespace Idz.Tests;

internal sealed class RecordingSink : INotificationSink
{
    public List<Notification> Received { get; } = new();

    public void Publish(Notification notification) => Received.Add(notification);
}
