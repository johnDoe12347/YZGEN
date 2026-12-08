using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMhoTransactionService
    {
        public ValueTask SaveMhoInformationAsync(MstNaccsMho naccsMho, MstInspection inspection);
    }
}
