using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ShippingLinesDeleteTransactionService : IShippingLinesDeleteTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public ShippingLinesDeleteTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask ExecuteAsync(List<MsmShippingLine> shippingLines)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var shippingLine in shippingLines)
                await DeleteAsync(shippingLine);
        }

        private async ValueTask DeleteAsync(MsmShippingLine shippingLine)
        {
            var result = await TryGetShippingLineAsync(shippingLine);
            if (!result.sameDataExists)
                return;

            DeleteShippingLine(result.currentShippingLine);
            await DeleteDetensionSettingsAsync(result.currentShippingLine);
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmShippingLine? currentShippingLine)> TryGetShippingLineAsync(MsmShippingLine shippingLine)
        {
            var targetShippingLine = await _context.MsmShippingLines.FindAsync(shippingLine.ShippingCd);
            return (targetShippingLine is not null, targetShippingLine);
        }

        private void DeleteShippingLine(MsmShippingLine currentShippingLine)
        {
            currentShippingLine.DeleteFlg = 1;
            currentShippingLine.UpdateDt = DateTime.Now;
            currentShippingLine.LastUpdatedByCd = currentShippingLine.LastUpdatedByCd;
            _context.Entry(currentShippingLine).State = EntityState.Modified;
        }

        private async ValueTask DeleteDetensionSettingsAsync(MsmShippingLine deletedShippingLine)
        {
            var detensionSettings = await _context.MsmDetensionSettings
                .Where(detensionSetting => detensionSetting.ShippingCd == deletedShippingLine.ShippingCd)
                .ToListAsync();

            foreach (var detensionSetting in detensionSettings)
            {
                detensionSetting.DeleteFlg = 1;
                detensionSetting.UpdateDt = DateTime.Now;
                detensionSetting.LastUpdatedByCd = deletedShippingLine.LastUpdatedByCd;
                _context.Entry(detensionSetting).State = EntityState.Modified;
            }
        }
    }
}
