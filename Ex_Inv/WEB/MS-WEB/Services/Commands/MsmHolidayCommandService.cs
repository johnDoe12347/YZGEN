using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmHolidayCommandService : IMsmHolidayCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;

        public MsmHolidayCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(List<MsmHoliday> msmHolidays)
        {
            var context = await _factory.CreateDbContextAsync();
            var currentHolidays = await context.MsmHolidays.ToArrayAsync();
            context.MsmHolidays.RemoveRange(currentHolidays);
            await context.SaveChangesAsync();

            await context.AddRangeAsync(msmHolidays);
            await context.SaveChangesAsync();
        }
    }
}
