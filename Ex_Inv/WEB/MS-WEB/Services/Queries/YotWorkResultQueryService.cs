using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Queries
{
    public class YotWorkResultQueryService : IYotWorkResultQueryService
    {
        private readonly MSWeb01Context _context;

        public YotWorkResultQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<YotWorkResult>> FetchByWorkEndDtPeriodAsync(DateTime beginDate, DateTime endDate)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.WorkEndDt.HasValue && x.WorkEndDt.Value >= beginDate.Date && x.WorkEndDt.Value < endDate.Date.AddDays(1))
                .ToListAsync();
        }

        public async ValueTask<YotWorkResult> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .OrderByDescending(x => x.WorkEndDt)
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<YotWorkResult>> FetchYotWorkResultsByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .OrderByDescending(x => x.WorkEndDt)
                .Where(x => x.DeleteFlg == 0
                && x.ContainerInfoId == containerInfoId)
                .ToListAsync();
        }

        public async ValueTask<YotWorkResult> FetchByContainerInfoIdOrderByOrderIdAsync(int containerInfoId)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .OrderByDescending(yotWorkResult => yotWorkResult.OrderId)
                .FirstOrDefaultAsync(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<YotWorkResult> FetchByContainerInfoIdOrderByWorkEndDateAsync(string containerNo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .OrderByDescending(yotWorkResult => yotWorkResult.WorkEndDt)
                .FirstOrDefaultAsync(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.ContainerNo == containerNo);
        }

        public async ValueTask<YotWorkResult> FetchByPlacardNoAsync(int placardNo)
        {
            DateTime beginDate = DateTime.Now.Date;
            DateTime endDate = beginDate.AddDays(1);

            return await _context.YotWorkResults
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.PlacardNo == placardNo
                    && x.WorkEndDt >= beginDate
                    && x.WorkEndDt < endDate);
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerInfoIdsAsync(List<int> containerInfoIds)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.WorkEndDt.HasValue)
                .Where(x => containerInfoIds.Contains(x.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerInfoIdsAsync(List<int> containerInfoIds, string operationCd, string workStateCd)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.WorkEndDt.HasValue)
                .Where(x => x.OperationCd == operationCd)
                .Where(x => x.WorkStateCd == workStateCd)
                .Where(x => containerInfoIds.Contains(x.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<bool> ContainsBookingContainerWorkResults(IEnumerable<MstContainer> bookingContainers, string operatorCd)
        {
            List<string> containerIdList = bookingContainers
                .Select(bookingcontainer => bookingcontainer.ContainerInfoId.ToString())
                .ToList();

            return await _context.YotWorkResults
                .AsNoTracking()
                .AnyAsync(r =>
                    r.DeleteFlg == 0
                    && r.OperationCd == operatorCd
                    //&& containerIdList.Any(c => r.ContainerInfoId == c));
                    && containerIdList.Contains(r.ContainerInfoId.ToString()));
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerNoOrderByWorkEndDtAsync(string containerNo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.ContainerNo == containerNo)
                .OrderByDescending(yotWorkResult => yotWorkResult.WorkEndDt)
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchByOperationCdAsync(string operatorCd)
        {
            string operationCd = "DS";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.OperationCd == operationCd
                    && yotWorkResult.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchByOperationEqualCdAsync()
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.OperationCd == "IO"
                    || yotWorkResult.OperationCd == "VI")
                .ToListAsync();

        }

        public async ValueTask<bool> IsUsingSameForwardingContainerAsync(int containerInfoId)
        {
            string operationCd = "PI";
            return await _context.YotWorkResults
                .AsNoTracking()
                .AnyAsync(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.OperationCd == operationCd
                    && yotWorkResult.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<YotWorkResult?> FetchDischargeContainerAsync(MstContainer container)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && OperationCode.VesselInCodes.Contains(yotWorkResult.OperationCd)
                && yotWorkResult.ContainerInfoId == container.ContainerInfoId);
        }

        public async ValueTask<YotWorkResult?> FetchLoadingContainerAsync(MstContainer container)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && OperationCode.VesselOutCodes.Contains(yotWorkResult.OperationCd)
                && yotWorkResult.ContainerInfoId == container.ContainerInfoId);
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList)
        {
            var operationCd = "EI";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.OperationCd == operationCd
                    && yotWorkResult.ContainerInfoId != null
                    && containerInfoIdList.Contains(yotWorkResult.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerInfoIdListAndOperationCdAsync(List<int> containerInfoIdList)
        {
            var operationCd = "IO";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.OperationCd == operationCd
                    && yotWorkResult.ContainerInfoId != null
                    && containerInfoIdList.Contains(yotWorkResult.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchBetweenByWorkEndDt(DateTime? carryOutFromDate, DateTime? carryOutToDate)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.WorkEndDt >= carryOutFromDate
                    && x.WorkEndDt <= carryOutToDate)
                .ToListAsync();
        }

        public async ValueTask<List<int?>> FetchByDailyEmptyRelease(DateTime workEndDate)
        {
            var freightFormCd = "E";
            var operationCd = "VO";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.WorkEndDt.Value.Date == workEndDate.Date
                    && x.WorkEndDt <= workEndDate
                    && x.FreightformCd == freightFormCd
                    && x.OperationCd == operationCd)
                .Select(x => x.ContainerInfoId)
                .ToListAsync();
        }

        public async ValueTask<List<int?>> FetchByDailyEmptyReturn(DateTime workEndDate)
        {
            var freightFormCd = "E";
            var operationCd = "VI";
            var damageSoundDiv = "D";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.WorkEndDt.Value.Date == workEndDate.Date
                    && x.WorkEndDt <= workEndDate
                    && x.FreightformCd == freightFormCd
                    && x.OperationCd == operationCd
                    && x.DamageSoundDiv != damageSoundDiv)
                .Select(x => x.ContainerInfoId)
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchListByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.ContainerInfoId == containerInfoId)
                .OrderBy(yotWorkResult => yotWorkResult.WorkEndDt)
                .ToListAsync();
        }

        public async ValueTask<YotWorkResult?> FetchTerminalChargeModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._discharge
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchTerminalChargeModeExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._loading
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<List<YotWorkResult>> FetchPtiPcModeContainerAsync(DateTime periodFrom, DateTime periodTo, string? vesselCode, string? importVoy, string? exportVoy)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && OperationCode.VanCodes.Contains(yotWorkResult.OperationCd)
                && yotWorkResult.WorkEndDt >= periodFrom
                && yotWorkResult.WorkEndDt <= periodTo
                && (string.IsNullOrWhiteSpace(vesselCode) || yotWorkResult.VesselCd == vesselCode)
                && (string.IsNullOrWhiteSpace(importVoy) || yotWorkResult.DsVoyageNo == importVoy)
                && (string.IsNullOrWhiteSpace(exportVoy) || yotWorkResult.LdVoyageNo == exportVoy))
               .ToListAsync();
        }

        public async ValueTask<YotWorkResult?> FetchStowageModeDischargeContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._discharge
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchStowageModeImportOutContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._importOut
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchRefMonitoringModeImportOrExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo, string operationCode)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == operationCode
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchTruckFullModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._importOut
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchTruckEmptyModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.FreightformCd == "E"
                && (yotWorkResult.OperationCd == OperationCode._vanIn || yotWorkResult.OperationCd == OperationCode._importIn)
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo))
                .OrderByDescending(yotWorkResult => yotWorkResult.WorkEndDt)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<YotWorkResult?> FetchTruckEmptyModeExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.FreightformCd == "E"
                && (yotWorkResult.OperationCd == OperationCode._vanOut || yotWorkResult.OperationCd == OperationCode._exportOut)
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo))
                .OrderByDescending(yotWorkResult => yotWorkResult.WorkEndDt)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<int?>> FetchByDailyEmptyReturn(string damageSoundDiv, DateTime workEndDate)
        {
            var freightFormCd = "E";
            var operationCd = "VI";
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.WorkEndDt.Value.Date == workEndDate.Date
                    && x.WorkEndDt <= workEndDate
                    && x.FreightformCd == freightFormCd
                    && x.OperationCd == operationCd
                    && x.DamageSoundDiv == damageSoundDiv)
                .Select(x => x.ContainerInfoId)
                .ToListAsync();
        }

        public async ValueTask<List<YotWorkResult>> FetchByContainerInfoListAsync(List<MstContainer> containerInfoList)
        {
            var containerInfoIdList = containerInfoList.Select(x => x.ContainerInfoId).ToList();

            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(yotWorkResult =>
                    yotWorkResult.DeleteFlg == 0
                    && yotWorkResult.ContainerInfoId != null
                    && containerInfoIdList.Contains(yotWorkResult.ContainerInfoId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<YotWorkResult?> FetchTruckFullModeDischargeContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.OperationCd == OperationCode._discharge
                && (periodFrom == null || yotWorkResult.WorkEndDt >= periodFrom)
                && (periodTo == null || yotWorkResult.WorkEndDt <= periodTo));
        }

        public async ValueTask<YotWorkResult?> FetchByContainerInfoIdAndInventoryStatusAsync(int containerInfoId, string inventoryStatus)
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .SingleOrDefaultAsync(yotWorkResult => yotWorkResult.DeleteFlg == 0
                && yotWorkResult.ContainerInfoId == containerInfoId
                && yotWorkResult.InventoryStatusTo == inventoryStatus);
        }

        public async ValueTask<List<YotWorkResult>> FetchAllAsync()
        {
            return await _context.YotWorkResults
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }
    }
}
