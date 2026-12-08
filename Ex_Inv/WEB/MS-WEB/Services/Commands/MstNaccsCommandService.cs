using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS173;
using MS_WEB.Pages.MS174;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Commands
{
    public class MstNaccsCommandService : IMstNaccsCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MstNaccsCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask UpdateAsync(List<NaccsEdiDataForGridView> editedNaccsList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var editedNaccs in editedNaccsList)
            {
                var result = await TryGetNaccsAsync(editedNaccs);

                if (result.sameDataExists)
                {
                    await UpdateAsync(result.currentNaccs, editedNaccs.LastUpdatedByCd);
                }
            }
        }

        private async ValueTask UpdateAsync(MstNacc currentNaccs, string lastUpdatedByCd)
        {
            currentNaccs.SendrequestFlag = 1;
            currentNaccs.UpdateDt = DateTime.Now;
            currentNaccs.LastUpdatedByCd = lastUpdatedByCd;

            _context.Entry(currentNaccs).State = EntityState.Modified;
            await _context.SaveChangesAsync();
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

        private async ValueTask DeleteAsync(MstNacc currentNaccs, string lastUpdatedByCd)
        {
            currentNaccs.DeleteFlg = 1;
            currentNaccs.UpdateDt = DateTime.Now;
            currentNaccs.LastUpdatedByCd = lastUpdatedByCd;

            _context.Entry(currentNaccs).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstNacc? currentNaccs)> TryGetNaccsAsync(NaccsEdiDataForGridView editedNaccs)
        {
            var targetNaccs = await _context.MstNaccs
                .SingleOrDefaultAsync(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && mstNaccs.NaccsId == editedNaccs.NaccsId
                    && mstNaccs.UpdateDt == editedNaccs.UpdateDt);

            return (targetNaccs is not null, targetNaccs);
        }

        public async ValueTask SaveAsync(BlShippingForView blShipping)
        {
            _context = await _factory.CreateDbContextAsync();

            await CreateNaccsImiAsync(blShipping);
        }

        private async ValueTask CreateNaccsImiAsync(BlShippingForView blShipping)
        {
            MstNacc naccsImi = new MstNacc();

            naccsImi.NaccsType = MswCode.NaccsType.IMI;
            naccsImi.NaccsFolder = nameof(MswCode.NaccsType.IMI);
            naccsImi.SendrequestFlag = 1;
            naccsImi.PortScheduleId = blShipping.PortScheduleId;
            naccsImi.ShippingCd = blShipping.ShippingCd;
            naccsImi.CreateDt = DateTime.Now;
            naccsImi.DeleteFlg = 0;

            _context.Entry(naccsImi).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask CreateAsync(List<MstNacc> naccsList)
        {
            foreach (var naccs in naccsList)
            {
                var result = await TryGetNaccsAsync(naccs);
                if (result.sameDataExists)
                    continue;

                naccs.CreateDt = DateTime.Now;
                naccs.UpdateDt = DateTime.Now;
                naccs.DeleteFlg = 0;
                _context.Entry(naccs).State = EntityState.Added;
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstNacc? currentNaccs)> TryGetNaccsAsync(MstNacc naccs)
        {
            var targetNaccs = await _context.MstNaccs
                .SingleOrDefaultAsync(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && mstNaccs.NaccsId == naccs.NaccsId
                    && mstNaccs.UpdateDt == naccs.UpdateDt);

            return (targetNaccs is not null, targetNaccs);
        }
    }
}
