using ClosedXML.Excel;

namespace MS_WEB.Pages.MS184
{
    public interface IMs184ExcelWriter
    {
        public ValueTask<Stream> WriteAsync(List<WorkingContainer> workingContainerList);
    }
}
