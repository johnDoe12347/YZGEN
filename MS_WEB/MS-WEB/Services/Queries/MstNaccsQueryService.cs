using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstNaccsQueryService : IMstNaccsQueryService
    {
        private readonly AomiMsContext _context;

        public MstNaccsQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MstNacc>> FetchByProcessTimeFromAndToAsync(DateTime processTimeFrom, DateTime processTimeTo)
        {
            return await _context.MstNaccs
                .AsNoTracking()
                .Where(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && mstNaccs.ProcessTime != null
                    && mstNaccs.ProcessTime >= processTimeFrom
                    && mstNaccs.ProcessTime <= processTimeTo)
                .ToListAsync();
        }

        public async ValueTask<List<MstNacc>> FetchImportNaccsListAsync(List<int> containerInfoIds, List<int?> portscheduleIds, List<int> blIds)
        {
            return await _context.MstNaccs
                .AsNoTracking()
                .Where(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && portscheduleIds.Contains(mstNaccs.PortScheduleId)
                    && blIds.Contains(mstNaccs.BlId.GetValueOrDefault())
                    && containerInfoIds.Contains(mstNaccs.ContainerInfoId.GetValueOrDefault()))
                .ToListAsync();
        }
        
        public async ValueTask<List<MstNacc>> FetchExportNaccsListAsync(List<int> containerInfoIds, List<int?> bookingIds, List<int?> portscheduleIds)
        {
            return await _context.MstNaccs
                .AsNoTracking()
                .Where(mstNaccs =>
                    mstNaccs.DeleteFlg == 0
                    && containerInfoIds.Contains(mstNaccs.ContainerInfoId.GetValueOrDefault())
                    && bookingIds.Contains(mstNaccs.BookingId.GetValueOrDefault())
                    && portscheduleIds.Contains(mstNaccs.PortScheduleId.GetValueOrDefault()))
                .ToListAsync();
        }        
    }
}
