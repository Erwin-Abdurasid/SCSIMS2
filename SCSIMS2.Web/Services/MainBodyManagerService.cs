
namespace SCSIMS2.Web.Services;

public class MainBodyManagerService : IMainBodyManagerService, IAsyncDisposable
{
    private string? _mainBodyFooterMsg;

    private event EventHandler? OnSignalingToGetMainBodyFooterMessage;

    public MainBodyManagerService()
    {
        _mainBodyFooterMsg = "";
    }

    public void SetOnSignalingToGetMainBodyFooterMessageHandler(EventHandler? handler)
    {
        OnSignalingToGetMainBodyFooterMessage += handler;
    }

    public void UnsetOnSignalingToGetMainBodyFooterMessageHandler(EventHandler? handler)
    {
        OnSignalingToGetMainBodyFooterMessage -= handler;
    }

    public void MainBodyFooterMessageBuilder(MainBodyFooterModel model)
    {
        switch (model.UriPath)
        {
            case "profile":
                _mainBodyFooterMsg = "Your Information";
                break;
            case "students":
                _mainBodyFooterMsg = "The Information of Students";
                break;
            case "courses":
                _mainBodyFooterMsg = "The Information of Courses";
                break;
            case "grades":
                _mainBodyFooterMsg = "The Information of Grades";
                break;
            case "attendance":
                _mainBodyFooterMsg = "The Information of Attendance of the Students";
                break;
            case "fees":
                _mainBodyFooterMsg = "The Information of Fees";
                break;
            default:
                return;
        }

        OnSignalingToGetMainBodyFooterMessage?.Invoke(this, EventArgs.Empty);
    }

    public void SetMainBodyFooterMessage(string message)
    {
        _mainBodyFooterMsg = message;

        OnSignalingToGetMainBodyFooterMessage?.Invoke(this, EventArgs.Empty);
    }

    public string GetMainBodyFooterMessage()
    {
        return _mainBodyFooterMsg ?? "";
    }

    public ValueTask DisposeAsync()
    {
        _mainBodyFooterMsg = null;
        OnSignalingToGetMainBodyFooterMessage = null;

        return ValueTask.CompletedTask;
    }
}
