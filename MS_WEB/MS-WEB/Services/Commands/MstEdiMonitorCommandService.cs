using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS173;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstEdiMonitorCommandService : IMstEdiMonitorCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MstEdiMonitorCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask DeleteAsync(List<NaccsEdiDataForGridView> editedNaccsList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var editedNaccs in editedNaccsList)
            {
                var result = await TryGetNaccsAsync(editedNaccs);
                if (result.sameDataExists)
                {
                    await DeleteAsync(result.currentNaccs, editedNaccs.LastUpdatedByCd);
                }
            }
        }

        private async ValueTask DeleteAsync(MstEdiMonitor currentNaccs, string lastUpdatedByCd)
        {
            currentNaccs.DeleteFlg = 1;
            currentNaccs.UpdateDt = DateTime.Now;
            currentNaccs.LastUpdatedByCd = lastUpdatedByCd;

            _context.Entry(currentNaccs).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstEdiMonitor? currentNaccs)> TryGetNaccsAsync(NaccsEdiDataForGridView editedNaccs)
        {
            var targetNaccs = await _context.MstEdiMonitors
                .SingleOrDefaultAsync(mstEdiMonitors =>
                    mstEdiMonitors.DeleteFlg == 0
                    && mstEdiMonitors.MessegeId == editedNaccs.NaccsId
                    && mstEdiMonitors.UpdateDt == editedNaccs.UpdateDt);

            return (targetNaccs is not null, targetNaccs);
        }

        public async ValueTask SaveAsync(MstEdiMonitor mstEdiMonitor)
        {
            _context = await _factory.CreateDbContextAsync();
            await CreateAsync(mstEdiMonitor);
        }
        private async ValueTask CreateAsync(MstEdiMonitor mstEdiMonitor)
        {
            mstEdiMonitor.DeleteFlg = 0;
            mstEdiMonitor.CreateDt = DateTime.Now;
            mstEdiMonitor.UpdateDt = DateTime.Now;

            _context.Entry(mstEdiMonitor).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }
    }
}
