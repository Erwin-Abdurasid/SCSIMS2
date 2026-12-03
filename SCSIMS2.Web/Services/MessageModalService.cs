
namespace SCSIMS2.Web.Services;

public class MessageModalService : IMessageModalService, IAsyncDisposable
{
    private event EventHandler<MessageModalEventArgs>? OnOpenMessageModal;

    public void SetOnOpenMessageModalHandler(EventHandler<MessageModalEventArgs> handler)
    {
        OnOpenMessageModal += handler;
    }

    public void UnsetOnOpenMessageModalHandler(EventHandler<MessageModalEventArgs> handler)
    {
        OnOpenMessageModal -= handler;
    }

    public void OnOpeningMessageModal(string title, string message,
        MessageTypeEnum messageType, Action? callback)
    {
        OnOpenMessageModal?.Invoke(null, new MessageModalEventArgs
        {
            Title = title,
            Message = message,
            MessageType = messageType,
            OnOKClicked = callback
        });
    }

    public ValueTask DisposeAsync()
    {
        OnOpenMessageModal = null;

        return ValueTask.CompletedTask;
    }
}
