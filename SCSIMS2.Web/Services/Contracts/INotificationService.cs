namespace SCSIMS2.Web.Services.Contracts;

public interface INotificationService
{
    void SetOnNotifyHandler(EventHandler<NotificationEventArgs> handler);
    void UnsetOnNotifyHandler(EventHandler<NotificationEventArgs> handler);
    void OnNotifyHandler(CommandEnum command, NotificationStateEnum state);
}
