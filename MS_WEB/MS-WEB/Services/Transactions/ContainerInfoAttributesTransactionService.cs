using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ContainerInfoAttributesTransactionService : IContainerInfoAttributesTransactionService
    {
        private readonly ICcxTransactionService _ccxTransactionService;
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public ContainerInfoAttributesTransactionService(IDbContextFactory<AomiMsContext> factory, ICcxTransactionService ccxTransactionService)
        {
            _factory = factory;
            _ccxTransactionService = ccxTransactionService;
        }

        public async ValueTask SaveContainerInfoAttributesAsync(MstContainer mstContainer, MsmContainer msmContainer)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await UpdateMsmContainerAsync(msmContainer);
                await HandleMstContainerAndNaccsCcxAsync(mstContainer);
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask HandleMstContainerAndNaccsCcxAsync(MstContainer mstContainer)
        {
            var result = await TryGetContainerAsync(mstContainer);
            if (result.sameDataExists)
            {
                var hasChanges = HasResealDataChanged(result.currentContainer, mstContainer);
                await UpdateMstContainerAsync(result.currentContainer, mstContainer);

                if (hasChanges)
                {
                    await CreateCcxInformationAsync(mstContainer);
                }
            }
        }

        private async ValueTask CreateCcxInformationAsync(MstContainer mstContainer)
        {
            var now = DateTime.Now;
            var mstNaccsCcx = new MstNaccsCcx()
            {
                ReqGroupId = 1,
                OperatorCd = mstContainer.OperatorCd,
                NaccsCd = "CCX",
                Cno = mstContainer.ContainerNo,
                Sel1 = mstContainer.Reseal1,
                Sel2 = mstContainer.Reseal2,
                Sel3 = mstContainer.Reseal3,
                Sel4 = mstContainer.Reseal4,
                Sel5 = mstContainer.Reseal5,
                Sel6 = mstContainer.Reseal6,
                LastUpdatedByCd = nameof(ContainerInfoAttributesTransactionService),
                DeleteFlg = false,
                NaccsSendDt = now,
                CreateDt = now,
                UpdateDt = now
            };
            await _ccxTransactionService.SaveCcxInformationAsync(mstNaccsCcx, mstContainer);
        }

        private bool HasResealDataChanged(MstContainer? currentContainer, MstContainer mstContainer)
        {
            if (currentContainer == null || mstContainer == null)
                return false;

            return !IsDataEqual(currentContainer.Reseal1, mstContainer.Reseal1)
                || !IsDataEqual(currentContainer.Reseal2, mstContainer.Reseal2)
                || !IsDataEqual(currentContainer.Reseal3, mstContainer.Reseal3)
                || !IsDataEqual(currentContainer.Reseal4, mstContainer.Reseal4)
                || !IsDataEqual(currentContainer.Reseal5, mstContainer.Reseal5)
                || !IsDataEqual(currentContainer.Reseal6, mstContainer.Reseal6);
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _context.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask UpdateMstContainerAsync(MstContainer currentContainer, MstContainer containerInfo)
        {
            bool isReefer = !string.IsNullOrWhiteSpace(containerInfo.ContainerType) && containerInfo.ContainerType[0] == 'R';

            if (!string.IsNullOrEmpty(containerInfo.InventoryStatus))
                currentContainer.InventoryStatus = containerInfo.InventoryStatus;

            currentContainer.ContainerInfoId = containerInfo.ContainerInfoId;
            currentContainer.ContainerNo = containerInfo.ContainerNo;
            currentContainer.ContainerSize = containerInfo.ContainerSize;
            currentContainer.ContainerType = containerInfo.ContainerType;
            currentContainer.ContainerHeight = containerInfo.ContainerHeight;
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
            currentContainer.Seal4 = containerInfo.Seal4;
            currentContainer.Seal5 = containerInfo.Seal5;
            currentContainer.Seal6 = containerInfo.Seal6;
            currentContainer.Reseal1 = containerInfo.Reseal1;
            currentContainer.Reseal2 = containerInfo.Reseal2;
            currentContainer.Reseal3 = containerInfo.Reseal3;
            currentContainer.Reseal4 = containerInfo.Reseal4;
            currentContainer.Reseal5 = containerInfo.Reseal5;
            currentContainer.Reseal6 = containerInfo.Reseal6;
            currentContainer.DangerFlg = containerInfo.DangerFlg;
            currentContainer.AsDryFlg = containerInfo.AsDryFlg;
            currentContainer.ManagementFlg = containerInfo.ManagementFlg;
            currentContainer.RefFlg = containerInfo.RefFlg;
            currentContainer.SetReeferTemp = !string.IsNullOrWhiteSpace(containerInfo.SetReeferTemp) ? containerInfo.SetReeferTemp : null;
            currentContainer.SetReeferUnit = !string.IsNullOrWhiteSpace(containerInfo.SetReeferTemp) ? containerInfo.SetReeferUnit : null;
            currentContainer.CurrentReeferTemp = !string.IsNullOrWhiteSpace(containerInfo.CurrentReeferTemp) ? containerInfo.CurrentReeferTemp : null;
            currentContainer.CurrentReeferUnit = !string.IsNullOrWhiteSpace(containerInfo.CurrentReeferTemp) ? containerInfo.CurrentReeferUnit : null;
            currentContainer.ChartFlg = containerInfo.ChartFlg;
            currentContainer.VentOpenRate = containerInfo.VentOpenRate;
            currentContainer.AmountOfVentilation = containerInfo.AmountOfVentilation;
            currentContainer.VentilatorOpeningDiv = containerInfo.VentilatorOpeningDiv;
            currentContainer.PtiDate = containerInfo.PtiDate;
            currentContainer.Pti = containerInfo.PtiDate == null ? "0" : "1";
            currentContainer.Precool = containerInfo.Precool;
            currentContainer.DangerImdg1 = containerInfo.DangerImdg1;
            currentContainer.DangerImdg2 = containerInfo.DangerImdg2;
            currentContainer.DangerImdg3 = containerInfo.DangerImdg3;
            currentContainer.DangerImdg4 = containerInfo.DangerImdg4;
            currentContainer.DangerImdg5 = containerInfo.DangerImdg5;
            currentContainer.DangerImdg6 = containerInfo.DangerImdg6;
            currentContainer.DangerImdg7 = containerInfo.DangerImdg7;
            currentContainer.DangerImdg8 = containerInfo.DangerImdg8;
            currentContainer.DangerImdg9 = containerInfo.DangerImdg9;
            currentContainer.DangerImdg10 = containerInfo.DangerImdg10;
            currentContainer.DangerUn1 = containerInfo.DangerUn1;
            currentContainer.DangerUn2 = containerInfo.DangerUn2;
            currentContainer.DangerUn3 = containerInfo.DangerUn3;
            currentContainer.DangerUn4 = containerInfo.DangerUn4;
            currentContainer.DangerUn5 = containerInfo.DangerUn5;
            currentContainer.DangerUn6 = containerInfo.DangerUn6;
            currentContainer.DangerUn7 = containerInfo.DangerUn7;
            currentContainer.DangerUn8 = containerInfo.DangerUn8;
            currentContainer.DangerUn9 = containerInfo.DangerUn9;
            currentContainer.DangerUn10 = containerInfo.DangerUn10;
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

        private async ValueTask UpdateMsmContainerAsync(MsmContainer msmContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetMsmContainerAsync(msmContainer);

            if (result.sameDataExists)
                await UpdateMsmContainerAsync(result.currentContainer, msmContainer);
        }

        private async ValueTask<(bool sameDataExists, MsmContainer? currentContainer)> TryGetMsmContainerAsync(MsmContainer container)
        {
            var targetContainer = await _context.MsmContainers.FindAsync(container.ContainerNo);
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask UpdateMsmContainerAsync(MsmContainer currentContainer, MsmContainer msmContainer)
        {
            currentContainer.ContainerSizeCd = msmContainer.ContainerSizeCd;
            currentContainer.ContainerTypeCd = msmContainer.ContainerTypeCd;
            currentContainer.ContainerHeightCd = msmContainer.ContainerHeightCd;
            currentContainer.LastUpdatedByCd = msmContainer.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private bool IsDataEqual(string? firstData, string? secondData)
        {
            if (string.IsNullOrWhiteSpace(firstData) && string.IsNullOrWhiteSpace(secondData))
                return true;

            return string.Equals(firstData, secondData, StringComparison.Ordinal);
        }
    }
}
