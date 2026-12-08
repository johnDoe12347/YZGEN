using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Queries
{
    public class MstContainerQueryService : IMstContainerQueryService
    {
        private IDbContextFactory<AomiMsContext> _factory;
        private readonly AomiMsContext _context;

        public MstContainerQueryService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
            _context = factory.CreateDbContext();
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

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.PortScheduleId == portScheduleId
                    && mstContainer.ImpOrExp == importNo
                    && mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchBlContainersAsync(User user, MstPortschedule portschedule, string blNumber)
        {
            var bls = _context.MstBls
                .AsNoTracking()
                .Include(b => b.Containers)
                .Where(b => b.BlNo != null && b.BlNo.StartsWith(blNumber))
                .Where(b => b.PortScheduleId == portschedule.PortScheduleId)
                .Where(b => b.DeleteFlg == 0);

            if (user.CannotQueryAcrossOperators())
                bls = bls.Where(b => b.OperatorCd == user.OperatorCode.Value);

            return await bls
                .SelectMany(b => b.Containers)
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchBilledContainersAsync(string shippingCode, string operatorCd)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Where(c
                    => c.OperatorCd == operatorCd
                    && c.TerminalEntryDate.HasValue
                    && c.ShippingCd == shippingCode
                    && c.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MstContainer?> IncludeRelatedContainersAsync(User user, MstContainer container)
        {
            var context = await _factory.CreateDbContextAsync();

            var containers = context.MstContainers
                .Include(c => c.Bls.Where(b => b.DeleteFlg == 0))
                .ThenInclude(b => b.Containers.Where(b => b.DeleteFlg == 0))
                .Where(c => c.ContainerInfoId == container.ContainerInfoId)
                .Where(c => c.DeleteFlg == 0);

            if (user.CannotQueryAcrossOperators())
                containers = containers.Where(c => c.OperatorCd == user.OperatorCode.Value);

            return await containers.FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(int portScheduleId, string operatorCd, int blId = 0)
        {
            var importNo = 1;

            var containers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    (portScheduleId == 0
                        || mstContainer.PortScheduleId == portScheduleId)
                    && mstContainer.ImpOrExp == importNo
                    && mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                containers = containers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            if (blId <= 0)
                return await containers.ToListAsync();

            return await containers
                .Where(x => x.Bls.Any(x => x.BlId == blId))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer
                => mstContainer.DeleteFlg == 0
                && mstContainer.BookingId == bookingId
                && mstContainer.ImpOrExp == 2 // 輸出
                );

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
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
            var portSchedules = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.PortScheduleId == portscheduleId
                    && mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                portSchedules = portSchedules.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await portSchedules.ToListAsync();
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
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(x => x.DeleteFlg.HasValue && x.DeleteFlg.Value == 0)
                .Where(x => x.ImpOrExp == 2)
                .Where(x => x.PortScheduleId == portScheduleId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchImportContainerByContainerNoAndOperatorCdAsync(List<MstPortschedule> portschedules, string containerNo, string operatorCd)
        {
            var portScheduleIds = portschedules.Select(ps => ps.PortScheduleId).ToList();

            var impOrExp = 1;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == impOrExp
                    && portScheduleIds.Contains(mstContainer.PortScheduleId ?? 0)
                    && mstContainer.ContainerNo.EndsWith(containerNo));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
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

        public async ValueTask<MstContainer> FetchByContainerInfoIdAndOperatorCdAsync(int containerInfoId, string operatorCd)
        {
            var mstContainer = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainer = mstContainer.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainer.SingleOrDefaultAsync();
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

        public async ValueTask<MstContainer> FetchByContainerNoAsync(string containerNo)
        {
            return await _context.MstContainers
                 .AsNoTracking()
                 .Include(x => x.Bls)
                 .Where(mstContainer =>
                     mstContainer.DeleteFlg == 0
                     && mstContainer.ContainerNo == containerNo)
                 .OrderByDescending(mstContainer => mstContainer.CreateDt)
                 .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchExportContainerByContainerNoAsync(string containerNo)
        {
            return await _context.MstContainers
                 .AsNoTracking()
                 .Include(x => x.Bls)
                 .Where(mstContainer =>
                     mstContainer.DeleteFlg == 0
                     && mstContainer.ContainerNo == containerNo
                     && mstContainer.BookingId.HasValue)
                 .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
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
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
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
                .Include(x => x.Bls)
                .Where(x => x.ShippingCd == shippingCdForReportOutput)
                .Where(x => x.DeleteFlg == 0)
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
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg.HasValue
                    && x.DeleteFlg.Value == 0
                    && x.PortScheduleId == portScheduleId
                    && x.ImpOrExp == 2
                    && (bookingId == 0 || x.BookingId == bookingId));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0
                    && containerInfoIdList.Contains(x.ContainerInfoId))
                .ToListAsync();
        }

        public async ValueTask<List<MstContainer>> FetchByContainerSerchListsAsync(List<string> containerNoList, List<string> VesselIdList, List<string> VoyageIdList)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(x =>
                    x.DeleteFlg == 0 &&
                    x.ContainerNo != null &&
                    x.VesselCd != null &&
                    x.VoyageNo != null &&
                    containerNoList.Contains(x.ContainerNo) &&
                    VesselIdList.Contains(x.VesselCd) &&
                    VoyageIdList.Contains(x.VoyageNo))
                .ToListAsync();
        }

        public async ValueTask<bool> FetchByPortscheduleIdAndContainerInfoIdsAndOperatorCdAsync(MstPortschedule portSchedule, List<int> containerInfoIdList)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portSchedule.PortScheduleId
                    && containerInfoIdList.Contains(x.ContainerInfoId));
        }

        public async ValueTask<List<MstContainer>> FetchByOperatorCdAndPortScheduleIdAsync(string operatorCd, int portScheduleId)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls.Where(b => b.DeleteFlg == 0))
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && x.ImpOrExp == 1);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd)
        {
            var ImpOrExp = 2;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerNo)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == ImpOrExp
                    && mstContainer.ContainerNo == containerNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetctBookingContainerByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd)
        {
            var ImpOrExp = 2;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == ImpOrExp
                    && mstContainer.ContainerNo == containerNo
                    && mstContainer.BookingId != null);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetctBlContainerByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd)
        {
            var ImpOrExp = 1;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == ImpOrExp
                    && mstContainer.ContainerNo == containerNo
                    && mstContainer.Bls != null);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetctContainerByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(x => x.OperatorCd == operatorCd);

            return await mstContainers
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchContainerByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.BookingId == bookingId
                    && mstContainer.ImpOrExp == 2);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerInfoIdOperatorCdAsync(int containerInfoId, string operatorCd)
        {
            var container = new MstContainer();
            var mstContainer = await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);

            if (User.CannotQueryAcrossOperators(operatorCd))
            {
                if (mstContainer.OperatorCd == operatorCd)
                    container = mstContainer;
                else
                    container = null;
            }
            else
            {
                container = mstContainer;
            }

            return container;
        }

        public async ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndOperatorCdAsync(List<int> containerInfoIdList, string operatorCd)
        {
            var mstContaienrList = await _context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && containerInfoIdList.Contains(x.ContainerInfoId))
                .ToListAsync();

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContaienrList = mstContaienrList.Where(mstContainer => mstContainer.OperatorCd == operatorCd).ToList();

            return mstContaienrList
                .OrderBy(mstContainer => mstContainer.ContainerNo)
                .ToList();
        }

        public async ValueTask<MstContainer?> FetchReeferContainerAsync(string containerNo, string operatorCd)
        {
            var mstContainer = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo
                    && (mstContainer.ContainerType == "RF" || mstContainer.ContainerType == "RQ")
                    && mstContainer.AsDryFlg != 1)
                .OrderByDescending(mstContainer => mstContainer.CreateDt);

            if (User.CanQueryAcrossOperators(operatorCd))
                return await mstContainer.FirstOrDefaultAsync();
            else
                return await mstContainer.FirstOrDefaultAsync(x => x.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstContainer>> FetchReeferContainersByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.PortScheduleId == portScheduleId
                    && (mstContainer.ContainerType == "RF" || mstContainer.ContainerType == "RQ")
                    && mstContainer.AsDryFlg != 1
                    && mstContainer.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MstContainer> FetctBlContainerByContainerNoAndVesselCdAndVoyageAsync(string containerNo, string vesselCd, string voyageNo)
        {
            var ImpOrExp = 1;

            return await _context.MstContainers
                .AsNoTracking()
                .Include(x => x.Bls)
                .FirstOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerNo == containerNo
                    && mstContainer.VesselCd == vesselCd
                    && mstContainer.VoyageNo == voyageNo);
        }

        public async ValueTask<MstContainer> FetchMstContainerByPortscheduleIdAndOperatorCdAsync(int portscheduleId, string containerNo, string operatorCd)
        {
            var portSchedules = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(x => x.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.PortScheduleId == portscheduleId
                    && !mstContainer.BookingId.HasValue
                    && mstContainer.ContainerNo.EndsWith(containerNo)
                    && mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                portSchedules = portSchedules.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await portSchedules.FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstContainer>> FetchExportContainerByContainerNoAndOperatorCdAsync(List<MstPortschedule> portSchedules, string containerNo, string operatorCd)
        {
            var portScheduleIds = portSchedules.Select(ps => ps.PortScheduleId).ToList();

            var impOrExp = 2;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == impOrExp
                    && portScheduleIds.Contains(mstContainer.PortScheduleId ?? 0)
                    && mstContainer.ContainerNo.EndsWith(containerNo));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.ToListAsync();
        }

        public async ValueTask<MstContainer> FetchExportContainerByPortscheduleIdAndOperatorCdAsync(int portScheduleId, string containerNo, string operatorCd)
        {
            var portSchedules = _context.MstContainers
                 .AsNoTracking()
                 .OrderByDescending(x => x.ContainerInfoId)
                 .Include(x => x.Bls)
                 .Where(mstContainer =>
                     mstContainer.PortScheduleId == portScheduleId
                     && mstContainer.BookingId.HasValue
                     && mstContainer.ContainerNo.EndsWith(containerNo)
                     && mstContainer.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                portSchedules = portSchedules.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await portSchedules.FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchImportContainerByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            var importNo = 1;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == importNo
                    && mstContainer.ContainerNo == containerNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchByContainerInfoIdAndDeliveryNoAndOperatorCdAsync(int containerInfoId, string deliveryNo, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Include(x => x.Bls)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId
                    && (mstContainer.DeliveryNo == deliveryNo
                        || string.IsNullOrWhiteSpace(deliveryNo)));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchExportContainerByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd)
        {
            var expNo = 2;

            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ImpOrExp == expNo
                    && mstContainer.ContainerNo == containerNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.FirstOrDefaultAsync();
        }

        public async ValueTask<MstContainer> FetchByPortscheduleIdAndBookingIdAndConatinerSizeAndContainerTypeAndOperatorCdAsync(MstBooking booking, string containerSize, string containerType, string shippingCd, string operatorCd)
        {
            var mstContainers = _context.MstContainers
                .AsNoTracking()
                .Where(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.PortScheduleId == booking.PortScheduleId
                    && mstContainer.BookingId == booking.BookingId
                    && mstContainer.ContainerSize == containerSize
                    && mstContainer.ContainerType == containerType
                    && mstContainer.ShippingCd == shippingCd
                    && mstContainer.FreightformCd == booking.FreightformCd
                    && string.IsNullOrWhiteSpace(mstContainer.ContainerNo));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainers = mstContainers.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainers.FirstOrDefaultAsync();
        }

        public async ValueTask<string?> FetchLastestDumyContainerNoAsyn()
        {
            string prefix = "DUMY";
            var mstContainer = _context.MstContainers
                .AsNoTracking()
                .OrderByDescending(container => container.ContainerNo)
                .FirstOrDefault(container => container.ContainerNo.StartsWith(prefix));

            return mstContainer?.ContainerNo;
        }

        public async ValueTask<List<MstContainer>> FetchScheduleSummary(int portScheduleId)
        {
            var context = await _factory.CreateDbContextAsync();
            return await context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.PortScheduleId == portScheduleId
                    && x.DeleteFlg == 0)
                .Select(x => new MstContainer
                {
                    PortScheduleId = x.PortScheduleId,
                    ContainerInfoId = x.ContainerInfoId,
                    ImpOrExp = x.ImpOrExp,
                    ContainerSize = x.ContainerSize,
                    FreightformCd = x.FreightformCd,
                })
                .ToListAsync();

        }

        public async ValueTask<MstContainer> FetchEmptyContainerInfoAsync(string? inputContainerNo, string operatorCd)
        {
            var context = await _factory.CreateDbContextAsync();
            var mstContainer = context.MstContainers
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == inputContainerNo
                    && x.FreightformCd == "E"
                    && x.PortScheduleId == null
                    && x.BookingId == null
                    && x.InspectionId == null);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstContainer = mstContainer.Where(mstContainer => mstContainer.OperatorCd == operatorCd);

            return await mstContainer.OrderByDescending(x => x.ContainerInfoId).FirstOrDefaultAsync();
        }
    }
}
