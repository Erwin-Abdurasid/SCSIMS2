using SCSIMS2.Web.Models;
using SCSIMS2.Web.Services;

namespace SCSIMS2.Tests.Web.Services;

public class MainBodyManagerServiceTests
{
    private readonly MainBodyManagerService _mainBodyMngrSrvc;
    private string _variable = "The main body is close.";

    public MainBodyManagerServiceTests()
    {
        _mainBodyMngrSrvc = new MainBodyManagerService();
    }

    [Theory]
    [InlineData("profile", "Your Information")]
    [InlineData("students", "The Information of Students")]
    [InlineData("grades", "The Information of Grades")]
    public void SetOnSignalingToGetMainBodyFooterMessageHandlerTest_WhenCallsMainBodyFooterMessageBuilder_AndGetMainBodyFooterMessage(string uriPath, string messageExpected)
    {
        // Arrange
        _variable = "The main body is close.";

        // Act
        _mainBodyMngrSrvc.SetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
        _mainBodyMngrSrvc.MainBodyFooterMessageBuilder(new MainBodyFooterModel
        {
            UriPath = uriPath
        });
        var messageBuilt = _mainBodyMngrSrvc.GetMainBodyFooterMessage();

        // Assert
        Assert.Equal(messageExpected, messageBuilt);
        Assert.Equal("The main body is open.", _variable);

        _mainBodyMngrSrvc.UnsetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
    }

    [Theory]
    [InlineData("I am a Test Message, you Mallow-mallow!")]
    [InlineData("RK-3zllMQ-_-PLlMIi")]
    [InlineData("Henshin!")]
    public void SetOnSignalingToGetMainBodyFooterMessageHandlerTest_WhenCallsSetMainBodyFooterMessage_AndGetMainBodyFooterMessage(string message)
    {
        // Arrange
        _variable = "The main body is close.";

        // Act
        _mainBodyMngrSrvc.SetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
        _mainBodyMngrSrvc.SetMainBodyFooterMessage(message);
        var messageBuilt = _mainBodyMngrSrvc.GetMainBodyFooterMessage();

        // Assert
        Assert.Equal(message, messageBuilt);
        Assert.Equal("The main body is open.", _variable);

        _mainBodyMngrSrvc.UnsetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
    }

    [Fact]
    public void SetOnSignalingToGetMainBodyFooterMessageHandlerTest_WhenDoesNotCallAnyMessageBuilderMethods_JustGetMainBodyFooterMessage()
    {
        // Arrange
        _variable = "The main body is close.";

        // Act
        _mainBodyMngrSrvc.SetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
        var messageBuilt = _mainBodyMngrSrvc.GetMainBodyFooterMessage();

        // Assert
        Assert.NotNull(messageBuilt);
        Assert.Equal("", messageBuilt);
        Assert.Equal("The main body is close.", _variable);

        _mainBodyMngrSrvc.UnsetOnSignalingToGetMainBodyFooterMessageHandler(ChangeVariable);
    }

    private void ChangeVariable(object? sender, EventArgs args)
    {
        _variable = "The main body is open.";
    }
}
