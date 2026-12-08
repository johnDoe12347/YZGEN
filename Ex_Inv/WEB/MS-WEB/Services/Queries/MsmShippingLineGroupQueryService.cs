using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;


namespace MS_WEB.Services.Queries
{
    public class MsmShippingLineGroupQueryService : IMsmShippingLineGroupQueryService
    {

        private readonly MSWeb01Context _context;

        public MsmShippingLineGroupQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmShippingLineGroup>> FetchAllAsync()
        {
            return await _context.MsmShippingLineGroups
                .AsNoTracking()
                .Where(shippingLineGroup => shippingLineGroup.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameShippingLineGroupAsync(MsmShippingLineGroup shippingLineGroup)
        {
            return await _context.MsmShippingLineGroups
                .AsNoTracking()
                .AnyAsync(msmShippingLineGroup => msmShippingLineGroup.DeleteFlg == 0
                && msmShippingLineGroup.MainShippingLineCode == shippingLineGroup.MainShippingLineCode
                && msmShippingLineGroup.SubShippingLineCode == shippingLineGroup.SubShippingLineCode);
        }
    }
}