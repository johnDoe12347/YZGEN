using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IEdiMfrTransactionService
    {
        public ValueTask SaveBlAndContainersInfo(MstPortschedule mstPortschedule, MstBl mstBl, List<MsmContainer> msmContainers, List<MstContainer> mstContainers, string fileName);
    }
}
