using SCSIMS2.Web.EventArgsFiles;
using SCSIMS2.Web.Services;
using SCSIMS2.Web.Utilities;

namespace SCSIMS2.Tests.Web.Services;

public class NotificationServiceTests
{
    private readonly NotificationService _notifSrvc;
    private string _variable = "";

    public NotificationServiceTests()
    {
        _notifSrvc = new NotificationService();
    }

    [Fact]
    public void SetOnNotifyHandlerTest_WhenCallsOnNotifyHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _notifSrvc.SetOnNotifyHandler(ChangeVariable);
        _notifSrvc.OnNotifyHandler(CommandEnum.Create, NotificationStateEnum.Success);

        // Assert
        Assert.Equal("Create => Success", _variable);

        _notifSrvc.UnsetOnNotifyHandler(ChangeVariable);
    }

    [Fact]
    public void SetOnNotifyHandlerTest_WhenDoesNotCallOnNotifyHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _notifSrvc.SetOnNotifyHandler(ChangeVariable);

        // Assert
        Assert.Equal("", _variable);

        _notifSrvc.UnsetOnNotifyHandler(ChangeVariable);
    }

    private void ChangeVariable(object? sender, NotificationEventArgs args)
    {
        _variable = $"{args.Command.ToString()} => {args.State.ToString()}";
    }
}
