using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmDemurragePriceCommandService : IMsmDemurragePriceCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MsmDemurragePriceCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmDemurragePrice demurragePrice, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchDemurragePriceAsync(demurragePrice);
            if (result.sameItemExists)
                await UpdateAsync(result.currentDemurragePrice, demurragePrice, userName);
            else
                await CreateAsync(demurragePrice, userName);
        }

        public async ValueTask CreateAsync(MsmDemurragePrice demurragePrice, string userName)
        {
            demurragePrice.DeleteFlg = 0;
            demurragePrice.CreateDt = DateTime.Now;
            demurragePrice.LastUpdatedByCd = userName;

            _context.Entry(demurragePrice).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateAsync(MsmDemurragePrice currentDemurragePrice, MsmDemurragePrice demurragePrice, string userName)
        {
            currentDemurragePrice.PresetName = demurragePrice.PresetName;
            currentDemurragePrice.ShippingCd = demurragePrice.ShippingCd;
            currentDemurragePrice.ContainerSize = demurragePrice.ContainerSize;
            currentDemurragePrice.ContainerType = demurragePrice.ContainerType;
            currentDemurragePrice.ApplicableLimitDays = demurragePrice.ApplicableLimitDays;
            currentDemurragePrice.UnitPrice = demurragePrice.UnitPrice;
            currentDemurragePrice.LastUpdatedByCd = userName;
            currentDemurragePrice.UpdateDt = DateTime.Now;

            _context.Entry(currentDemurragePrice).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteAsync(MsmDemurragePrice demurragePrice, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchDemurragePriceAsync(demurragePrice);
            if (result.sameItemExists)
            {
                result.currentDemurragePrice.DeleteFlg = 1;
                result.currentDemurragePrice.UpdateDt = DateTime.Now;
                result.currentDemurragePrice.LastUpdatedByCd = userName;

                _context.Entry(result.currentDemurragePrice).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            else
                return;
        }

        private async ValueTask<(bool sameItemExists, MsmDemurragePrice? currentDemurragePrice)> TryFetchDemurragePriceAsync(MsmDemurragePrice demurragePrice)
        {
            var targetDemurragePrice = await _context.MsmDemurragePrices
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == demurragePrice.Id);
            return (targetDemurragePrice is not null, targetDemurragePrice);
        }
    }
}
