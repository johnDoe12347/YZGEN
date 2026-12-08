using CsvHelper;
using CsvHelper.Configuration;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;
using System.IO;
using System.Text;

namespace MS_WEB.Shared
{
    public class CsvOutputter<T>
    {
        private static readonly string _extension = ".csv";
        private static readonly Encoding _encoding = Encoding.UTF8;
        private static readonly CultureInfo _cultureInfo = new CultureInfo("ja-JP");
        private static readonly CsvConfiguration _configuration = new CsvConfiguration(_cultureInfo)
        {
            Encoding = _encoding,
            Quote = '"',
            ShouldQuote = (context) => true
        };
        private FileDownloader _fileDownloader;

        public CsvOutputter(FileDownloader fileDownloader)
        {
            _fileDownloader = fileDownloader;
        }

        public async ValueTask OutputAsync(ICsvFile<T> file)
        {
            using var stream = new MemoryStream();
            using var streamWriter = new StreamWriter(stream, _encoding);
            using var csvWriter = new CsvWriter(streamWriter, _configuration);
            csvWriter.Context.RegisterClassMap(file.ClassMap);

            if (file.HasHeader)
            {
                csvWriter.WriteHeader<T>();
                csvWriter.NextRecord();
            }
            await csvWriter.WriteRecordsAsync(file.Body);

            await streamWriter.FlushAsync();
            stream.Position = 0;
            await _fileDownloader.DownloadAsync(stream, file.Name + _extension);
        }
    }
}
