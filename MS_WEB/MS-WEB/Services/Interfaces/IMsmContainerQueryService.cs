using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using System.Threading.Tasks;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmContainerQueryService
    {
        public ValueTask<List<MsmContainer>> FetchAllAsync();
        public ValueTask<List<MsmContainer>> FetchSocContainersAsync();
        public ValueTask<MsmContainer?> FetchByContainerNoAsync(MstContainer mstContainer);
        public ValueTask<MsmContainer> FetchByContainerNoAsync(string containerNo);
        public ValueTask<List<MsmContainer>> FetchAllContainerAsync();
        public ValueTask<List<string>> FetchContainerNoAsync();
        public ValueTask<bool> HasSameContainerAsync(string containerNo);
        public ValueTask<List<MsmContainer>> FetchByTosCstContainerNoListAsync(List<string> toscstContainerNoList);
    }
}
