using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Services.Commands
{
    public class YotWorkResultCommandService : IYotWorkResultCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public YotWorkResultCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }


        public async ValueTask SaveWorkEndDateAsync(YotWorkResult yotWorkResult)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetYotWorkResultAsync(yotWorkResult);
            if (result.sameDataExists)
                await UpdateWorkEndDateAsync(result.currentYotWorkResult, yotWorkResult);
            else
                throw new DataNotFoundException();
        }

        public async ValueTask SaveRequestingSendingEdifactAsync(YotWorkResult yotWorkResult)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetYotWorkResultAsync(yotWorkResult);
            if (result.sameDataExists)
                await UpdateRequestingSendingEdifactAsync(result.currentYotWorkResult, yotWorkResult);
            else
                throw new DataNotFoundException();
        }

        private async ValueTask<(bool sameDataExists, YotWorkResult? currentYotWorkResult)> TryGetYotWorkResultAsync(YotWorkResult yotWorkResult)
        {
            var targetYotWorkResult = await _context.YotWorkResults.FindAsync(yotWorkResult.OrderId);
            return (targetYotWorkResult is not null, targetYotWorkResult);
        }

        private async ValueTask UpdateWorkEndDateAsync(YotWorkResult currentYotWorkResult, YotWorkResult yotWorkResult)
        {
            currentYotWorkResult.WorkEndDt = yotWorkResult.WorkEndDt;
            currentYotWorkResult.LastUpdatedByCd = yotWorkResult.LastUpdatedByCd;
            currentYotWorkResult.UpdateDt = DateTime.Now;

            _context.Entry(currentYotWorkResult).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateRequestingSendingEdifactAsync(YotWorkResult currentYotWorkResult, YotWorkResult yotWorkResult)
        {
            currentYotWorkResult.IsRequestingSendingEdifact = true;
            currentYotWorkResult.LastUpdatedByCd = yotWorkResult.LastUpdatedByCd;
            currentYotWorkResult.UpdateDt = DateTime.Now;

            _context.Entry(currentYotWorkResult).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveIsRequestingSendingEdifactAsync(int orderID, bool status, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var wr = await _context.YotWorkResults
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.OrderId == orderID)
                .SingleOrDefaultAsync();

            if (wr == null) { return; }

            wr.IsRequestingSendingEdifact = status;
            wr.SentEdifactAt = null;
            wr.DeleteFlg = 0;
            wr.LastUpdatedByCd = userName;
            wr.UpdateDt = DateTime.Now;

            _context.Entry(wr).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteAsync(YotWorkResult yotWorkResult)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetWorkResultAsync(yotWorkResult);
            if (!result.sameDataExists)
                return;

            var deletedItem = result.currentItem;
            deletedItem.DeleteFlg = 1;
            _context.Entry(deletedItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, YotWorkResult? currentItem)> TryGetWorkResultAsync(YotWorkResult wr)
        {
            var target = await _context.YotWorkResults.FindAsync(wr.OrderId);
            return (target is not null, target);
        }
    }
}
