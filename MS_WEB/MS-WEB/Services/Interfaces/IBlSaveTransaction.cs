using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlSaveTransaction
    {
        public ValueTask ExecuteAsync(MstPortschedule portschedule, MstBl bl, List<MstContainer> blContainers, string oldSecondVesselCd, string oldSecondVoyageNo);
        public ValueTask MS003DeleteAsync(MstPortschedule portschedule, MstBl bl, List<MstContainer> blContainers);
        public ValueTask MS003ExecuteAsync(MstPortschedule portschedule, MstBl bl, List<MstContainer> blContainers);
    }
}
