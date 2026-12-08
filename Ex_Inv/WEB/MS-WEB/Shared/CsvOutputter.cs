using Csv;
using System.Text;

namespace MS_WEB.Shared
{
    public class CsvOutputter
    {
        private static readonly string _extension = ".csv";
        private static readonly Encoding _encoding = Encoding.GetEncoding("Shift_JIS");
        private FileDownloader _fileDownloader;

        public CsvOutputter(FileDownloader fileDownloader)
        {
            _fileDownloader = fileDownloader;
        }

        public async ValueTask OutputAsync(ICsvFile file)
        {
            var text = WriteTextAsync(file);
            await DownloadFileAsync(file.Name, text);
        }

        private static string WriteTextAsync(ICsvFile file)
        {
            var records = file.Body.Select(record => record.Data);
            return CsvWriter.WriteToText(file.Header.Data, records, ',', !file.HasHeader);
        }

        private async ValueTask DownloadFileAsync(string fileName, string text)
        {
            var buffer = _encoding.GetBytes(text);
            using var memoryStream = new MemoryStream(buffer);
            await _fileDownloader.DownloadAsync(memoryStream, fileName + _extension);
        }
    }
}
