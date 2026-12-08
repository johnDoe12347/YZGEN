using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotYardQueryService
    {
        public ValueTask<List<string>> FetchAllAsync();
        public ValueTask<YotYard> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<YotYard>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        public ValueTask<YotYard> FetchByContainerInfoIdAndStackStatusAsync(int containerInfoId);
        public ValueTask<YotYard> FetchByContainerNoAndStackStatusAsync(string? containerNo);
        public ValueTask<List<YotYard>> FetchYodYardAysnc();
    }
}
