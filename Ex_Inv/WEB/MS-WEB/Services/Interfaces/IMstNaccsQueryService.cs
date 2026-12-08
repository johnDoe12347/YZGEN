using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstNaccsQueryService
    {
        public ValueTask<List<MstNacc>> FetchByProcessTimeFromAndToAsync(DateTime processTimeFrom, DateTime processTimeTo);
        public ValueTask<bool> HasSameNaccsAsync(int naccsId, DateTime? updateDt);
    }
}
