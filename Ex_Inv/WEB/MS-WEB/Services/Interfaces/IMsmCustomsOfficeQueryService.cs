using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using System.Threading.Tasks;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmCustomsOfficeQueryService
    {
        public ValueTask<List<MsmCustomsOffice>> FetchAllAsync();
    }
}
