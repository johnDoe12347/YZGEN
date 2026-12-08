using MS_WEB.Data;
using MS_WEB.Pages.MS129;

namespace MS_WEB.Services.Interfaces
{
    public interface IGateInWorkCreateTransactionService
    {
        public ValueTask<List<string>> CreateWorkExportInAsync(string userNm, MstContainer container, string toLoc);
        public ValueTask<List<string>> CreateWorkEmptyVanInAsync(string userNm, MstContainer container, string toLoc);
        public ValueTask CreateWorkInspectionInAsync(FGInspectionContainer fgInspectionContainer);
        public ValueTask CreateWorkInForwardingAsync(SelectForwardingContainer fgForwardingInquireInfo);
    }
}
