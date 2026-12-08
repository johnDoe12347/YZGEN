using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstEdiMonitorService
    {
        public ValueTask<List<MstEdiMonitor>> FetchByEdiTypeOperatorCdProcessTimeFromAndToAsync(string ediType, string operatorCd, DateTime? processTimeFrom, DateTime? processTimeTo);
    }
}
