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
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MstContainerCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        public async ValueTask MS030SaveAsync(MstContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetContainerAsync(container);
            if (result.sameDataExists)
                await MS030UpdateAsync(result.currentContainer, container);
        }

        private async ValueTask MS030UpdateAsync(MstContainer currentContainer, MstContainer containerInfo)
        {
            bool isReefer = !string.IsNullOrWhiteSpace(containerInfo.ContainerType) && containerInfo.ContainerType[0] == 'R';

            if (!string.IsNullOrEmpty(containerInfo.InventoryStatus))
                currentContainer.InventoryStatus = containerInfo.InventoryStatus;

            currentContainer.ContainerInfoId = containerInfo.ContainerInfoId;
            currentContainer.ContainerNo = containerInfo.ContainerNo;
            currentContainer.ContainerSize = containerInfo.ContainerSize;
            currentContainer.PortScheduleId = containerInfo.PortScheduleId;
            currentContainer.CargoWeight = containerInfo.CargoWeight;
            currentContainer.ImpOrExp = containerInfo.ImpOrExp;
            currentContainer.VoyageNo = containerInfo.VoyageNo;
            currentContainer.Pol = containerInfo.Pol;
            currentContainer.OperatorCd = containerInfo.OperatorCd;
            currentContainer.OperatorNmJpn = containerInfo.OperatorNmJpn;
            currentContainer.ShippingCd = containerInfo.ShippingCd;
            currentContainer.ShippingNmJpn = containerInfo.ShippingNmJpn;
            currentContainer.VesselCd = containerInfo.VesselCd;
            currentContainer.VesselNmJpn = containerInfo.VesselNmJpn;
            currentContainer.YardLocation = containerInfo.YardLocation;
            currentContainer.FreightformCd = containerInfo.FreightformCd;
            currentContainer.GrossWeight = containerInfo.GrossWeight;
            currentContainer.RankCd = containerInfo.RankCd;
            currentContainer.Seal1 = containerInfo.Seal1;
            currentContainer.Seal2 = containerInfo.Seal2;
            currentContainer.Seal3 = containerInfo.Seal3;
            currentContainer.Reseal1 = containerInfo.Reseal1;
            currentContainer.Reseal2 = containerInfo.Reseal2;
            currentContainer.Reseal3 = containerInfo.Reseal3;
            currentContainer.DangerFlg = string.IsNullOrWhiteSpace(containerInfo.DangerImdg1 + containerInfo.DangerImdg2 + containerInfo.DangerImdg3
                + containerInfo.DangerImdg4 + containerInfo.DangerImdg5 + containerInfo.DangerUn1 + containerInfo.DangerUn2 + containerInfo.DangerUn3
                + containerInfo.DangerUn4 + containerInfo.DangerUn5) ? 0 : 1;
            currentContainer.RefFlg = isReefer && !string.IsNullOrWhiteSpace(containerInfo.SetReeferTemp) ? 1 : 0;
            currentContainer.AsDryFlg = isReefer && currentContainer.RefFlg == 0 ? 1 : 0;
            currentContainer.ManagementFlg = containerInfo.ManagementFlg;
            currentContainer.SetReeferTemp = containerInfo.SetReeferTemp;
            currentContainer.SetReeferUnit = containerInfo.SetReeferUnit;
            currentContainer.CurrentReeferTemp = containerInfo.CurrentReeferTemp;
            currentContainer.CurrentReeferUnit = containerInfo.CurrentReeferUnit;
            currentContainer.ChartFlg = containerInfo.ChartFlg;
            currentContainer.VentilatorOpeningDiv = containerInfo.VentilatorOpeningDiv;
            currentContainer.AmountOfVentilation = containerInfo.AmountOfVentilation;
            currentContainer.PtiDate = containerInfo.PtiDate;
            currentContainer.Precool = containerInfo.Precool;
            currentContainer.DangerImdg1 = containerInfo.DangerImdg1;
            currentContainer.DangerImdg2 = containerInfo.DangerImdg2;
            currentContainer.DangerImdg3 = containerInfo.DangerImdg3;
            currentContainer.DangerImdg4 = containerInfo.DangerImdg4;
            currentContainer.DangerImdg5 = containerInfo.DangerImdg5;
            currentContainer.DangerUn1 = containerInfo.DangerUn1;
            currentContainer.DangerUn2 = containerInfo.DangerUn2;
            currentContainer.DangerUn3 = containerInfo.DangerUn3;
            currentContainer.DangerUn4 = containerInfo.DangerUn4;
            currentContainer.DangerUn5 = containerInfo.DangerUn5;
            currentContainer.OverTop = containerInfo.OverTop;
            currentContainer.OverWideLeft = containerInfo.OverWideLeft;
            currentContainer.OverWideRight = containerInfo.OverWideRight;
            currentContainer.OverLengthFront = containerInfo.OverLengthFront;
            currentContainer.OverLengthAfter = containerInfo.OverLengthAfter;
            currentContainer.Remarks = containerInfo.Remarks;
            currentContainer.AdministratorChange = 0;
            currentContainer.DeleteFlg = 0;
            currentContainer.LastUpdatedByCd = containerInfo.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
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

        public async ValueTask DeleteNoRelationContainersAsync(MSWeb01Context context, int portscheduleId, [CallerMemberName] string methodName = "")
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

        public async ValueTask SaveGrossWeightChangeAsync(List<StatusChangeContainer> containers, decimal? inputGrossWeight, User user)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containers.Select(c => c.MstContainer))
            {
                var result = await TryGetContainerAsync(container);
                if (!result.sameDataExists)
                    // TODO: 更新したいデータが存在しない Exception
                    throw new Exception();

                MstContainer currentContainer = result.currentContainer;
                currentContainer.GrossWeight = inputGrossWeight;
                currentContainer.LastUpdatedByCd = user.Name;
                currentContainer.UpdateDt = DateTime.Now;
                _context.Entry(currentContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
    }
}
