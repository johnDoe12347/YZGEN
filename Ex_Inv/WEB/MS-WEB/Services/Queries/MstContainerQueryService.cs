using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Queries
{
    public class MstContainerQueryService : IMstContainerQueryService
    {
        private readonly MSWeb01Context _context;

        public MstContainerQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<MstContainer> FetchInManagementByContainerInfoIdAsync(int containerInfoId)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => codeList.Any(code => code == c.InventoryStatus))
                .Where(c => c.ContainerInfoId == containerInfoId)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchInManagementByContainerNoAsync(string containerNo)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => codeList.Any(code => code == c.InventoryStatus))
                .Where(c => c.ContainerNo == containerNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchInManagementByBookingIdAsync(int bookingId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(c => c.DeleteFlg == 0)
                .Where(c => c.BookingId == bookingId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchImportContainerAsync(int portScheduleId, string operatorCd)
        {
            var importNo = 1;

            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer => mstContainer.PortScheduleId == portScheduleId
                && mstContainer.OperatorCd == operatorCd
                && mstContainer.ImpOrExp == importNo
                && mstContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(int portScheduleId, string operatorCd, int blId = 0)
        {
            var importNo = 1;

            var containers = await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    (portScheduleId == 0
                        || mstContainer.PortScheduleId == portScheduleId)
                    && mstContainer.OperatorCd == operatorCd
                    && mstContainer.ImpOrExp == importNo
                    && mstContainer.DeleteFlg == 0)
                .ToListAsync();

            if (blId <= 0)
                return containers;

            return containers
                .Where(x => x.Bls.Any(x => x.BlId == blId))
                .ToList();
        }

        public async ValueTask<List<MstContainer>> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer
                => mstContainer.DeleteFlg == 0
                && mstContainer.BookingId == bookingId
                && mstContainer.ImpOrExp == 2 // 輸出
                && mstContainer.OperatorCd == operatorCd
                )
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(mstContainer => mstContainer.Bls)
                .Where(mstContainer =>
                    mstContainer.OperatorCd == operatorCd
                    && mstContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByPortscheduleIdAndOperatorCdAsync(int portscheduleId, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.PortScheduleId == portscheduleId
                    && mstContainer.OperatorCd == operatorCd
                    && mstContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.ContainerInfoId == containerInfoId)
                .SingleOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByBookingIdAsync(int bookingId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BookingId == bookingId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchExportVesselAsync(int portScheduleId, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.ImpOrExp == 2)
                .Where(x => x.PortScheduleId == portScheduleId)
                .Where(x => x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerNo)
                .Include(x => x.Bls)
                .FirstOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo
                    && mstContainer.OperatorCd == operatorCd);
        }

        public async ValueTask<bool> HasSameContainerAsync(int containerInfoId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .AnyAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId
                    && mstContainer.OperatorCd == operatorCd
                    && mstContainer.UpdateDt == updateDt);
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoAsync(MstContainer container)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x => x.DeleteFlg == 0
                    && x.ContainerInfoId == container.ContainerInfoId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndOperatorCdAsync(IEnumerable<string> containerInfoIdList, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && containerInfoIdList.Contains(x.ContainerInfoId.ToString())
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameContainerAsync(int containerInfoId, int portScheduleId, int bookingId, DateTime? updateDt, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.PortScheduleId == portScheduleId
                    && x.BookingId == bookingId
                    && x.UpdateDt == updateDt
                    && x.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstContainer>> FetchByContainerNoListAndOperatorCdAsync(List<string> containerNoList, string operatorCd)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && codeList.Any(code => code == x.InventoryStatus)
                    && !string.IsNullOrWhiteSpace(x.ContainerNo)
                    && x.ForwardingId.HasValue
                    && x.OperatorCd == operatorCd
                    && containerNoList.Contains(x.ContainerNo))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByForwardingIdListAndOperatorCdAsync(List<string> forwardingIdList, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && forwardingIdList.Contains(x.ForwardingId.ToString())
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByOperatorCdAndDeleteFlgAsync(string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchAllAsync()
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer => mstContainer.DeleteFlg == 0)
                .OrderBy(mstContainer => mstContainer.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByForwardingIdAsync(int forwardingId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingId == forwardingId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchEmptyContainersAsync(string operatorCd, string shippingCd, List<string> sizes, List<string> types)
        {
            var codeList = InventoryStatus.EmptyInYardCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.FreightformCd == "E"
                    && codeList.Any(code => code == mstContainer.InventoryStatus)
                    && mstContainer.OperatorCd == operatorCd
                    && (string.IsNullOrEmpty(shippingCd)
                        || (!string.IsNullOrEmpty(shippingCd)
                            && mstContainer.ShippingCd == shippingCd))
                    && (sizes.Count == 0
                        || (sizes.Count > 0
                            && sizes.Contains(mstContainer.ContainerSize)))
                    && (types.Count == 0
                        || (types.Count > 0
                            && types.Contains(!string.IsNullOrEmpty(mstContainer.ContainerType) ? mstContainer.ContainerType.Substring(0, 1) : "")))
                )
                .OrderBy(mstContainer => mstContainer.ShippingCd)
                .ThenBy(mstContainer => mstContainer.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByInventoryStatusAndOperatorCdAsync(string operatorCd)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && codeList.Any(code => code == mstContainer.InventoryStatus)
                    && mstContainer.OperatorCd == operatorCd)
                .OrderBy(mstContainer => mstContainer.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerInfoIdAndOperatorCdAsync(int containerInfoId, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .SingleOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId
                    && mstContainer.OperatorCd == operatorCd);
        }

        public async ValueTask<bool> IsUsingSameVesselAsync(string vesselCd)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .AnyAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.VesselCd == vesselCd
                    && codeList.Any(code => code == mstContainer.InventoryStatus));
        }

        public async ValueTask<List<MstContainer>> FetchByForwardingIdAndContainerNoAsync(string _inputContainerNo, int forwardingId)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && (string.IsNullOrEmpty(_inputContainerNo)
                        || mstContainer.ContainerNo == _inputContainerNo)
                    && (forwardingId == 0
                        || mstContainer.ForwardingId == forwardingId)
                    && codeList.Any(code => code == mstContainer.InventoryStatus))
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByInventoryStatusAndForwardingIdAsync(int forwardingId)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && codeList.Any(code => code == mstContainer.InventoryStatus)
                    && mstContainer.ForwardingId == forwardingId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchContainerListByContainerNoAsync(string containerNo)
        {
            var codeList = InventoryStatus.ImportInYardCodeList();
            codeList.AddRange(InventoryStatus.ExportInYardCodeList());
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && codeList.Any(code => code == x.InventoryStatus))
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetchContainerInfoByIdAsync(int containerInfoId)
        {
            var codeList = InventoryStatus.ImportInYardCodeList();
            codeList.AddRange(InventoryStatus.ExportInYardCodeList());
            return await _context.MstContainers
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && codeList.Any(code => code == x.InventoryStatus));
        }

        public async ValueTask<List<MstContainer>> FetchByForwardingIdAndInventoryStatusAndVanFlgAsync(int forwardingId)
        {
            var codeList = InventoryStatus.EmptyInYardCodeList();
            codeList.Add(InventoryStatus.VanSchedule.Code);
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ForwardingId == forwardingId
                    && codeList.Any(code => code == mstContainer.InventoryStatus)
                    && mstContainer.VanFlg == 1)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchAllContainerListByContainerNoAsync(string containerNo)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo)
                .OrderByDescending(x => x.ContainerInfoId)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerListSizeAndTypeAndInventoryStatusAsync(string containerSize, string containerType)
        {
            var codeList = InventoryStatus.EmptyInYardCodeList();
            return await _context.MstContainers
                 .AsNoTracking()
                 .Where(x =>
                     x.DeleteFlg == 0
                     && x.ContainerSize == containerSize
                     && x.ContainerType == containerType
                     && codeList.Any(code => code == x.InventoryStatus))
                  .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndIsSocAndOperatorCdAsync(IEnumerable<string> containerInfoIdList, string shippingCd, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && containerInfoIdList.Contains(x.ContainerInfoId.ToString())
                    && (string.IsNullOrWhiteSpace(shippingCd)
                        || x.ShippingCd == shippingCd)
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<MstContainer?> FetchManageContainerByContainerNoAsync(string containerNo)
        {
            var manageCodeList = InventoryStatus.ManageCodeList();

            return await _context.MstContainers
                 .AsNoTracking()
                 .Include(x => x.Bls)
                 .Where(mstContainer =>
                     mstContainer.DeleteFlg == 0
                     && mstContainer.ContainerNo == containerNo
                     && manageCodeList.Any(code => code == mstContainer.InventoryStatus))
                 .OrderByDescending(mstContainer => mstContainer.CreateDt)
                 .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByBookingIdAndShippingCdAndOperatorCdAsync(int bookingId, string shippingCd, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.BookingId == bookingId
                    && mstContainer.ShippingCd == shippingCd
                    && mstContainer.ImpOrExp == 2
                    && mstContainer.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByShippingCdAndContainerInfoIdAndPodAsync(string shippingCd, List<int> containerInfoIds, string pod)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && (string.IsNullOrWhiteSpace(shippingCd)
                        || mstContainer.ShippingCd == shippingCd)
                    && containerInfoIds.Contains(mstContainer.ContainerInfoId)
                    && (string.IsNullOrWhiteSpace(pod)
                        || mstContainer.Pod == pod))
                .OrderBy(mstContainer => mstContainer.ContainerNo)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByTerminalCdShippingCdRankCdAndInventoryStatusAsync(string terminalCd, string shippingCd, string damageRankMajorItem, string damageRankSmallItem, string statusCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && !string.IsNullOrWhiteSpace(mstContainer.ContainerNo)
                    && (string.IsNullOrWhiteSpace(terminalCd)
                        || mstContainer.ReturnPlaceCd == terminalCd)
                    && (string.IsNullOrWhiteSpace(shippingCd)
                        || mstContainer.ShippingCd == shippingCd)
                    && (string.IsNullOrWhiteSpace(damageRankMajorItem)
                        || mstContainer.RankCd == damageRankMajorItem)
                    && (string.IsNullOrWhiteSpace(damageRankSmallItem)
                        || mstContainer.RankCd == damageRankSmallItem)
                    && (string.IsNullOrWhiteSpace(statusCd)
                        || mstContainer.InventoryStatus == statusCd))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerNumbersAsync(IEnumerable<string> containerNumbers)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(container => container.DeleteFlg == 0
                    && !string.IsNullOrWhiteSpace(container.ContainerNo)
                    && containerNumbers.Contains(container.ContainerNo))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByShippingCdAsync(string shippingCdForReportOutput)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ShippingCd == shippingCdForReportOutput)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoIdAsync(List<int> containerInfoIds)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && containerInfoIds.Contains(mstContainer.ContainerInfoId))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchAllByShippingCdAsync()
        {
            var shippingCd = "YML";

            return await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ShippingCd == shippingCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchExportSpecialContainerAsync(int portScheduleId, string operatorCd)
        {
            var exportNo = 2;

            var mstContainers = await _context.MstContainers
                .AsNoTracking()
                .Where(c =>
                c.PortScheduleId == portScheduleId
                && c.OperatorCd == operatorCd
                && c.ImpOrExp == exportNo
                && c.DeleteFlg == 0)
                .ToListAsync();

            return mstContainers.SpecialContainer().ToList();
        }

        public async ValueTask<List<MstContainer>> FetchExportAndTranshipVesselAsync(int portScheduleId, string operatorCd, int bookingId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg.HasValue
                    && x.DeleteFlg.Value == 0
                    && x.OperatorCd == operatorCd
                    && x.PortScheduleId == portScheduleId
                    && x.ImpOrExp == 2
                    && (bookingId == 0 || x.BookingId == bookingId))
                .ToListAsync();
        }

        public async ValueTask<MstContainer?> FetchByVanpoolContainerNoAsync(string containerNo)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && x.InventoryStatus == InventoryStatus.VanpoolStockContainer.Code || x.InventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange.Code)
                .OrderByDescending(x => x.CreateDt)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer?> FetchByDeletedVanpoolContainerNoAsync(string containerNo)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 1
                    && x.ContainerNo == containerNo
                    && x.InventoryStatus == InventoryStatus.VanpoolStockContainer.Code || x.InventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange.Code)
                .OrderByDescending(x => x.CreateDt)
                .FirstOrDefaultAsync();

        }

        public async ValueTask<MstContainer> FetchContainerByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.CreateDt)
                .Include(x => x.Bls)
                .FirstOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo
                    && mstContainer.OperatorCd == operatorCd);
        }

        public async ValueTask<MstContainer> FetchByContainerNoAsync(string? containerNo)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .OrderBy(x => x.ContainerInfoId)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo)
                .FirstOrDefaultAsync();
        }
    }
}
