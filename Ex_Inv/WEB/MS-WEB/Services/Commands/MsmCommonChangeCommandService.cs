using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmCommonChangeCommandService : IMsmCommonChangeCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmCommonChangeCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmCommonChange commonChange)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetMsmCommonChangeAsync(commonChange);

            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmCommonChange, commonChange);
            else
                await CreateAsync(commonChange);
        }

        public async ValueTask DeleteAsync(List<MsmCommonChange> commonChangeList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var commonChange in commonChangeList)
                await ExecuteDeleteAsync(commonChange);
        }

        private async ValueTask CreateAsync(MsmCommonChange commonChange)
        {
            commonChange.DeleteFlg = 0;
            commonChange.CreateDt = DateTime.Now;
            commonChange.UpdateDt = DateTime.Now;
            commonChange.LastUpdatedByCd = commonChange.LastUpdatedByCd;

            _context.Entry(commonChange).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmCommonChange currentMsmCommonChange, MsmCommonChange editedMsmCommonChange)
        {
            currentMsmCommonChange.Value1 = editedMsmCommonChange.Value1;
            currentMsmCommonChange.Value2 = editedMsmCommonChange.Value2;
            currentMsmCommonChange.Value3 = editedMsmCommonChange.Value3;
            currentMsmCommonChange.Value4 = editedMsmCommonChange.Value4;
            currentMsmCommonChange.Value5 = editedMsmCommonChange.Value5;
            currentMsmCommonChange.LastUpdatedByCd = editedMsmCommonChange.LastUpdatedByCd;
            currentMsmCommonChange.UpdateDt = DateTime.Now;
            currentMsmCommonChange.DeleteFlg = 0;

            _context.Entry(currentMsmCommonChange).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmCommonChange? currentMsmCommonChange)> TryGetMsmCommonChangeAsync(MsmCommonChange msmCommonChange)
        {
            var targetMsmCommonChange = await _context.MsmCommonChanges
                .FirstOrDefaultAsync(commonChange =>
                    commonChange.CommonDiv == msmCommonChange.CommonDiv
                    && commonChange.CommonCd == msmCommonChange.CommonCd);

            return (targetMsmCommonChange is not null, targetMsmCommonChange);
        }

        private async ValueTask ExecuteDeleteAsync(MsmCommonChange commonChange)
        {
            var result = await TryGetMsmCommonChangeAsync(commonChange);

            if (!result.sameDataExists)
                return;

            result.currentMsmCommonChange.DeleteFlg = 1;
            result.currentMsmCommonChange.LastUpdatedByCd = commonChange.LastUpdatedByCd;
            result.currentMsmCommonChange.UpdateDt = DateTime.Now;

            _context.Entry(result.currentMsmCommonChange).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
