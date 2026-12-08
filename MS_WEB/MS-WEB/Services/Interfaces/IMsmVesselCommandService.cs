using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmVesselCommandService
    {
        public ValueTask SaveAsync(MsmVessel vessel);
        public ValueTask DeleteAsync(List<MsmVessel> vesselList);
    }
}
