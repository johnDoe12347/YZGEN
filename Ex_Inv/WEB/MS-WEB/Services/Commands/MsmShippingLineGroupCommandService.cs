using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;


namespace MS_WEB.Services.Commands
{
    public class MsmShippingLineGroupCommandService : IMsmShippingLineGroupCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmShippingLineGroupCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmShippingLineGroup shippingLineGroup, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetShippingLineGroupAsync(shippingLineGroup);
            if (result.sameDataExists)
                await UpdateAsync(result.currentShippingLineGroup, shippingLineGroup, userName);
            else
                await CreateAsync(shippingLineGroup, userName);
        }

        private async ValueTask CreateAsync(MsmShippingLineGroup shippingLineGroup, string userName)
        {
            shippingLineGroup.DeleteFlg = 0;
            shippingLineGroup.CreateDt = DateTime.Now;
            shippingLineGroup.UpdateDt = DateTime.Now;
            shippingLineGroup.LastUpdatedByCd = userName;

            _context.Entry(shippingLineGroup).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmShippingLineGroup currentShippingLineGroup, MsmShippingLineGroup editedShippingLineGroup, string userName)
        {
            currentShippingLineGroup.MainShippingLineCode = editedShippingLineGroup.MainShippingLineCode;
            currentShippingLineGroup.SubShippingLineCode = editedShippingLineGroup.SubShippingLineCode;
            currentShippingLineGroup.UpdateDt = DateTime.Now;
            currentShippingLineGroup.LastUpdatedByCd = userName;

            _context.Entry(currentShippingLineGroup).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmShippingLineGroup? currentShippingLineGroup)> TryGetShippingLineGroupAsync(MsmShippingLineGroup shippingLineGroup)
        {
            var targetShippingLineGroup = await _context.MsmShippingLineGroups.FindAsync(shippingLineGroup.Id);
            return (targetShippingLineGroup is not null, targetShippingLineGroup);
        }

        public async ValueTask DeleteAsync(List<MsmShippingLineGroup> shippingLineGroups, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var shippingLineGroup in shippingLineGroups)
                await DeleteAsync(shippingLineGroup, userName);
        }

        private async ValueTask DeleteAsync(MsmShippingLineGroup shippingLineGroup, string userName)
        {
            var result = await TryGetShippingLineGroupAsync(shippingLineGroup);
            if (!result.sameDataExists)
                return;

            var deletedShippingLineGroup = result.currentShippingLineGroup;
            deletedShippingLineGroup.LastUpdatedByCd = userName;
            deletedShippingLineGroup.DeleteFlg = 1;
            deletedShippingLineGroup.UpdateDt = DateTime.Now;

            _context.Entry(deletedShippingLineGroup).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}