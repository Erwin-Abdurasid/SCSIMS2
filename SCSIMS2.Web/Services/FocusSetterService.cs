namespace SCSIMS2.Web.Services;

public class FocusSetterService : IFocusSetterService
{
    private readonly IJSRuntime _jsRuntime;

    public FocusSetterService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async void FocusElement(string elementId)
    {
        await _jsRuntime.InvokeVoidAsync("focusElement", elementId);
    }
}