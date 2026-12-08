using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICydTransactionService
    {
        public ValueTask SaveCydAsync(MstNaccsCyd naccsCyd, List<MstNaccsContainer> naccsContainerList, MstBl mstBl, List<MstContainer> mstContainerList);
    }
}
