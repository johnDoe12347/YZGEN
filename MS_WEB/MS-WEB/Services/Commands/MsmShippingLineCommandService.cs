using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmShippingLineCommandService : IMsmShippingLineCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MsmShippingLineCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmShippingLine shippingLine, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchShippingLineAsync(shippingLine);
            if (result.sameItemExists)
                await UpdateAsync(result.currentShippingLine, shippingLine, userName);
            else
                await CreateAsync(shippingLine, userName);
        }

        private async ValueTask CreateAsync(MsmShippingLine shippingLine,string userName)
        {
            shippingLine.CreateDt = DateTime.Now;
            shippingLine.LastUpdatedByCd = userName;
            shippingLine.DeleteFlg = 0;

            _context.Entry(shippingLine).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmShippingLine currentShippingLine, MsmShippingLine shippingLine, string userName)
        {
            currentShippingLine.ShippingNmEng = shippingLine.ShippingNmEng;
            currentShippingLine.ShippingNmJpn = shippingLine.ShippingNmJpn;
            currentShippingLine.NaccsCd = shippingLine.NaccsCd;
            currentShippingLine.BackColor = shippingLine.BackColor;
            currentShippingLine.TextColor = shippingLine.TextColor;
            currentShippingLine.AdminAddress = shippingLine.AdminAddress;
            currentShippingLine.NmOfRepresentative = shippingLine.NmOfRepresentative;
            currentShippingLine.UpdateDt = DateTime.Now;
            currentShippingLine.LastUpdatedByCd = userName;

            _context.Entry(currentShippingLine).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameItemExists, MsmShippingLine? currentShippingLine)> TryFetchShippingLineAsync(MsmShippingLine shippingLine)
        {
            var targetShippingLine = await _context.MsmShippingLines.FindAsync(shippingLine.ShippingCd);
            return (targetShippingLine is not null, targetShippingLine);
        }
    }
}
