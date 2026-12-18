namespace Idz.Core.Observers;

public interface INotificationSink
{
    void Publish(Notification notification);
}
