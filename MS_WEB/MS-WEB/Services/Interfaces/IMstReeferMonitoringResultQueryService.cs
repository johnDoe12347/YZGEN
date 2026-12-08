using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstReeferMonitoringResultQueryService
    {
        public ValueTask<List<MstReeferMonitoringResult>> FetchByContainerInfoIdAsync(List<int> containerInfoId);
    }
}
