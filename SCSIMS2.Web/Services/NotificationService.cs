
namespace SCSIMS2.Web.Services;

public class NotificationService : INotificationService
{
    private event EventHandler<NotificationEventArgs>? OnNotify;

    public void SetOnNotifyHandler(EventHandler<NotificationEventArgs> handler)
    {
        OnNotify += handler;
    }

    public void UnsetOnNotifyHandler(EventHandler<NotificationEventArgs> handler)
    {
        OnNotify -= handler;
    }

    public void OnNotifyHandler(CommandEnum command, NotificationStateEnum state)
    {
        OnNotify?.Invoke(null, new NotificationEventArgs
        {
            Command = command,
            State = state
        });
    }
}
