using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmPrintersQueryService
    {
        public ValueTask<MsmPrinter> FetchByPrinterNoAsync(string PrinterNo);

        public ValueTask<List<MsmPrinter>> FetchAllAsync();
    }
}
