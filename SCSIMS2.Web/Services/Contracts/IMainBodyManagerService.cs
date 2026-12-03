namespace SCSIMS2.Web.Services.Contracts;

public interface IMainBodyManagerService
{
    void SetOnSignalingToGetMainBodyFooterMessageHandler(EventHandler? handler);
    void UnsetOnSignalingToGetMainBodyFooterMessageHandler(EventHandler? handler);
    void MainBodyFooterMessageBuilder(MainBodyFooterModel model);
    void SetMainBodyFooterMessage(string message);
    string GetMainBodyFooterMessage();
}