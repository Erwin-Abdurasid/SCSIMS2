namespace SCSIMS2.Web.EventArgsFiles;

public class NotificationEventArgs : EventArgs
{
    public CommandEnum Command { get; set; }
    public NotificationStateEnum State { get; set; }
}
