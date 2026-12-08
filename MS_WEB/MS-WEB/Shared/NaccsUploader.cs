using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Shared
{
    public class NaccsUploader
    {
        public FileUploader FileUploader { get; set; }

        private string RootPath => FileUploader.Configuration["App:NaccsRootPath"];

        public NaccsUploader(FileUploader fileUploader)
        {
            FileUploader = fileUploader;
        }

        public async ValueTask UploadAsync(IBrowserFile file, MstNacc naccs)
        {
            string content = await ReadFileContentAsync(file);
            string naccsType = GetNaccsType(naccs);
            var directory = Path.Combine(RootPath, naccs.NaccsFolder, naccsType);
            if (naccs.NaccsType == 3)
            {
                naccs.ShippingCd = GetShippingLineCode(content);
                directory = Path.Combine(directory, naccs.ShippingCd);
            }
            naccs.NaccsReceiveFile = file.Name;
            naccs.ProcessTime = DateTime.Now;

            CreateDirectoryIfNotExist(directory);
            using var writeStream = FileUploader.OpenWriteStream(naccs.NaccsReceiveFile, directory);
            using var streamWriter = new StreamWriter(writeStream);
            await streamWriter.WriteAsync(content);
        }

        private async ValueTask<string> ReadFileContentAsync(IBrowserFile file)
        {
            using var readStream = file.OpenReadStream();
            using var streamReader = new StreamReader(readStream);
            return await streamReader.ReadToEndAsync();
        }

        private static string GetNaccsType(MstNacc naccs)
        {
            var tmp = "";
            if (naccs.NaccsType == 3)
            {
                tmp = "IMI";
            }
            else if (naccs.NaccsType == 4)
            {
                tmp = "YPCS";
            }
            else if (naccs.NaccsType == 5)
            {
                tmp = "CODECO";
            }
            else if (naccs.NaccsType == 6)
            {
                tmp = "COARRI";
            }

            return tmp;
        }

        private static string GetShippingLineCode(string content)
        {
            string[] lines = content
                .Replace("\r\n", "\n")
                .Split(new[] { '\n', '\r' });
            var shippingLineCode = lines.Length > 7 ? lines[7] : "_others";    // 7 : 項番
            return shippingLineCode;
        }

        private void CreateDirectoryIfNotExist(string directory)
        {
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }
    }
}
