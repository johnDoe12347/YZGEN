using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS006;
using MS_WEB.Pages.MS195;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using System.Runtime.CompilerServices;

namespace MS_WEB.Services.Transactions
{
    public class BlSplitTransactionService : IBlSplitTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private DateTime? updateDt;
        private List<MstBl> _savedNewBls = new();

        public BlSplitTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveSplitedBlAsync(BlDataForView originalBlInfo, List<BlDataForView> splitedBlInfoList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            var blInfo = await FetchBlByBlIdOperatorCdAndUpdateDtAsync(originalBlInfo.BlId, operatorCd, originalBlInfo.UpdateDt);
            updateDt = DateTime.Now;
            blInfo.UpdateDt = updateDt;
            blInfo.LastUpdatedByCd = originalBlInfo.LastUpdatedByCd;
            blInfo.DeleteFlg = 1;

            _context.Entry(blInfo).State = EntityState.Modified;

            await CreateSplitedBlAsync(splitedBlInfoList, operatorCd, blInfo);

            await _context.SaveChangesAsync();

            await AddRelationsOfNewBlContainerAsync();
        }

        public async ValueTask MS195SaveSplitedBlAsync(BlSplitDataForView originalBlInfo, List<BlSplitDataForView> splitedBlInfoList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            var blInfo = await FetchBlByBlIdOperatorCdAndUpdateDtAsync(originalBlInfo.BlId, operatorCd, originalBlInfo.UpdateDt);

            await MS195CreateSplitedBlAsync(splitedBlInfoList, operatorCd, blInfo);

            await UpdateBlContainerRelationsAsync(originalBlInfo, splitedBlInfoList);
            await DeleteNoRelationContainersAsync(_context, originalBlInfo.PortScheduleId, $"{nameof(BlSaveTransactionService)}");
            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstBl> FetchBlByBlIdOperatorCdAndUpdateDtAsync(int blId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstBls
                .AsNoTracking()
                .FirstOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd
                    && mstBl.UpdateDt == updateDt);
        }

        private async ValueTask CreateSplitedBlAsync(List<BlDataForView> splitedBlInfoList, string operatorCd, MstBl blInfo)
        {
            foreach (var splitedBlInfo in splitedBlInfoList)
            {
                var blForSave = new MstBl()
                {
                    BlNo = splitedBlInfo.BlNo,
                    PortScheduleId = blInfo.PortScheduleId,
                    OperatorCd = blInfo.OperatorCd,
                    OperatorNmJpn = blInfo.OperatorNmJpn,
                    ShippingCd = blInfo.ShippingCd,
                    ShippingNmJpn = blInfo.ShippingNmJpn,
                    VesselCd = blInfo.VesselCd,
                    VesselNmJpn = blInfo.VesselNmJpn,
                    VoyageNo = blInfo.VoyageNo,
                    Por = blInfo.Por,
                    Pot = blInfo.Pot,
                    Pol = blInfo.Pol,
                    Pod = blInfo.Pod,
                    FinalDestinationCd = blInfo.FinalDestinationCd,
                    ShipperNm = blInfo.ShipperNm,
                    ShipperAddr = blInfo.ShipperAddr,
                    ConsigneeNm = blInfo.ConsigneeNm,
                    ConsigneeAddr = blInfo.ConsigneeAddr,
                    NotifyPartyNm = blInfo.NotifyPartyNm,
                    NotifyPartyAddr = blInfo.NotifyPartyAddr,
                    Marks = blInfo.Marks,
                    CommodityNmJpn = blInfo.CommodityNmJpn,
                    HsCd = blInfo.HsCd,
                    Quantity = splitedBlInfo.Quantity,
                    PackageCd = splitedBlInfo.PackageCd,
                    CargoWeight = splitedBlInfo.CargoWeight,
                    Measurement = splitedBlInfo.Measurement,
                    DsServiceCd = blInfo.DsServiceCd,
                    LdServiceCd = blInfo.LdServiceCd,
                    ForwarderNm = blInfo.ForwarderNm,
                    ForwarderAddress = blInfo.ForwarderAddress,
                    FreightformCd = blInfo.FreightformCd,
                    DsService = blInfo.DsService,
                    GrossWeight = blInfo.GrossWeight,
                    SpecialRemarksCd = blInfo.SpecialRemarksCd,
                    Remarks = blInfo.Remarks,
                    MarkNo = blInfo.MarkNo,
                    TempDsReasonCd = blInfo.TempDsReasonCd,
                    TempDsFrom = blInfo.TempDsFrom,
                    TempDsTo = blInfo.TempDsTo,
                    TransportCd = blInfo.TransportCd,
                    TransportFrom = blInfo.TransportFrom,
                    TransportTo = blInfo.TransportTo,
                    PlaceOfArrivalCd = blInfo.PlaceOfArrivalCd,
                    PlaceOfArrivalNm = blInfo.PlaceOfArrivalNm,
                    OtherLawCd1 = blInfo.OtherLawCd1,
                    OtherLawCd2 = blInfo.OtherLawCd2,
                    OtherLawCd3 = blInfo.OtherLawCd3,
                    OtherLawCd4 = blInfo.OtherLawCd4,
                    OtherLawCd5 = blInfo.OtherLawCd5,
                    Article = blInfo.Article,
                    DeleteFlg = 0,
                    LastUpdatedByCd = blInfo.LastUpdatedByCd,
                    CreateDt = updateDt,
                    UpdateDt = updateDt
                };

                _context.Entry(blForSave).State = EntityState.Added;
                await _context.SaveChangesAsync();
                await AddSavedNewBlsAsync(blForSave,splitedBlInfo, operatorCd);
            }
        }

        private async ValueTask AddSavedNewBlsAsync(MstBl savedNewBl, BlDataForView beforeBl, string operatorCd)
        {
            foreach (var container in beforeBl.FGContainerList)
            {
                var targetContainer = await FetchContainerAsync(container.ContainerInfoId, operatorCd, container.UpdateDt);

                if (targetContainer is not null)
                    savedNewBl.Containers.Add(targetContainer);
            }

            _savedNewBls.Add(savedNewBl);
        }


        private async ValueTask AddRelationsOfNewBlContainerAsync()
        {
            foreach (var savedNewBl in _savedNewBls)
            {
                _context.Update(savedNewBl);
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<MstContainer?> FetchContainerAsync(int containerInfoId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstContainers
                .SingleOrDefaultAsync(mstContainer =>
                    mstContainer.DeleteFlg == 0
                    && mstContainer.ContainerInfoId == containerInfoId
                    && mstContainer.OperatorCd == operatorCd
                    && mstContainer.UpdateDt == updateDt);
        }

        private async ValueTask MS195CreateSplitedBlAsync(List<BlSplitDataForView> splitedBlInfoList, string operatorCd, MstBl blInfo)
        {
            foreach (var splitedBlInfo in splitedBlInfoList)
            {
                var blForSave = new MstBl()
                {
                    BlNo = splitedBlInfo.BlNo,
                    PortScheduleId = blInfo.PortScheduleId,
                    OperatorCd = blInfo.OperatorCd,
                    OperatorNmJpn = blInfo.OperatorNmJpn,
                    ShippingCd = blInfo.ShippingCd,
                    ShippingNmJpn = blInfo.ShippingNmJpn,
                    ShippingNmEng = blInfo.ShippingNmEng,
                    VesselCd = blInfo.VesselCd,
                    VesselNmJpn = blInfo.VesselNmJpn,
                    VesselNmEng = blInfo.VesselNmEng,
                    VoyageNo = blInfo.VoyageNo,
                    BlType = blInfo.BlType,
                    ReceiveType = blInfo.ReceiveType,
                    DeliveryType = blInfo.DeliveryType,
                    Por = blInfo.Por,
                    Pot = blInfo.Pot,
                    Pol = blInfo.Pol,
                    Pod = blInfo.Pod,
                    FinalDestinationCd = blInfo.FinalDestinationCd,
                    ShipperNm = blInfo.ShipperNm,
                    ShipperAddr = blInfo.ShipperAddr,
                    ConsigneeNm = blInfo.ConsigneeNm,
                    ConsigneeAddr = blInfo.ConsigneeAddr,
                    NotifyPartyNm = blInfo.NotifyPartyNm,
                    NotifyPartyAddr = blInfo.NotifyPartyAddr,
                    Marks = blInfo.Marks,
                    CommodityNmEng = blInfo.CommodityNmEng,
                    CommodityNmJpn = blInfo.CommodityNmJpn,
                    DangerImdg1 = blInfo.DangerImdg1,
                    DangerImdg2 = blInfo.DangerImdg2,
                    DangerImdg3 = blInfo.DangerImdg3,
                    DangerImdg4 = blInfo.DangerImdg4,
                    DangerImdg5 = blInfo.DangerImdg5,
                    DangerUn1 = blInfo.DangerUn1,
                    DangerUn2 = blInfo.DangerUn2,
                    DangerUn3 = blInfo.DangerUn3,
                    DangerUn4 = blInfo.DangerUn4,
                    DangerUn5 = blInfo.DangerUn5,
                    HsCd = blInfo.HsCd,
                    Quantity = blInfo.Quantity,
                    PackageCd = blInfo.PackageCd,
                    CargoWeight = blInfo.CargoWeight,
                    Measurement = blInfo.Measurement,
                    SetTemperature = blInfo.SetTemperature,
                    TemperatureUnit = blInfo.TemperatureUnit,
                    DsServiceCd = blInfo.DsServiceCd,
                    LdServiceCd = blInfo.LdServiceCd,
                    ForwarderCd = blInfo.ForwarderCd,
                    ForwarderNm = blInfo.ForwarderNm,
                    ForwarderAddress = blInfo.ForwarderAddress,
                    FreightformCd = blInfo.FreightformCd,
                    DsService = blInfo.DsService,
                    GrossWeight = blInfo.GrossWeight,
                    PermissionInYard = blInfo.PermissionInYard,
                    CoastalTransportFlg = blInfo.CoastalTransportFlg,
                    SpecialRemarksCd = blInfo.SpecialRemarksCd,
                    Remarks = blInfo.Remarks,
                    RemarksAdd = blInfo.RemarksAdd,
                    SpecialDetensionFreetimeDays = blInfo.SpecialDetensionFreetimeDays,
                    SpecialDemurrageFreetimeDays = blInfo.SpecialDemurrageFreetimeDays,
                    MarkNo = blInfo.MarkNo,
                    TempDsReasonCd = blInfo.TempDsReasonCd,
                    TempDsFrom = blInfo.TempDsFrom,
                    TempDsTo = blInfo.TempDsTo,
                    TransportCd = blInfo.TransportCd,
                    TransportFrom = blInfo.TransportFrom,
                    TransportTo = blInfo.TransportTo,
                    PlaceOfArrivalCd = blInfo.PlaceOfArrivalCd,
                    PlaceOfArrivalNm = blInfo.PlaceOfArrivalNm,
                    ReturnPlaceCd = blInfo.ReturnPlaceCd,
                    OtherLawCd1 = blInfo.OtherLawCd1,
                    OtherLawCd2 = blInfo.OtherLawCd2,
                    OtherLawCd3 = blInfo.OtherLawCd3,
                    OtherLawCd4 = blInfo.OtherLawCd4,
                    OtherLawCd5 = blInfo.OtherLawCd5,
                    Article = blInfo.Article,
                    DeleteFlg = 0,
                    LastUpdatedByCd = blInfo.LastUpdatedByCd,
                    CreateDt = DateTime.Now
                };

                _context.Entry(blForSave).State = EntityState.Added;
                await _context.SaveChangesAsync();

                //B/L情報を取得し直してBL_IDをセット
                MstBl? tmp = await _context.MstBls
                     .AsNoTracking()
                     .Where(c => c.PortScheduleId == blInfo.PortScheduleId
                     && c.BlNo == blForSave.BlNo)
                     .OrderByDescending(c => c.BlId)
                     .FirstOrDefaultAsync();
                blForSave.BlId = tmp?.BlId ?? 0;
                splitedBlInfo.OrigBl = blForSave;
                splitedBlInfo.OrigContainerList = new();

                foreach (var splitedContainer in splitedBlInfo.FGContainerList)
                {
                    var containerInfo = await FetchContainerAsync(splitedContainer.ContainerInfoId, operatorCd, splitedContainer.UpdateDt);
                    containerInfo.LastUpdatedByCd = blForSave.LastUpdatedByCd;
                    containerInfo.UpdateDt = updateDt;

                    _context.Entry(containerInfo).State = EntityState.Modified;

                    blForSave.Containers.Add(containerInfo);
                    splitedBlInfo.OrigContainerList.Add(containerInfo);
                }
                _context.Update(blForSave);
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask UpdateBlContainerRelationsAsync(BlSplitDataForView originalBlInfo, List<BlSplitDataForView> splitedBlInfoList)
        {
            //await AddRelationsOfNewContainerAsync(splitedBlInfoList);
            await RemoveRelationsOfUnsavedExistingBlContainerAsync(originalBlInfo, splitedBlInfoList);
        }

        private async ValueTask AddRelationsOfNewContainerAsync(List<BlSplitDataForView> splitedBlInfoList)
        {

            //var newBlContainers = _savedContainers
            //    .Where(savedContaier => !_savedBl.Containers.Has(savedContaier))
            //    .ToList();
            //_savedBl.Containers.AddRange(newBlContainers);

            //_context.Update(_savedBl);
            //await _context.SaveChangesAsync();


            //foreach (var blInfo in splitedBlInfoList)
            //{
            //    var newBlContainers = blInfo.FGContainerList
            //        .Where(savedContaier => !blInfo.FGContainerList.Has(savedContaier))
            //        .ToList();
            //    blInfo.OrigBl.Containers.AddRange(newBlContainers);

            //    _context.Update(blInfo.OrigBl);

            //}
            //await _context.SaveChangesAsync();
        }

        private async ValueTask RemoveRelationsOfUnsavedExistingBlContainerAsync(BlSplitDataForView originalBlInfo, List<BlSplitDataForView> splitedBlInfoList)
        {
            var saveBl = await _context.MstBls
                .Include(x => x.Containers)
                 .Where(x => x.BlId == originalBlInfo.OrigBl.BlId)
                 .FirstOrDefaultAsync();
            if (saveBl == null) return;

            foreach (var blInfo in splitedBlInfoList)
            {
                saveBl.Containers.RemoveAll(c => blInfo.OrigBl.Containers.Has(c));
            }

            _context.Update(saveBl);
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

    }
}
