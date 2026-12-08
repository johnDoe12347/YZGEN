using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmFunctionAuthQueryService
    {
        public ValueTask<List<MsmFunctionAuth>> FetchByUserNameAsync(string userName);
    }
}
