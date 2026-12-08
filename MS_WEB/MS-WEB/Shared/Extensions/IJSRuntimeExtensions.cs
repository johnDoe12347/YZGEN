using Microsoft.JSInterop;

namespace MS_WEB.Shared.Extensions
{
    public static class IJSRuntimeExtensions
    {
        public static async ValueTask OpenSamplePrint(this IJSRuntime jSRuntime)
        {
            await jSRuntime.OpenPageWithNewTab("sample-print");
        }

        private static async ValueTask OpenPageWithNewTab(this IJSRuntime jSRuntime, string url)
        {
            await jSRuntime.InvokeVoidAsync("window.open", url);
        }
    }
}
