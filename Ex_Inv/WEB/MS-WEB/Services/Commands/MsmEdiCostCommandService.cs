using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmEdiCostCommandService : IMsmEdiCostCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmEdiCostCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmEdicost msmEdiCost)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetMsmEdiCostAsync(msmEdiCost);

            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmEdicost, msmEdiCost);
            else
                await CreateAsync(msmEdiCost);
        }

        private async ValueTask UpdateAsync(MsmEdicost currentMsmEdicost, MsmEdicost msmEdiCost)
        {
            currentMsmEdicost.CostCode = msmEdiCost.CostCode;
            currentMsmEdicost.Price = msmEdiCost.Price;
            currentMsmEdicost.Description = msmEdiCost.Description;
            currentMsmEdicost.LastUpdatedByCd = msmEdiCost.LastUpdatedByCd;
            currentMsmEdicost.UpdateDt = DateTime.Now;
            currentMsmEdicost.DeleteFlg = 0;

            _context.Entry(currentMsmEdicost).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MsmEdicost msmEdiCost)
        {
            msmEdiCost.DeleteFlg = 0;
            msmEdiCost.LastUpdatedByCd = msmEdiCost.LastUpdatedByCd;
            msmEdiCost.CreateDt = DateTime.Now;

            _context.Entry(msmEdiCost).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmEdicost? currentMsmEdicost)> TryGetMsmEdiCostAsync(MsmEdicost msmEdiCost)
        {
            var targetMsmEdiCost = await _context.MsmEdicosts
                .FirstOrDefaultAsync(cost =>
                    cost.Id == msmEdiCost.Id);

            return (targetMsmEdiCost is not null, targetMsmEdiCost);
        }

        public async ValueTask DeleteAsync(List<MsmEdicost> ediCostList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var ediCost in ediCostList)
                await ExecuteDeleteAsync(ediCost);
        }

        private async ValueTask ExecuteDeleteAsync(MsmEdicost ediCost)
        {
            var result = await TryGetMsmEdiCostAsync(ediCost);
            if (!result.sameDataExists)
                return;

            result.currentMsmEdicost.DeleteFlg = 1;
            result.currentMsmEdicost.UpdateDt = DateTime.Now;
            result.currentMsmEdicost.LastUpdatedByCd = ediCost.LastUpdatedByCd;

            _context.Entry(result.currentMsmEdicost).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
