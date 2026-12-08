using Microsoft.JSInterop;

namespace MS_WEB.Shared
{
    public class FileDownloader
    {
        private readonly IJSRuntime _jSRuntime;

        public FileDownloader(IJSRuntime jSRuntime)
        {
            _jSRuntime = jSRuntime;
        }

        public async ValueTask DownloadAsync(Stream fileStream, string fileName)
        {
            using var streamReference = new DotNetStreamReference(stream: fileStream);
            await _jSRuntime.InvokeVoidAsync("downloadFileFromStream", fileName, streamReference);
        }

    }
}
