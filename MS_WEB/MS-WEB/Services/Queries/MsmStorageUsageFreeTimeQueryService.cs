using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmStorageUsageFreeTimeQueryService : IMsmStorageUsageFreeTimeQueryService
    {
        private readonly AomiMsContext _context;

        public MsmStorageUsageFreeTimeQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmStorageUsageFreeTime>> FetchStorageBillingListAsync(string shippingCode, User user)
        {
            return await _context.MsmStorageUsageFreeTimes
                .AsNoTracking()
                .Where(x => !x.IsDeleted
                && x.ShippingCode == shippingCode
                && x.OperatorCode == user.OperatorCode.Value)
                .ToListAsync();
        }
    }
}
