using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmDemurrageFreeTimeCommandService : IMsmDemurrageFreeTimeCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MsmDemurrageFreeTimeCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmDemurrageFreeTime demurrageFreeTime, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchDemurrageFreeTimeAsync(demurrageFreeTime);
            if (result.sameItemExists)
                await UpdateAsync(result.currentDemurrageFreeTime, demurrageFreeTime, userName);
            else
                await CreateAsync(demurrageFreeTime, userName);
        }

        public async ValueTask CreateAsync(MsmDemurrageFreeTime demurrageFreeTime, string userName)
        {
            demurrageFreeTime.PresetName = demurrageFreeTime.PresetName;
            demurrageFreeTime.ShippingCd = demurrageFreeTime.ShippingCd;
            demurrageFreeTime.CountsHolidays = demurrageFreeTime.CountsHolidays;
            demurrageFreeTime.CountsSundays = demurrageFreeTime.CountsSundays;
            demurrageFreeTime.CountsSaturdays = demurrageFreeTime.CountsSaturdays;
            demurrageFreeTime.DeleteFlg = 0;
            demurrageFreeTime.CreateDt = DateTime.Now;
            demurrageFreeTime.LastUpdatedByCd = userName;

            _context.Entry(demurrageFreeTime).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateAsync(MsmDemurrageFreeTime currentDemurrageFreeTime, MsmDemurrageFreeTime demurrageFreeTime, string userName)
        {
            currentDemurrageFreeTime.PresetName = demurrageFreeTime.PresetName;
            currentDemurrageFreeTime.ShippingCd = demurrageFreeTime.ShippingCd;
            currentDemurrageFreeTime.ContainerType = demurrageFreeTime.ContainerType;
            currentDemurrageFreeTime.ApplicableLimitCount = demurrageFreeTime.ApplicableLimitCount;
            currentDemurrageFreeTime.CalculationPointType = demurrageFreeTime.CalculationPointType;
            currentDemurrageFreeTime.Days = demurrageFreeTime.Days;
            currentDemurrageFreeTime.CountsHolidays = demurrageFreeTime.CountsHolidays;
            currentDemurrageFreeTime.CountsSundays = demurrageFreeTime.CountsSundays;
            currentDemurrageFreeTime.CountsSaturdays = demurrageFreeTime.CountsSaturdays;
            currentDemurrageFreeTime.UpdateDt = DateTime.Now;
            currentDemurrageFreeTime.LastUpdatedByCd = userName;

            _context.Entry(currentDemurrageFreeTime).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteAsync(MsmDemurrageFreeTime demurrageFreeTime, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryFetchDemurrageFreeTimeAsync(demurrageFreeTime);
            if (result.sameItemExists)
            {
                result.currentDemurrageFreeTime.DeleteFlg = 1;
                result.currentDemurrageFreeTime.UpdateDt = DateTime.Now;
                result.currentDemurrageFreeTime.LastUpdatedByCd = userName;

                _context.Entry(result.currentDemurrageFreeTime).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            else
                return;
        }

        private async ValueTask<(bool sameItemExists, MsmDemurrageFreeTime? currentDemurrageFreeTime)> TryFetchDemurrageFreeTimeAsync(MsmDemurrageFreeTime demurrageFreeTime)
        {
            var targetDemurrageFreeTime = await _context.MsmDemurrageFreeTimes
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == demurrageFreeTime.Id);

            return (targetDemurrageFreeTime is not null, targetDemurrageFreeTime);
        }
    }
}
