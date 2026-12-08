using Microsoft.JSInterop;

namespace MS_WEB.Shared
{
    public class ScrollPositioner
    {
        private readonly IJSRuntime _jSRuntime;

        public ScrollPositioner(IJSRuntime jSRuntime)
        {
            _jSRuntime = jSRuntime;
        }

        public async Task ScrollToBookingRow(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToBookingRow", sv );
        }

        public async Task ScrollToContainerRow(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToContainerRow", sv);
        }

        public async Task ScrollToBlRow(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToBlRow", sv);
        }

        public async Task ScrollToListNoRow(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToListNoRow", sv);
        }

        public async Task scrollToContainer(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToContainer", sv);
        }

        public async Task ScrollToPortScheduleRowByEta(string sv)
        {
            await _jSRuntime.InvokeVoidAsync("scrollToRowByEta", sv);
        }
    }
}
