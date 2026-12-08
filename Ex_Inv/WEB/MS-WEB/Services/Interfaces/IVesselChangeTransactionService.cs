using MS_WEB.Data;
using MS_WEB.Pages.MS023;

namespace MS_WEB.Services.Interfaces
{
    public interface IVesselChangeTransactionService
    {
        public ValueTask SaveChangedVessel(VesselForView editedVessel, string operatorCd, int naccsCyoCyaProcess, MstBooking mstBooking);
    }
}
