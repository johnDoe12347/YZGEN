using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmDamageTypesQueryService : IMsmDamageTypesQueryService
    {
        private readonly AomiMsContext _context;

        public MsmDamageTypesQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmDamageType>> FetchAllAsync()
        {
            return await _context.MsmDamageTypes
                .AsNoTracking()
                .OrderBy(MsmDamageType => MsmDamageType.Id)
                .ToListAsync();
        }
    }
}
