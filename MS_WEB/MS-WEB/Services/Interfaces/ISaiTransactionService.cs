using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ISaiTransactionService
    {
        public ValueTask SaveSaiAsync(MstNaccsSai naccsSai, List<MstNaccsContainer> naccsContainerList, MstBl mstBl, List<MstContainer> mstContainerList);
    }
}
