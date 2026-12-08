using Microsoft.AspNetCore.Components.Forms;

namespace MS_WEB.Shared
{
    public class FileUploader
    {
        public IWebHostEnvironment Environment { get; }
        public IConfiguration Configuration { get; }
        private static int KiloOfBinary => 1024;
        // TODO: 最もらしい値を考える
        private long MaxFileSize { get; set; } = 15 * KiloOfBinary;


        //public CommandProgress Progress { get; private set; } = new();

        public FileUploader(IWebHostEnvironment environment, IConfiguration configuration)
        {
            Environment = environment;
            Configuration = configuration;
        }

        public async ValueTask UploadAsync(IBrowserFile file, string? fileName = null, string? directory = null)
        {
            //Progress.Start();
            try
            {
                using var writeStream = OpenWriteStream(fileName ?? file.Name, Environment.ContentRootPath/*, _environment.EnvironmentName*/);
                using var readStream = file.OpenReadStream(MaxFileSize);

                var buffer = new byte[10 * KiloOfBinary];
                int bytesRead = 0;
                int totalBytesRead = 0;
                while ((bytesRead = await readStream.ReadAsync(buffer)) != 0)
                {
                    await writeStream.WriteAsync(buffer, 0, bytesRead);

                    totalBytesRead += bytesRead;
                    //Progress.Update(totalBytesRead, file.Size);
                }
            }
            finally
            {
                //Progress.Finish();
            }
        }

        public static FileStream OpenWriteStream(string fileName, string? directory)
        {
            string? path;
            if (directory is null)
                path = fileName;
            else
                path = Path.Combine(directory, fileName);

            return new FileStream(path, FileMode.Create);
        }
    }
}
