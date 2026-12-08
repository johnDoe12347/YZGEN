namespace MS_WEB.Pages.N4091
{
    public class FolderReadResult
    {
        public string FolderPath { get; set; }
        public List<TextFileData> FileContents { get; set; }
    }
    public class TextFileData
    {
        public string Name { get; set; }
        public string Content { get; set; }
        public string[] ContentArray { get; set; }
    }
}
