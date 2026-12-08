using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmCommonCommandService : IMsmCommonCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmCommonCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmCommon common)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetMsmCommonAsync(common);

            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmCommon, common);
            else
                await CreateAsync(common);
        }

        public async ValueTask DeleteAsync(List<MsmCommon> commonList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var common in commonList)
                await ExecuteDeleteAsync(common);
        }

        private async ValueTask CreateAsync(MsmCommon common)
        {
            common.DeleteFlg = 0;
            common.CreateDt = DateTime.Now;

            _context.Entry(common).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmCommon currentMsmCommon, MsmCommon editedMsmCommon)
        {
            currentMsmCommon.Value1 = editedMsmCommon.Value1;
            currentMsmCommon.Value2 = editedMsmCommon.Value2;
            currentMsmCommon.Value3 = editedMsmCommon.Value3;
            currentMsmCommon.Value4 = editedMsmCommon.Value4;
            currentMsmCommon.Value5 = editedMsmCommon.Value5;
            currentMsmCommon.LastUpdatedByCd = editedMsmCommon.LastUpdatedByCd;
            currentMsmCommon.UpdateDt = DateTime.Now;

            _context.Entry(currentMsmCommon).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmCommon? currentMsmCommon)> TryGetMsmCommonAsync(MsmCommon common)
        {
            var targetMsmCommon = await _context.MsmCommons
                .FirstOrDefaultAsync(commonChange =>
                    commonChange.CommonDiv == common.CommonDiv
                    && commonChange.CommonCd == common.CommonCd);

            return (targetMsmCommon is not null, targetMsmCommon);
        }

        private async ValueTask ExecuteDeleteAsync(MsmCommon common)
        {
            var result = await TryGetMsmCommonAsync(common);

            if (!result.sameDataExists)
                return;

            result.currentMsmCommon.DeleteFlg = 1;
            result.currentMsmCommon.LastUpdatedByCd = common.LastUpdatedByCd;
            result.currentMsmCommon.UpdateDt = DateTime.Now;

            _context.Entry(result.currentMsmCommon).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
