using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstEirPrintRequestTransactionService
    {
        public ValueTask SaveEirPrintRequestAsync(MstEirPrintRequest mstEirPrintRequest);
        public ValueTask SaveEirAndDamageDetailAsync(MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList);
    }
}
