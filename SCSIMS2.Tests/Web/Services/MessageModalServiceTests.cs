using Moq;
using SCSIMS2.Web.EventArgsFiles;
using SCSIMS2.Web.Services;
using SCSIMS2.Web.Utilities;

namespace SCSIMS2.Tests.Web.Services;

public class MessageModalServiceTests
{
    private readonly MessageModalService _messModSrvc;
    private string _variable = "";
    private string _variable2 = "";

    public MessageModalServiceTests()
    {
        _messModSrvc = new MessageModalService();
    }

    [Fact]
    public void SetOnOpenMessageModalHandlerTest_WhenCallsOnOpeningMessageModal()
    {
        // Arrange
        _variable = "";
        _variable2 = "";

        // Act
        _messModSrvc.SetOnOpenMessageModalHandler(ChangeVariable);
        _messModSrvc.OnOpeningMessageModal("Kamen Rider 000", "Henshin", MessageTypeEnum.OK,
            () => _variable2 = "TaToBa Combo");

        // Assert
        Assert.Equal("Kamen Rider 000: Henshin (OK)", _variable);
        Assert.Equal("TaToBa Combo", _variable2);

        _messModSrvc.UnsetOnOpenMessageModalHandler(ChangeVariable);
    }

    [Fact]
    public void SetOnOpenMessageModalHandlerTest_WhenDoesNotCallOnOpeningMessageModal()
    {
        // Arrange
        _variable = "";
        _variable2 = "";

        // Act
        _messModSrvc.SetOnOpenMessageModalHandler(ChangeVariable);

        // Assert
        Assert.Equal("", _variable);
        Assert.Equal("", _variable2);

        _messModSrvc.UnsetOnOpenMessageModalHandler(ChangeVariable);
    }

    private void ChangeVariable(object? sender, MessageModalEventArgs args)
    {
        _variable = $"{args.Title}: {args.Message} ({args.MessageType.ToString()})";

        args.OnOKClicked?.Invoke();
    }
}
