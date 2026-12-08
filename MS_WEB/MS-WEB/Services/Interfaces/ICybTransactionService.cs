using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICybTransactionService
    {
        public ValueTask SaveCybInformationAsync(MstNaccsCyb naccsCyb, List<MstNaccsContainer> naccsContainerList, MstContainer mstContainer, List<MstBl> mstBlList);
    }
}
