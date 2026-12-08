using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotEirQueryService
    {
        public ValueTask<YotEir> FetchByEirNoAsync(string eirNo);
    }
}
