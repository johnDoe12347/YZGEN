using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS174;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmShippingLineQueryService : IMsmShippingLineQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmShippingLineQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmShippingLine>> FetchAllAsync()
        {
            return await _context.MsmShippingLines
                .AsNoTracking()
                .Where(shippingLine => shippingLine.DeleteFlg == 0)
                .OrderBy(shippingLine => shippingLine.ShippingCd)
                .ToListAsync();
        }

        public async ValueTask<MsmShippingLine> FetchByShippingCdAsync(string shippingCd)
        {
            return await _context.MsmShippingLines
                .AsNoTracking()
                .SingleOrDefaultAsync(msmShippingLine =>
                    msmShippingLine.DeleteFlg == 0
                    && msmShippingLine.ShippingCd == shippingCd);
        }

        public async ValueTask<List<MsmShippingLine>> FetchByShippingCdListAsync(List<BlShippingForView> shippingCdList)
        {
            return await _context.MsmShippingLines
                .AsNoTracking()
                .Where(msmShippingLine =>
                    msmShippingLine.DeleteFlg == 0
                    && shippingCdList
                        .Select(blShippingCdNmJpn => blShippingCdNmJpn.ShippingCd).ToList()
                        .Contains(msmShippingLine.ShippingCd))
                .ToListAsync();
        }
    }
}
