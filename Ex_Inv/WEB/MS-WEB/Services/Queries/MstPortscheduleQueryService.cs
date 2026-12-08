using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstPortscheduleQueryService : IMstPortscheduleQueryService
    {
        private readonly MSWeb01Context _context;

        public MstPortscheduleQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MstPortschedule>> FetchAllAsync()
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MstPortschedule> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPortschedule => mstPortschedule.PortScheduleId == portScheduleId
                && mstPortschedule.OperatorCd == operatorCd
                && mstPortschedule.DeleteFlg == 0);
        }

        public async ValueTask<MstPortschedule> FetchByShippingCdAsync(string shippingCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => mstPortschedule.ShippingCd == shippingCd)
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<bool> ContainsSameVesselCdOfImpVoyageNoAsync(string vesselCd, string impVoyageNo)
        {
            if (vesselCd == null || impVoyageNo == null)
                return false;

            var targetPortSchedule = await _context.MstPortschedules
                .AsNoTracking()
                .FirstOrDefaultAsync(mstPortschedule => mstPortschedule.VesselCd == vesselCd
                && mstPortschedule.ImpVoyageNo == impVoyageNo
                && mstPortschedule.DeleteFlg == 0);

            if (targetPortSchedule == null)
                return false;

            return true;
        }

        public async ValueTask<bool> ContainsSameVesselCdOfExpVoyageNoAsync(string vesselCd, string expVoyageNo)
        {
            if (vesselCd == null || expVoyageNo == null)
                return false;

            var targetPortSchedule = await _context.MstPortschedules
                .AsNoTracking()
                .FirstOrDefaultAsync(mstPortschedule => mstPortschedule.VesselCd == vesselCd
                && mstPortschedule.ExpVoyageNo == expVoyageNo
                && mstPortschedule.DeleteFlg == 0);

            if (targetPortSchedule == null)
                return false;

            return true;
        }

        public async ValueTask<List<MstPortschedule>> FetchImportPortscheduleAsync(string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0
                && mstPortschedule.OperatorCd == operatorCd
                && !string.IsNullOrEmpty(mstPortschedule.ImpVoyageNo))
                .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                .ThenBy(mstPortschedule => mstPortschedule.ImpVoyageNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchExportPortscheduleAsync(string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0
                && mstPortschedule.OperatorCd == operatorCd
                && !string.IsNullOrEmpty(mstPortschedule.ExpVoyageNo))
                .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                .ThenBy(mstPortschedule => mstPortschedule.ExpVoyageNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchSameVesselCdAsync(string vesselCd)
        {
            return await _context.MstPortschedules
                .Where(mstPortschedule => mstPortschedule.VesselCd == vesselCd)
                .ToListAsync();
        }

        public async ValueTask<MstPortschedule?> FetchbyVesselCdAndExpVoyageNoAsync(string vesselCd, string expVoyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .SingleOrDefaultAsync(mstPortschedule
                => mstPortschedule.DeleteFlg == 0
                && mstPortschedule.VesselCd == vesselCd
                && mstPortschedule.ExpVoyageNo == expVoyageNo
                );
        }

        public async ValueTask<List<MstPortschedule>> GetPortschedulesAsync(string vesselCd, DateTime? date, string operatorCd)
        {
            if (date is DateTime date1)
                return await GetPortschedulesAsync(vesselCd, date1, operatorCd);

            return await _context.MstPortschedules
                .Where(mstPortschedule => mstPortschedule.VesselCd == vesselCd
                && mstPortschedule.DeleteFlg == 0)
                .ToListAsync();
        }

        private async ValueTask<List<MstPortschedule>> GetPortschedulesAsync(string vesselCd, DateTime date, string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    (string.IsNullOrWhiteSpace(vesselCd)
                        || mstPortschedule.VesselCd == vesselCd)
                    && mstPortschedule.Eta >= date.Date.AddDays(-14)
                    && mstPortschedule.Eta <= date.Date.AddDays(14)
                    && mstPortschedule.OperatorCd == operatorCd
                    && mstPortschedule.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchIncompleteImportAsync(string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => !string.IsNullOrEmpty(mstPortschedule.ImpVoyageNo))
                .Where(mstPortschedule => mstPortschedule.FinishedFlg != 1)
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0)
                .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd)
                .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchIncompleteExportAsync(string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => !string.IsNullOrEmpty(mstPortschedule.ExpVoyageNo))
                .Where(mstPortschedule => mstPortschedule.FinishedFlg != 1)
                .Where(mstPortschedule => mstPortschedule.DeleteFlg == 0)
                .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd)
                .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                .ToListAsync();
        }

        public async ValueTask<MstPortschedule> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId);
        }

        public async ValueTask<List<int>> FetchImportContainersAsync()
        {
            DateTime now = DateTime.Now;

            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(portshedule =>
                    portshedule.DeleteFlg == 0
                    && portshedule.FinishedFlg != 1
                    && portshedule.Etd > now)
                .Select(portSchedule => portSchedule.PortScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<int>> FetchExportContainersAsync()
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(portshedule =>
                    portshedule.DeleteFlg == 0
                    && portshedule.FinishedFlg != 1)
                .Select(portSchedule => portSchedule.PortScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<string>> FetchPortScheduleIdByVesselCdAndImpVoyageNoAsync(string vesselCd, string impVoyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    mstPortschedule.VesselCd == vesselCd
                    && mstPortschedule.ImpVoyageNo == impVoyageNo
                    && mstPortschedule.DeleteFlg == 0)
                .Select(mstPortschedule => mstPortschedule.PortScheduleId.ToString())
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MstPortschedules
                .Where(mstPortschedule =>
                    mstPortschedule.DeleteFlg == 0
                    && mstPortschedule.OperatorCd == operatorCd)
                .OrderByDescending(mstPortschedule => mstPortschedule.Eta == null)
                .ThenBy(mstPortschedule => mstPortschedule.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchExportPortScheduleByVesselCdListAndOperatorCdAsync(List<string> vesselCdList, string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.FinishedFlg != 1
                    && !string.IsNullOrWhiteSpace(x.ExpVoyageNo)
                    && x.OperatorCd == operatorCd
                    && vesselCdList.Contains(x.VesselCd))
                .OrderByDescending(x => x.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByVesselCdListAndOperatorCdAsync(List<string> vesselCdList, string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.FinishedFlg != 1
                    && !string.IsNullOrWhiteSpace(x.ExpVoyageNo)
                    && x.OperatorCd == operatorCd
                    && vesselCdList.Contains(x.VesselCd))
                .OrderByDescending(x => x.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByVesselCdAndOperatorCdAsync(string vesselCd, string operatorCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(portschedule =>
                    portschedule.DeleteFlg == 0
                    && portschedule.VesselCd == vesselCd
                    && portschedule.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByPortscheduleIdListAsync(List<int?> portscheduleIdList)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(portschedule =>
                    portschedule.DeleteFlg == 0
                    && portscheduleIdList.Contains(portschedule.PortScheduleId))
                .ToListAsync();
        }

        public async ValueTask<bool> IsUsingSameVesselAsync(string vesselCd)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .AnyAsync(msmPortSchedule =>
                    msmPortSchedule.VesselCd == vesselCd
                    && msmPortSchedule.DeleteFlg == 0);
        }

        public async ValueTask<List<MstPortschedule>> FetchImpAndExpVoyageNoAsync(string vesselCd)
        {
            return await _context.MstPortschedules
                .Where(mstPortschedule =>
                    mstPortschedule.DeleteFlg == 0
                    && !string.IsNullOrWhiteSpace(mstPortschedule.ImpVoyageNo)
                    && !string.IsNullOrWhiteSpace(mstPortschedule.ExpVoyageNo)
                    && mstPortschedule.VesselCd == vesselCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByExportVesselInfoAsync(string vesselCode, string voyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule => mstPortSchedule.VesselCd == vesselCode
                && mstPortSchedule.ExpVoyageNo == voyageNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByImportVesselInfoAsync(string vesselCode, string voyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule => mstPortSchedule.VesselCd == vesselCode
                && mstPortSchedule.ImpVoyageNo == voyageNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByVesselInfoAsync(string vesselCode, string? importVoyageNo, string? exportVoyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule => mstPortSchedule.VesselCd == vesselCode
                && ((mstPortSchedule.ImpVoyageNo == importVoyageNo) && (mstPortSchedule.ExpVoyageNo == exportVoyageNo)))
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FindByEtaDateBetweenAsync()
        {
            var tomorrowDate = DateTime.Now.AddDays(1);
            var days13 = tomorrowDate.AddDays(12);

            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule =>
                    mstPortSchedule.DeleteFlg == 0
                    && mstPortSchedule.Eta.Value.Date >= tomorrowDate.Date
                    && mstPortSchedule.Eta.Value.Date <= days13.Date)
                .OrderBy(mstPortSchedule => mstPortSchedule.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FindByEtaDateUsualRangeAsync()
        {
            //通常使用の場合、ドロップダウンリスト等には前後3か月分の本船VOYが表示されていれば十分
            var fmDate = DateTime.Now.AddMonths(-3);
            var toDate = DateTime.Now.AddMonths(3);

            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule =>
                    mstPortSchedule.DeleteFlg == 0
                    && mstPortSchedule.Eta.Value.Date >= fmDate.Date
                    && mstPortSchedule.Eta.Value.Date <= toDate.Date)
                .OrderBy(mstPortSchedule => mstPortSchedule.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByMasterCooperationPortScheduleIdAsync(int masterPortScheduleId)
        {
            //親子情報は親入港予定.PortScheduleId = 子入港予定.MasterCooperationPortScheduleIdで取得する
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(p =>
                    p.DeleteFlg == 0
                    && p.MasterCooperationPortScheduleId == masterPortScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchPortScheduleAsync()
        {
            var startDate = DateTime.Now.AddMonths(-3);
            var endDate = DateTime.Now.AddMonths(3);

            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.Eta.Value.Date >= startDate
                    && x.Eta.Value.Date <= endDate)
                .OrderBy(x => x.VesselCd)
                .ToListAsync();
        }
    }
}