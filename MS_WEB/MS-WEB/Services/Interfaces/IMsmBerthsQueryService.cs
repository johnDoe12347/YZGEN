using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmBerthsQueryService
    {
        public ValueTask<List<MsmBerth>> FetchAllAsync();

        public ValueTask<MsmBerth> FetchByNameAsync(string berthCd);
    }
}
