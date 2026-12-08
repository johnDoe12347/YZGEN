using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstPortscheduleQueryService : IMstPortscheduleQueryService
    {
        private readonly AomiMsContext _context;

        public MstPortscheduleQueryService(AomiMsContext context)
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

        public async ValueTask<MstPortschedule> FetchByPortScheduleIdAndOperatorCdAsync(int? portScheduleId, string operatorCd)
        {
            var portSchedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    mstPortschedule.PortScheduleId == portScheduleId
                    && mstPortschedule.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                portSchedules = portSchedules.Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);

            return await portSchedules.SingleOrDefaultAsync();
        }

        public async ValueTask<MstPortschedule> FetchByShippingCdAsync(string shippingCd, int portScheduleId)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule => mstPortschedule.ShippingCd == shippingCd
                && mstPortschedule.DeleteFlg == 0
                && mstPortschedule.PortScheduleId == portScheduleId)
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
            var mstPortschedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    mstPortschedule.DeleteFlg == 0
                    && !string.IsNullOrEmpty(mstPortschedule.ImpVoyageNo));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstPortschedules = mstPortschedules.Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);

            return await mstPortschedules
                .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                .ThenBy(mstPortschedule => mstPortschedule.ImpVoyageNo)
                .ToListAsync();

        }

        public async ValueTask<List<MstPortschedule>> FetchExportPortscheduleAsync(string operatorCd)
        {
            var mstPortschedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    mstPortschedule.DeleteFlg == 0
                    && !string.IsNullOrEmpty(mstPortschedule.ExpVoyageNo));

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                mstPortschedules = mstPortschedules
                    .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);
            }

            return await mstPortschedules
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
            DateTime startDate = date.Date.AddDays(-14);
            DateTime endDate = date.Date.AddDays(15);

            var mstPortschedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    (startDate <= mstPortschedule.Eta && mstPortschedule.Eta < endDate)
                    && mstPortschedule.DeleteFlg == 0);

            if (!string.IsNullOrWhiteSpace(vesselCd))
            {
                mstPortschedules = mstPortschedules
                    .Where(mstPortschedule => mstPortschedule.VesselCd == vesselCd);
            }

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                mstPortschedules = mstPortschedules
                    .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);
            }

            return await mstPortschedules.ToListAsync();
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

        public async ValueTask<List<MstPortschedule>> FetchBilledContainersSchedulesAsync(IEnumerable<MstContainer> containers, string operatorCode)
        {
            var portschedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(p =>
                    p.DeleteFlg == 0
                    && p.OperatorCd == operatorCode);

            var pids = containers
               .Select(c => c.PortScheduleId)
               .Distinct();

            return await portschedules
                .Where(p => pids.Contains(p.PortScheduleId))
                .ToListAsync();
        }

        public async ValueTask<List<int>> FetchImportContainersAsync()
        {
            DateTime now = DateTime.Now;

            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(portshedule =>
                    portshedule.DeleteFlg == 0
                    && portshedule.FinishedFlg != 1
                    && portshedule.Etd < now)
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
                    && !string.IsNullOrWhiteSpace(x.ExpVoyageNo)
                    && x.OperatorCd == operatorCd
                    && vesselCdList.Contains(x.VesselCd))
                .OrderByDescending(x => x.Eta)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByVesselCdAndOperatorCdAsync(string vesselCd, string operatorCd)
        {
            var portSchedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(portschedule =>
                    portschedule.DeleteFlg == 0
                    && portschedule.VesselCd == vesselCd);

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                portSchedules = portSchedules
                    .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);
            }

            return await portSchedules.ToListAsync();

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

        public async ValueTask<List<MstPortschedule>> FetchByPortScheduleIdListAndOperatorCdAsync(List<int> portscheduleIdList, string operatorCd)
        {
            var portSchedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(portschedule =>
                    portschedule.DeleteFlg == 0
                    && portscheduleIdList.Contains(portschedule.PortScheduleId));

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                portSchedules = portSchedules
                    .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);
            }

            return await portSchedules.ToListAsync(); ;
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
                .Where(mstPortSchedule
                    => mstPortSchedule.VesselCd == vesselCode
                    && mstPortSchedule.ImpVoyageNo == voyageNo
                    && mstPortSchedule.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MstPortschedule>> FetchByVesselInfoAsync(string vesselCode, string? importVoyageNo, string? exportVoyageNo)
        {
            return await _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortSchedule => mstPortSchedule.VesselCd == vesselCode
                && ((mstPortSchedule.ImpVoyageNo == importVoyageNo) || (mstPortSchedule.ExpVoyageNo == exportVoyageNo)))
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

        public async ValueTask<MstPortschedule?> FindByBlNumberBetweenUsualEtaRangeAsync(string blNumber)
        {
            IEnumerable<MstPortschedule> portschedules = await FindByEtaDateUsualRangeAsync();
            if (!portschedules.Any())
                return null;

            var bls = _context.MstBls
                .AsNoTracking()
                .Where(bl =>
                    bl.DeleteFlg == 0
                    && bl.BlNo != null
                    && bl.BlNo.StartsWith(blNumber));
            return portschedules
                .OrderByDescending(p => p.Eta)
                .FirstOrDefault(p => bls.Any(bl => p.PortScheduleId == bl.PortScheduleId));
        }

        public async ValueTask<MstPortschedule?> FindByContainerNumberBetweenUsualEtaRangeAsync(string containerNumber)
        {
            IEnumerable<MstPortschedule> portschedules = await FindByEtaDateUsualRangeAsync();
            if (!portschedules.Any())
                return null;

            var containers = _context.MstContainers
                .AsNoTracking()
                .Where(container =>
                    container.DeleteFlg == 0
                    &&
                    container.ContainerNo == containerNumber);
            return portschedules
                .OrderByDescending(p => p.Eta)
                .FirstOrDefault(p => containers.Any(container => p.PortScheduleId == container.PortScheduleId));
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

        public async ValueTask<MstPortschedule?> FetchByVesselCdAndVoyageNoAsync(string vesselCode, string? importVoyageNo, string? exportVoyageNo, string operatorCd)
        {
            var mstPortSchedule = _context.MstPortschedules
                 .AsNoTracking()
                 .Where(mstPortSchedule => mstPortSchedule.VesselCd == vesselCode
                     && mstPortSchedule.ImpVoyageNo == importVoyageNo
                     && mstPortSchedule.ExpVoyageNo == exportVoyageNo);

            if (User.CanQueryAcrossOperators(operatorCd))
                return await mstPortSchedule.SingleOrDefaultAsync();
            else
                return await mstPortSchedule.SingleOrDefaultAsync(x => x.OperatorCd == operatorCd);

        }

        public async ValueTask<List<MstPortschedule>> FetchExportIncompletePortscheduleAsync(string operatorCd)
        {
            var mstPortschedules = _context.MstPortschedules
                .AsNoTracking()
                .Where(mstPortschedule =>
                    mstPortschedule.FinishedFlg.GetValueOrDefault() != 1
                    && mstPortschedule.DeleteFlg == 0
                    && !string.IsNullOrEmpty(mstPortschedule.ExpVoyageNo)
                    && mstPortschedule.WorkFinishDate == null);

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                mstPortschedules = mstPortschedules
                    .Where(mstPortschedule => mstPortschedule.OperatorCd == operatorCd);
            }

            return await mstPortschedules
                    .OrderBy(mstPortschedule => mstPortschedule.VesselCd)
                    .ThenBy(mstPortschedule => mstPortschedule.ExpVoyageNo)
                    .ToListAsync();
        }
    }
}