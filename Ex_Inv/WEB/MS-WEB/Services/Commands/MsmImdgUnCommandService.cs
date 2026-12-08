using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmImdgUnCommandService : IMsmImdgUnCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmImdgUnCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmImdgUn imdgUn)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetImdgUnAsync(imdgUn);
            if (result.sameDataExists)
                await UpdateAsync(result.currentImdgUn, imdgUn);
            else
                await CreateAsync(imdgUn);
        }

        public async ValueTask DeleteAsync(List<MsmImdgUn> imdgUnList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var imdgUn in imdgUnList)
            {
                await DeleteAsync(imdgUn);
            }
        }

        private async ValueTask DeleteAsync(MsmImdgUn imdgUn)
        {
            var result = await TryGetImdgUnAsync(imdgUn);
            if (!result.sameDataExists)
                return;

            var deletedImdgUn = result.currentImdgUn;
            deletedImdgUn.DeleteFlg = 1;
            deletedImdgUn.UpdateDt = DateTime.Now;
            deletedImdgUn.LastUpdatedByCd = imdgUn.LastUpdatedByCd;
            _context.Entry(deletedImdgUn).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MsmImdgUn imdgUn)
        {
            imdgUn.LastUpdatedByCd = imdgUn.LastUpdatedByCd;
            imdgUn.DeleteFlg = 0;
            imdgUn.CreateDt = DateTime.Now;
            imdgUn.UpdateDt = DateTime.Now;
            imdgUn.LastUpdatedByCd = imdgUn.LastUpdatedByCd;

            _context.Entry(imdgUn).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmImdgUn currentImdgUn, MsmImdgUn editedImdgUn)
        {
            currentImdgUn.LastUpdatedByCd = editedImdgUn.LastUpdatedByCd;
            currentImdgUn.ImdgUnNm = editedImdgUn.ImdgUnNm;
            currentImdgUn.DeleteFlg = 0;
            currentImdgUn.UpdateDt = DateTime.Now;

            _context.Entry(currentImdgUn).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmImdgUn? currentImdgUn)> TryGetImdgUnAsync(MsmImdgUn imdgUn)
        {
            var targetImdgUn = await _context.MsmImdgUns.FindAsync(imdgUn.ImdgUnDiv, imdgUn.ImdgUnCd);
            return (targetImdgUn is not null, targetImdgUn);
        }
    }
}
