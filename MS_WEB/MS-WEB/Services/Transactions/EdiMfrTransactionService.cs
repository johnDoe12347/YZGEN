using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class EdiMfrTransactionService : IEdiMfrTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;
        private MstBl _savedBl = new();
        private List<MstContainer> _savedContainers = new();

        public EdiMfrTransactionService(
            IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveBlAndContainersInfo(MstPortschedule mstPortschedule, MstBl mstBl, List<MsmContainer> msmContainers, List<MstContainer> mstContainers, string fileName)
        {
            _context = await _factory.CreateDbContextAsync();
            _savedBl = new();
            _savedContainers = new();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await updateMstPortScheduleAsync(mstPortschedule, mstBl.OperatorCd);

                var bLresult = await TryGetBlAsync(mstBl);
                if (bLresult.sameDataExists)
                    await UpdateBlAsync(bLresult.currentBl, mstBl);
                else
                    mstBl.BlId = await CreateBlAsync(mstBl);

                foreach (var container in mstContainers)
                {
                    var mstContainer = new MstContainer();
                    container.OperatorCd = mstBl.OperatorCd;
                    container.OperatorNmJpn = mstBl.OperatorNmJpn;

                    if (container.ContainerNo.StartsWith("DUMY"))
                    {
                        mstContainer = await CreateMstContainerAsync(container);
                        var errorMsg = $"コンテナ番号[{mstContainer.ContainerNo}]：ダミーコンテナ番号が登録されました。";
                        await SaveEdiMonitorAsync(container.OperatorCd, fileName, errorMsg, true);
                    }
                    else
                    {
                        var msmContainer = msmContainers.FindByContainerNo(container.ContainerNo);
                        var msmContainerresult = await TryGetMsmContainerAsync(msmContainer);
                        if (msmContainerresult.sameDataExists)
                        {
                            await UpdateMsmContainerAsync(msmContainerresult.currentContainer, msmContainer);
                            mstContainer = await SaveMstContaiersAsync(mstBl, container);
                        }
                        else
                        {
                            await CreateMsmContainerAsync(msmContainer);
                            mstContainer = await CreateMstContainerAsync(container);
                        }
                    }

                    _savedContainers.Add(mstContainer);

                    var permission = await FindMstPermissionInfoAsync(mstPortschedule.PortScheduleId, mstContainer.ContainerNo, mstBl.BlNo);

                    if (permission is null)
                        await CreateMstPermissionAsync(mstPortschedule, mstContainer, mstBl);
                }

                await AddRelationsOfNewContainerAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateMstPermissionAsync(MstPortschedule portschedule, MstContainer container, MstBl bl)
        {
            var permission = new MstPermission();
            permission.PortScheduleId = portschedule.PortScheduleId;
            permission.ContainerInfoId = container.ContainerInfoId;
            permission.ContainerNo = container.ContainerNo;
            permission.BlId = bl.BlId;
            permission.BlNo = bl.BlNo;
            permission.ImpOrExp = container.ImpOrExp;
            permission.LastUpdatedByCd = container.LastUpdatedByCd;
            permission.DeleteFlg = 0;
            permission.CreateDt = DateTime.Now;

            _context.Entry(permission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstPermission> FindMstPermissionInfoAsync(int portScheduleId, string containerNo, string blNo)
        {
            return await _context.MstPermissions
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && x.ContainerNo == containerNo
                    && x.BlNo == blNo)
                .FirstOrDefaultAsync();
        }

        private async ValueTask updateMstPortScheduleAsync(MstPortschedule mstPortschedule, string operatorCd)
        {
            mstPortschedule.LastUpdatedByCd = operatorCd;
            mstPortschedule.UpdateDt = DateTime.Now;

            _context.Entry(mstPortschedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task SaveEdiMonitorAsync(string operatorCd, string fileName, string errorMsg, bool IsError)
        {
            var ediMonitor = new MstEdiMonitor
            {
                EdiType = "NACCS",
                ReceiveFile = fileName,
                Error = IsError,
                Message = errorMsg,
                OperatorCd = operatorCd,
                ProcessTime = DateTime.Now,
                DisplayFlg = 1
            };
            _context.Entry(ediMonitor).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstContainer> SaveMstContaiersAsync(MstBl mstBl, MstContainer mstContainer)
        {
            var mstContainerresult = await TryGetMstContainerAsync(mstBl, mstContainer);
            if (mstContainerresult.sameDataExists)
                mstContainer = await UpdateMstContainerAsync(mstContainerresult.currentContainer, mstContainer);
            else
                mstContainer = await CreateMstContainerAsync(mstContainer);

            return mstContainer;
        }

        private async ValueTask CreateMsmContainerAsync(MsmContainer container)
        {
            container.DeleteFlg = 0;
            container.CreateDt = DateTime.Now;
            container.UpdateDt = DateTime.Now;

            _context.Entry(container).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMsmContainerAsync(MsmContainer currentContainer, MsmContainer editedContainer)
        {
            currentContainer.ContainerSizeCd = editedContainer.ContainerSizeCd;
            currentContainer.ContainerTypeCd = editedContainer.ContainerTypeCd;
            currentContainer.ContainerHeightCd = editedContainer.ContainerHeightCd;
            currentContainer.ContainerOwnershipCd = editedContainer.ContainerOwnershipCd;
            currentContainer.ContainerApplicableTreatyCd = editedContainer.ContainerApplicableTreatyCd;
            currentContainer.VanningForm = editedContainer.VanningForm;
            currentContainer.LastUpdatedByCd = editedContainer.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmContainer? currentContainer)> TryGetMsmContainerAsync(MsmContainer container)
        {
            var targetContainer = await _context.MsmContainers.FindAsync(container.ContainerNo);
            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask<(bool sameDataExists, MstBl? currentBl)> TryGetBlAsync(MstBl bl)
        {
            var targetBl = await _context.MstBls
                .Include(currentBl => currentBl.Containers)
                .ThenInclude(container => container.Bls)
                .SingleOrDefaultAsync(currentBl => currentBl.BlId == bl.BlId);
            return (targetBl is not null, targetBl);
        }

        private async ValueTask AddRelationsOfNewContainerAsync()
        {
            var newBlContainers = _savedContainers
                .Where(savedContaier => !_savedBl.Containers.Has(savedContaier))
                .ToList();

            _savedBl.Containers.AddRange(newBlContainers);
            _context.Update(_savedBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask<int> CreateBlAsync(MstBl bl)
        {
            bl.DeleteFlg = 0;
            bl.CreateDt = DateTime.Now;

            await _context.AddAsync(bl);
            await _context.SaveChangesAsync();
            _savedBl = bl;

            return bl.BlId;
        }

        private async ValueTask UpdateBlAsync(MstBl currentBl, MstBl editedBl)
        {
            currentBl.PortScheduleId = editedBl.PortScheduleId;
            currentBl.OperatorCd = editedBl.OperatorCd;
            currentBl.OperatorNmJpn = editedBl.OperatorNmJpn;
            currentBl.VesselCd = editedBl.VesselCd;
            currentBl.VesselNmJpn = editedBl.VesselNmJpn;
            currentBl.VesselNmEng = editedBl.VesselNmEng;
            currentBl.ShippingCd = editedBl.ShippingCd;
            currentBl.ShippingNmJpn = editedBl.ShippingNmJpn;
            currentBl.ShippingNmEng = editedBl.ShippingNmEng;
            currentBl.VoyageNo = editedBl.VoyageNo;
            currentBl.Pot = editedBl.Pot;
            currentBl.Pol = editedBl.Pol;
            currentBl.Pod = editedBl.Pod;
            currentBl.FinalDestinationCd = editedBl.FinalDestinationCd;
            currentBl.FinalDestinationNm = editedBl.FinalDestinationNm;
            currentBl.ShipperNm = editedBl.ShipperNm;
            currentBl.ShipperAddr = editedBl.ShipperAddr;
            currentBl.ConsigneeNm = editedBl.ConsigneeNm;
            currentBl.ConsigneeAddr = editedBl.ConsigneeAddr;
            currentBl.NotifyPartyNm = editedBl.NotifyPartyNm;
            currentBl.NotifyPartyAddr = editedBl.NotifyPartyAddr;
            currentBl.NotifyParty1Nm = editedBl.NotifyParty1Nm;
            currentBl.NotifyParty1Addr = editedBl.NotifyParty1Addr;
            currentBl.CommodityNmJpn = editedBl.CommodityNmJpn;
            currentBl.CommodityNmEng = editedBl.CommodityNmEng;
            currentBl.HsCd = editedBl.HsCd;
            currentBl.Marks = editedBl.Marks;
            currentBl.Quantity = editedBl.Quantity;
            currentBl.PackageCd = editedBl.PackageCd;
            currentBl.GrossWeight = editedBl.GrossWeight;
            currentBl.GrossWeightUnit = editedBl.GrossWeightUnit;
            currentBl.CargoWeight = editedBl.CargoWeight;
            currentBl.CargoWeightUnit = editedBl.CargoWeightUnit;
            currentBl.Measurement = editedBl.Measurement;
            currentBl.MeasurementUnit = editedBl.MeasurementUnit;
            currentBl.SpecialRemarksCd = editedBl.SpecialRemarksCd;
            currentBl.TempDsFlg = editedBl.TempDsFlg;
            currentBl.TempDsReasonCd = editedBl.TempDsReasonCd;
            currentBl.TempDsTo = editedBl.TempDsTo;
            currentBl.TransportCd = editedBl.TransportCd;
            currentBl.TransportFrom = editedBl.TransportFrom;
            currentBl.TransportTo = editedBl.TransportTo;
            currentBl.PlaceOfArrivalCd = editedBl.PlaceOfArrivalCd;
            currentBl.PlaceOfArrivalNm = editedBl.PlaceOfArrivalNm;
            currentBl.OtherLawCd1 = editedBl.OtherLawCd1;
            currentBl.OtherLawCd2 = editedBl.OtherLawCd2;
            currentBl.OtherLawCd3 = editedBl.OtherLawCd3;
            currentBl.OtherLawCd4 = editedBl.OtherLawCd4;
            currentBl.OtherLawCd5 = editedBl.OtherLawCd5;
            currentBl.Article = currentBl.Article;
            currentBl.DsServiceCd = editedBl.DsServiceCd;
            currentBl.FreightformCd = editedBl.FreightformCd;
            currentBl.LastUpdatedByCd = editedBl.LastUpdatedByCd;
            currentBl.UpdateDt = DateTime.Now;

            _context.Update(currentBl);
            await _context.SaveChangesAsync();
            _savedBl = currentBl;
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetMstContainerAsync(MstBl mstBl, MstContainer container)
        {
            var targetContainer = await _context.MstContainers
                .Include(mstContainer => mstContainer.Bls)
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefaultAsync(mstContainer =>
                    mstContainer.ContainerNo == container.ContainerNo
                    && mstContainer.PortScheduleId == container.PortScheduleId
                    && mstContainer.ShippingCd == container.ShippingCd
                    && mstContainer.DeleteFlg == 0
                    && mstContainer.Bls.Contains(mstBl));

            return (targetContainer is not null, targetContainer);
        }

        private async ValueTask<MstContainer> CreateMstContainerAsync(MstContainer container)
        {
            container.DeleteFlg = 0;
            container.CreateDt = DateTime.Now;

            _context.Entry(container).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return container;
        }

        private async ValueTask<MstContainer> UpdateMstContainerAsync(MstContainer currentContainer, MstContainer containerInfo)
        {
            currentContainer.OperatorCd = containerInfo.OperatorCd;
            currentContainer.OperatorNmJpn = containerInfo.OperatorNmJpn;
            currentContainer.Seal1 = containerInfo.Seal1;
            currentContainer.Seal2 = containerInfo.Seal2;
            currentContainer.Seal3 = containerInfo.Seal3;
            currentContainer.Seal4 = containerInfo.Seal4;
            currentContainer.Seal5 = containerInfo.Seal5;
            currentContainer.Seal6 = containerInfo.Seal6;
            currentContainer.FreightformCd = containerInfo.FreightformCd;
            currentContainer.ContainerSize = containerInfo.ContainerSize;
            currentContainer.ContainerHeight = containerInfo.ContainerHeight;
            currentContainer.ContainerType = containerInfo.ContainerType;
            currentContainer.DsServiceCd = containerInfo.DsServiceCd;
            currentContainer.LastUpdatedByCd = containerInfo.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return currentContainer;
        }
    }

}
