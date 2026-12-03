namespace SCSIMS2.Web.EventArgsFiles;

public class MessageModalEventArgs : EventArgs
{
    public string? Title { get; set; }
    public string? Message { get; set; }
    public MessageTypeEnum MessageType { get; set; }
    public Action? OnOKClicked { get; set; }
}
