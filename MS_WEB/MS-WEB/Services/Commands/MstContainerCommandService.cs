using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS182;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared;
using System.Runtime.CompilerServices;

namespace MS_WEB.Services.Commands
{
    public class MstContainerCommandService : IMstContainerCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MstContainerCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        public async ValueTask RemarksSaveAsync(MstContainer container)
        {
            await using var context = await _factory.CreateDbContextAsync();

            var result = await context.MstContainers.FindAsync(container.ContainerInfoId);

            if (result is not null)
            {
                result.Remarks = container.Remarks;
                result.LastUpdatedByCd = container.LastUpdatedByCd;
                result.UpdateDt = DateTime.Now;

                context.Entry(result).State = EntityState.Modified;

                await context.SaveChangesAsync();
            }
        }

        public async ValueTask SaveContainerGroupListNoAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetContainerAsync(container);
            if (result.sameDataExists)
                await UpdateContainerGroupListNoAsync(result.currentContainer, container);
            else
                throw new DataNotFoundException();
        }

        private async ValueTask UpdateContainerGroupListNoAsync(MstContainer currentContainer, MstContainer container)
        {
            currentContainer.ListNo = container.ListNo;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveInventoryStatusAsync(IEnumerable<StatusChangeContainer> containers, InventoryStatus inventoryStatus, User user)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containers.Select(c => c.MstContainer))
            {
                var result = await TryGetContainerAsync(container);
                if (!result.sameDataExists)
                    // TODO: 更新したいデータが存在しない Exception
                    throw new Exception();

                MstContainer currentContainer = result.currentContainer;
                currentContainer.InventoryStatus = inventoryStatus.Code;
                currentContainer.LastUpdatedByCd = user.Name;
                currentContainer.UpdateDt = DateTime.Now;
                _context.Entry(currentContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveRankCdAsync(IEnumerable<StatusChangeContainer> statusChangeContainers, User user)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var statusChangeContainer in statusChangeContainers)
            {
                var result = await TryGetContainerAsync(statusChangeContainer.MstContainer);
                if (!result.sameDataExists)
                    // TODO: 更新したいデータが存在しない Exception
                    throw new Exception();

                MstContainer currentContainer = result.currentContainer;
                if (currentContainer.RankCd == statusChangeContainer.Damage.Code)
                    continue;

                currentContainer.RankCd = statusChangeContainer.Damage.Code;
                currentContainer.LastUpdatedByCd = user.Name;
                currentContainer.UpdateDt = DateTime.Now;
                _context.Entry(currentContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveDamageRankAsync(int containerInfoId, string rankCd, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetContainer = await _context.MstContainers.FindAsync(containerInfoId);
            if (targetContainer == null)
                return;

            targetContainer.RankCd = rankCd;
            targetContainer.UpdateDt = DateTime.Now;
            targetContainer.LastUpdatedByCd = userName;

            _context.Entry(targetContainer).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteNoRelationContainersAsync(AomiMsContext context, int portscheduleId, [CallerMemberName] string methodName = "")
        {
            var deleteContainers = await context.MstContainers
                .Include(container => container.Bls)
                .Where(container =>
                    container.PortScheduleId == portscheduleId
                    && !container.BookingId.HasValue
                    && container.Bls.Count == 0
                    && container.DeleteFlg == 0)
                .ToListAsync();

            foreach (var deleteContainer in deleteContainers)
            {
                deleteContainer.DeleteFlg = 1;
                deleteContainer.LastUpdatedByCd = methodName;
                deleteContainer.UpdateDt = DateTime.Now;
                context.Update(deleteContainer);
            }

            await context.SaveChangesAsync();
        }

        public async ValueTask SaveContainerAdminchangeNotificationNoAsync(int containerInfoId, string adminchangeNotificationNo, DateTime outputDate, User user)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetContainer = await _context.MstContainers.FindAsync(containerInfoId);
            if (targetContainer == null)
                return;

            targetContainer.AdminchangeNotificationNo = adminchangeNotificationNo;
            targetContainer.AdminchangeOutputDate = outputDate;
            targetContainer.UpdateDt = DateTime.Now;
            targetContainer.LastUpdatedByCd = user.Name;

            _context.Entry(targetContainer).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask GT003UpdateAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetContainer = await _context.MstContainers.FindAsync(mstContainer.ContainerInfoId);

            if (targetContainer == null)
                throw new DataNotFoundException();

            targetContainer.YardLocation = mstContainer.YardLocation;
            targetContainer.Remarks = mstContainer.YardLocation;
            targetContainer.Movement = mstContainer.Movement;
            targetContainer.Movement = mstContainer.Movement;
            targetContainer.OperatorNmJpn = mstContainer.OperatorNmJpn;
            targetContainer.PlacardNo = mstContainer.PlacardNo;
            targetContainer.UpdateDt = mstContainer.UpdateDt;
            targetContainer.LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            targetContainer.DeleteFlg = 0;

            _context.Entry(targetContainer).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveExtendedFreeTimeAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            if (targetContainer == null)
                return;

            targetContainer.ExtendedDemurrageFreeTimeEndDate = container.ExtendedDemurrageFreeTimeEndDate;
            targetContainer.UpdateDt = DateTime.Now;
            targetContainer.LastUpdatedByCd = container.LastUpdatedByCd;

            _context.Entry(targetContainer).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async ValueTask ContainerSaveForGateAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetContainerAsync(container);

            if (result.sameDataExists)
                await ContainerUpdateAsync(result.currentContainer, container);
        }

        private async ValueTask ContainerUpdateAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.ContainerInfoId = container.ContainerInfoId;
            currentContainer.ContainerSize = container.ContainerSize;
            currentContainer.ContainerType = container.ContainerType;
            currentContainer.ContainerHeight = container.ContainerHeight;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveMstContainerAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            _context.Entry(container).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateContainerAsync(List<MstContainer> containerList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containerList)
            {
                var result = await TryGetContainerAsync(container);

                if (result.sameDataExists)
                    await UpdateContainerAsync(result.currentContainer, container);
            }
        }

        private async ValueTask UpdateContainerAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.ReturnPlaceCd = container.ReturnPlaceCd;
            currentContainer.ReturnPreplace = container.ReturnPreplace;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateTerminalEntryDateAsync(List<MstContainer> containerList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containerList)
            {
                var result = await TryGetContainerAsync(container);

                if (result.sameDataExists)
                    await UpdateTerminalEntryDateAsync(result.currentContainer, container);
            }
        }

        private async ValueTask UpdateTerminalEntryDateAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.TerminalEntryDate = container.TerminalEntryDate;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
