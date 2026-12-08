using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IEmptyContainerSaveTransactionService
    {
        public ValueTask SaveEmptyContainerAsync(MstContainer mstContainer);
    }
}
