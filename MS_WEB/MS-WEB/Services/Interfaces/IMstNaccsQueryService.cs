using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstNaccsQueryService
    {
        public ValueTask<List<MstNacc>> FetchByProcessTimeFromAndToAsync(DateTime processTimeFrom, DateTime processTimeTo);
        public ValueTask<List<MstNacc>> FetchImportNaccsListAsync(List<int> containerInfoIds, List<int?> portscheduleIds, List<int> blIds);
        public ValueTask<List<MstNacc>> FetchExportNaccsListAsync(List<int> containerInfoIds, List<int?> bookingIds, List<int?> portscheduleIds);
    }
}
