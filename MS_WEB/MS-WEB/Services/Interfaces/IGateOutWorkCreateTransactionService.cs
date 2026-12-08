using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IGateOutWorkCreateTransactionService
    {
        public ValueTask<List<string>> CreateGateOutWorkAsync(MstContainer mstContainer, string userName);
        public ValueTask<List<string>> CreateEmptyVanWorkAsync(MstContainer mstContainer, MstContainer yardContainer, MstBooking mstBooking, string userName);
        public ValueTask CreateInspectionWorkAsync(MstContainer mstContainer);
        public ValueTask CreateForwardingWorkAsync(MstContainer mstContainer);
    }
}
