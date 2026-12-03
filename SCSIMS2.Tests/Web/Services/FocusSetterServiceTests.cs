using Bunit;
using Microsoft.Extensions.DependencyInjection;
using SCSIMS2.Web.Services;
using SCSIMS2.Web.Services.Contracts;

namespace SCSIMS2.Tests.Web.Services;

public class FocusSetterServiceTests : TestContext
{
    [Fact]
    public void FocusElementTest()
    {
        // Arrange
        Services.AddSingleton<IFocusSetterService>(new FocusSetterService(JSInterop.JSRuntime));
        var res = JSInterop.SetupVoid("focusElement", "first").SetVoidResult();

        var srvc = Services.GetRequiredService<IFocusSetterService>();

        // Act
        srvc.FocusElement("first");

        // Assert
        res.VerifyInvoke("focusElement");
    }
}