namespace SCSIMS2.Web.Services.Contracts;

public interface IMessageModalService
{
    void SetOnOpenMessageModalHandler(EventHandler<MessageModalEventArgs> handler);
    void UnsetOnOpenMessageModalHandler(EventHandler<MessageModalEventArgs> handler);
    void OnOpeningMessageModal(string title, string message, MessageTypeEnum messageType, Action? callback);
}
