using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IPortSchedulesQueryService
    {
        public ValueTask<MstPortschedule?> FetchByIdAsync(int id);
        public ValueTask<List<MstPortschedule>> FetchByEtaAsync(DateTime requestDate);
    }
}
