using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmVesselQueryService
    {
        public ValueTask<List<MsmVessel>> FetchAllAsync();
        public ValueTask<MsmVessel> FetchByVesselCdAsync(string vesselCd);
        public ValueTask<List<MsmVessel>> FetchByVesselCdListAsync(List<string> vesselCdList);
        public ValueTask<bool> HasSameVesselAsync(string vesselCd);
    }
}
