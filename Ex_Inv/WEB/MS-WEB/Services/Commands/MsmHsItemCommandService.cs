using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmHsItemCommandService : IMsmHsItemCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmHsItemCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmHsItem msmHsItem)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetMsmHsItemAsync(msmHsItem);

            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmHsItem, msmHsItem);
            else
                await CreateAsync(msmHsItem);
        }

        private async ValueTask CreateAsync(MsmHsItem msmHsItem)
        {
            msmHsItem.DeleteFlg = 0;
            msmHsItem.CreateDt = DateTime.Now;

            _context.Entry(msmHsItem).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmHsItem currentMsmHsItem, MsmHsItem editedMsmHsItem)
        {
            currentMsmHsItem.CommodityNmEng = editedMsmHsItem.CommodityNmEng;
            currentMsmHsItem.CommodityNmJpn = editedMsmHsItem.CommodityNmJpn;
            currentMsmHsItem.LastUpdatedByCd = editedMsmHsItem.LastUpdatedByCd;
            currentMsmHsItem.UpdateDt = DateTime.Now;
            currentMsmHsItem.DeleteFlg = 0;

            _context.Entry(currentMsmHsItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmHsItem? currentMsmHsItem)> TryGetMsmHsItemAsync(MsmHsItem msmHsItemChange)
        {
            var targetMsmHsItem = await _context.MsmHsItems
                .SingleOrDefaultAsync(msmHsItem => msmHsItem.HsCd == msmHsItemChange.HsCd);

            return (targetMsmHsItem is not null, targetMsmHsItem);
        }

        public async ValueTask DeleteAsync(List<MsmHsItem> msmHsItemList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var msmHsItem in msmHsItemList)
                await ExecuteDeleteAsync(msmHsItem);
        }

        private async ValueTask ExecuteDeleteAsync(MsmHsItem msmHsItem)
        {
            var result = await TryGetMsmHsItemAsync(msmHsItem);

            if (!result.sameDataExists)
                return;

            result.currentMsmHsItem.DeleteFlg = 1;
            result.currentMsmHsItem.LastUpdatedByCd = msmHsItem.LastUpdatedByCd;
            result.currentMsmHsItem.UpdateDt = DateTime.Now;

            _context.Entry(result.currentMsmHsItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
