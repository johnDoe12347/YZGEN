using Microsoft.JSInterop;

namespace MS_WEB.Shared
{
    public class ClearInputDataList
    {
        private readonly IJSRuntime _jSRuntime;

        public ClearInputDataList(IJSRuntime jSRuntime)
        {
            _jSRuntime = jSRuntime;
        }

        public async Task ClearInputData(string inputId)
        {
            await _jSRuntime.InvokeVoidAsync("clearInputData", inputId);
        }
    }
}
