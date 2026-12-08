using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IContainerInfoAttributesTransactionService
    {
        public ValueTask SaveContainerInfoAttributesAsync(MstContainer mstContainer, MsmContainer msmContainer);
    }
}
