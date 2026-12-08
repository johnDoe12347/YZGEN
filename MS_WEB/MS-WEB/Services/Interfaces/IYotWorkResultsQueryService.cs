using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotWorkResultsQueryService
    {
        public ValueTask<List<YotWorkResult>> FetchByContainerNosAsync(List<string> containerInfoIdList, string operationCd, string workStateCd);
    }
}
