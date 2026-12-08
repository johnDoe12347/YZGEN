using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmImdgUnQueryService
    {
        public ValueTask<List<MsmImdgUn>> FetchImdgAsync();
        public ValueTask<List<MsmImdgUn>> FetchUnAsync();
        public ValueTask<List<MsmImdgUn>> FetchAllAsync();
        public ValueTask<MsmImdgUn?> FetchByImdgDivAndImdgCdAsync(string ImdgUnCd);
        public ValueTask<MsmImdgUn?> FetchByUnDivAndUnCdAsync(string ImdgUnCd);
    }
}
