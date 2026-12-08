using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Services.Queries;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Services.Transactions
{
    public class BlSplitSaveTransactionService : IBlSplitSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;
        private IMstBlQueryService _mstBlQueryService;
        private List<MstContainer> _containerList = new();
        private List<MstBl> _savedNewBlList = new();

        public BlSplitSaveTransactionService(IDbContextFactory<AomiMsContext> factory
            , IMstBlQueryService mstBlQueryService)
        {
            _factory = factory;
            _mstBlQueryService = mstBlQueryService;
        }

        public async ValueTask SaveAsync(List<MstBl> blSplitList, MstBl originalBl, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var result = await TryFetchMstBlAsync(originalBl.BlId);
                if (!result.sameItemExists)
                    return;

                await ValidateBlSplitListAsync(blSplitList, result.currentMstBl);
                _containerList = originalBl.Containers;
                await SaveMstBlAndMstBlMstContainerAsync(result.currentMstBl, blSplitList, operatorCd);
                await SaveMstPermissionAsync(blSplitList, operatorCd, originalBl.BlId);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask ValidateBlSplitListAsync(List<MstBl> blSplitList, MstBl currentMstBl)
        {
            if (currentMstBl.PortScheduleId is not int portscheduleId)
                return;

            var bls = await _mstBlQueryService.FetchByPortScheduleIdAsync(portscheduleId);
            if (bls.Any(x => blSplitList.Any(y => y.BlId == x.BlId)))
            {
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            }
        }

        private async ValueTask<(bool sameItemExists, MstBl? currentMstBl)> TryFetchMstBlAsync(int blId)
        {
            var targetMstBl = await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .SingleOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId);

            return (targetMstBl is not null, targetMstBl);
        }

        private async ValueTask SaveMstBlAndMstBlMstContainerAsync(MstBl currentMstBl, List<MstBl> blSplitList, string operatorCd)
        {
            await DeleteBlAsync(currentMstBl, operatorCd);
            await CreateBlAsync(currentMstBl, blSplitList, operatorCd);
        }

        private async ValueTask DeleteBlAsync(MstBl currentMstBl, string operatorCd)
        {
            currentMstBl.DeleteFlg = 1;
            currentMstBl.UpdateDt = DateTime.Now;
            currentMstBl.LastUpdatedByCd = operatorCd;

            await RemoveRelationsOfBlContainerAsync(currentMstBl);
        }

        private async ValueTask RemoveRelationsOfBlContainerAsync(MstBl currentMstBl)
        {
            var removedBlContainers = currentMstBl.Containers
                .Where(x => _containerList.Has(x))
                .ToList();

            foreach (var removedBlContainer in removedBlContainers)
                currentMstBl.Containers.Remove(removedBlContainer);

            _context.Update(currentMstBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateBlAsync(MstBl originalBl, List<MstBl> blSplitList, string operatorCd)
        {
            _savedNewBlList = new();
            _context = await _factory.CreateDbContextAsync();

            foreach (var blSplitItem in blSplitList)
            {
                var newMstBl = new MstBl()
                {
                    BlNo = blSplitItem.BlNo,
                    PortScheduleId = originalBl.PortScheduleId,
                    OperatorCd = originalBl.OperatorCd,
                    OperatorNmJpn = originalBl.OperatorNmJpn,
                    ShippingCd = originalBl.ShippingCd,
                    ShippingNmJpn = originalBl.ShippingNmJpn,
                    ShippingNmEng = originalBl.ShippingNmEng,
                    VesselCd = originalBl.VesselCd,
                    VesselNmJpn = originalBl.VesselNmJpn,
                    VesselNmEng = originalBl.VesselNmEng,
                    VoyageNo = originalBl.VoyageNo,
                    BlType = originalBl.BlType,
                    ReceiveType = originalBl.ReceiveType,
                    DeliveryType = originalBl.DeliveryType,
                    Por = originalBl.Por,
                    Pot = originalBl.Pot,
                    Pol = originalBl.Pol,
                    Pod = originalBl.Pod,
                    FinalDestinationCd = originalBl.FinalDestinationCd,
                    ShipperNm = originalBl.ShipperNm,
                    ShipperAddr = originalBl.ShipperAddr,
                    ConsigneeNm = originalBl.ConsigneeNm,
                    ConsigneeAddr = originalBl.ConsigneeAddr,
                    NotifyPartyNm = originalBl.NotifyPartyNm,
                    NotifyPartyAddr = originalBl.NotifyPartyAddr,
                    Marks = originalBl.Marks,
                    CommodityNmJpn = originalBl.CommodityNmJpn,
                    CommodityNmEng = originalBl.CommodityNmEng,
                    DangerImdg1 = originalBl.DangerImdg1,
                    DangerImdg2 = originalBl.DangerImdg2,
                    DangerImdg3 = originalBl.DangerImdg3,
                    DangerImdg4 = originalBl.DangerImdg4,
                    DangerImdg5 = originalBl.DangerImdg5,
                    DangerUn1 = originalBl.DangerUn1,
                    DangerUn2 = originalBl.DangerUn2,
                    DangerUn3 = originalBl.DangerUn3,
                    DangerUn4 = originalBl.DangerUn4,
                    DangerUn5 = originalBl.DangerUn5,
                    HsCd = originalBl.HsCd,
                    Quantity = blSplitItem.Quantity,
                    PackageCd = blSplitItem.PackageCd,
                    CargoWeight = blSplitItem.CargoWeight,
                    Measurement = blSplitItem.Measurement,
                    SetTemperature = originalBl.SetTemperature,
                    TemperatureUnit = originalBl.TemperatureUnit,
                    VentilatorOpeningDiv = originalBl.VentilatorOpeningDiv,
                    VentOpenRate = originalBl.VentOpenRate,
                    AmountOfVentilation = originalBl.AmountOfVentilation,
                    VentilationVolumeUnit = originalBl.VentilationVolumeUnit,
                    DsServiceCd = originalBl.DsServiceCd,
                    LdServiceCd = originalBl.LdServiceCd,
                    ForwarderCd = originalBl.ForwarderCd,
                    ForwarderNm = originalBl.ForwarderNm,
                    ForwarderAddress = originalBl.ForwarderAddress,
                    FreightformCd = originalBl.FreightformCd,
                    DsService = originalBl.DsService,
                    GrossWeight = originalBl.GrossWeight,
                    PermissionInYard = originalBl.PermissionInYard,
                    CoastalTransportFlg = originalBl.CoastalTransportFlg,
                    SpecialRemarksCd = originalBl.SpecialRemarksCd,
                    Remarks = originalBl.Remarks,
                    RemarksAdd = originalBl.RemarksAdd,
                    SpecialDetensionFreetimeDays = originalBl.SpecialDetensionFreetimeDays,
                    SpecialDemurrageFreetimeDays = originalBl.SpecialDemurrageFreetimeDays,
                    MarkNo = originalBl.MarkNo,
                    TempDsReasonCd = originalBl.TempDsReasonCd,
                    TransportCd = originalBl.TransportCd,
                    TransportFrom = originalBl.TransportFrom,
                    TransportTo = originalBl.TransportTo,
                    PlaceOfArrivalCd = originalBl.PlaceOfArrivalCd,
                    PlaceOfArrivalNm = originalBl.PlaceOfArrivalNm,
                    ReturnPlaceCd = originalBl.ReturnPlaceCd,
                    OtherLawCd1 = originalBl.OtherLawCd1,
                    OtherLawCd2 = originalBl.OtherLawCd2,
                    OtherLawCd3 = originalBl.OtherLawCd3,
                    OtherLawCd4 = originalBl.OtherLawCd4,
                    OtherLawCd5 = originalBl.OtherLawCd5,
                    Article = originalBl.Article,
                    DeleteFlg = 0,
                    LastUpdatedByCd = operatorCd,
                    CreateDt = DateTime.Now,
                    SecondVesselCd = originalBl.SecondVesselCd,
                    SecondVoyageNo = originalBl.SecondVoyageNo,
                    TempDsFrom = originalBl.TempDsFrom,
                    TempDsTo = originalBl.TempDsTo,
                    CargoWeightUnit = originalBl.CargoWeightUnit,
                    FinalDestinationNm = originalBl.FinalDestinationNm,
                    GrossWeightUnit = originalBl.GrossWeightUnit,
                    MeasurementUnit = blSplitItem.MeasurementUnit,
                    NotifyParty1Addr = originalBl.NotifyParty1Addr,
                    NotifyParty1Nm = originalBl.NotifyParty1Nm,
                    TempDsFlg = originalBl.TempDsFlg,
                    TempDsPeriod = originalBl.TempDsPeriod,
                    OriginalVoyNo = originalBl.OriginalVoyNo,
                    NaccsOpCd = originalBl.NaccsOpCd,
                    OriginalBlId = originalBl.BlId,
                };

                await AddRelationsOfContainerAsync(newMstBl, blSplitItem);
                _savedNewBlList.Add(newMstBl);
            }
        }

        private async ValueTask AddRelationsOfContainerAsync(MstBl newMstBl, MstBl blSplitItem)
        {
            var newBlContainers = _containerList
             .Where(x => blSplitItem.Containers.Has(x))
             .ToList();

            newMstBl.Containers.AddRange(newBlContainers);
            _context.Update(newMstBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstPermissionAsync(List<MstBl> blSplitList, string operatorCd, int originalBlId)
        {
            var newMstBlList = await NewMstBlList();

            var mstPermisionList = await FetchMstPermissionAsync(originalBlId);
            if (mstPermisionList.Count == 0)
                return;

            await DeletePermissionAsync(mstPermisionList, operatorCd);
            await CreatePermissionAsync(mstPermisionList, newMstBlList, operatorCd);
        }

        private async ValueTask<List<MstBl>> NewMstBlList()
        {
            var blIdList = _savedNewBlList.Select(x => x.BlId).ToList();

            return await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && blIdList.Contains(mstBl.BlId))
                .ToListAsync();
        }

        private async ValueTask<List<MstPermission>> FetchMstPermissionAsync(int originalBlId)
        {
            return await _context.MstPermissions
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BlId == originalBlId)
                .ToListAsync();
        }

        private async ValueTask DeletePermissionAsync(List<MstPermission> currentPermissionList, string operatorCd)
        {
            foreach (var currentPermission in currentPermissionList)
            {
                currentPermission.DeleteFlg = 1;
                currentPermission.UpdateDt = DateTime.Now;
                currentPermission.LastUpdatedByCd = operatorCd;

                _context.Entry(currentPermission).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async Task CreatePermissionAsync(List<MstPermission> currentPermissionList, List<MstBl> mstBlList, string operatorCd)
        {
            foreach (var blItem in mstBlList)
            {
                foreach (var containerItem in blItem.Containers)
                {
                    var currentPermission = currentPermissionList.Where(x => x.ContainerInfoId == containerItem.ContainerInfoId).Single();

                    var mstPermission = new MstPermission()
                    {
                        PortScheduleId = currentPermission.PortScheduleId,
                        ContainerInfoId = containerItem.ContainerInfoId,
                        ContainerNo = containerItem.ContainerNo,
                        BlId = blItem.BlId,
                        BlNo = blItem.BlNo,
                        BookingId = currentPermission.BookingId,
                        BookingNo = currentPermission.BookingNo,
                        ImpOrExp = currentPermission.ImpOrExp,
                        EpPermitFlg = currentPermission.EpPermitFlg,
                        PermitTariffNm = currentPermission.PermitTariffNm,
                        PermitDate = currentPermission.PermitDate,
                        PermitNo = currentPermission.PermitNo,
                        ExportDeclarationNumber = currentPermission.ExportDeclarationNumber,
                        ReExportPeriodFrom = currentPermission.ReExportPeriodFrom,
                        ReExportPeriodTo = currentPermission.ReExportPeriodTo,
                        DeliveryDate = currentPermission.DeliveryDate,
                        ApplicationDate = currentPermission.ApplicationDate,
                        VanCount = currentPermission.VanCount,
                        VanWeight = currentPermission.VanWeight,
                        VanCapacity = currentPermission.VanCapacity,
                        AclCount = currentPermission.AclCount,
                        AclWeight = currentPermission.AclWeight,
                        AclCapacity = currentPermission.AclCapacity,
                        GateOutWhetherFlg = currentPermission.GateOutWhetherFlg,
                        DoPermitFlg = currentPermission.DoPermitFlg,
                        DoStateFlg = currentPermission.DoStateFlg,
                        DoId = currentPermission.DoId,
                        DoDate = currentPermission.DoDate,
                        IcoltDiv = currentPermission.IcoltDiv,
                        IcoltPermitFlg = currentPermission.IcoltPermitFlg,
                        IcoltStateFlg = currentPermission.IcoltStateFlg,
                        IcoltPermissionNo = currentPermission.IcoltPermissionNo,
                        IcoltPermissionDate = currentPermission.IcoltPermissionDate,
                        IcoltPeriodFrom = currentPermission.IcoltPeriodFrom,
                        IcoltPeriodTo = currentPermission.IcoltPeriodTo,
                        OltCombinedStateFlg = currentPermission.OltCombinedStateFlg,
                        OltCombinedPermissionNo = currentPermission.OltCombinedPermissionNo,
                        OltCombinedPermissionDate = currentPermission.OltCombinedPermissionDate,
                        InspectionReturnStateFlg = currentPermission.InspectionReturnStateFlg,
                        FreetimeStateFlg = currentPermission.FreetimeStateFlg,
                        FreetimeFrom = currentPermission.FreetimeFrom,
                        FreetimeTo = currentPermission.FreetimeTo,
                        FreetimePeriod = currentPermission.FreetimePeriod,
                        InspectionFeeStateFlg = currentPermission.InspectionFeeStateFlg,
                        GateOutForbidFlg = currentPermission.GateOutForbidFlg,
                        GateOutFeeStateFlg = currentPermission.GateOutFeeStateFlg,
                        ForcedOutStateFlg = currentPermission.ForcedOutStateFlg,
                        DocVerificationFlg = currentPermission.DocVerificationFlg,
                        ManagementFlg = currentPermission.ManagementFlg,
                        DsListDate = currentPermission.DsListDate,
                        DsListNo = currentPermission.DsListNo,
                        LdListDate = currentPermission.LdListDate,
                        LdListNo = currentPermission.LdListNo,
                        PickDt = currentPermission.PickDt,
                        ReceptionDt = currentPermission.ReceptionDt,
                        WorkDate = currentPermission.WorkDate,
                        WorkFinishDate = currentPermission.WorkFinishDate,
                        GateOutPlanDate = currentPermission.GateOutPlanDate,
                        GateOutDate = currentPermission.GateOutDate,
                        EmplacementEntryDate = currentPermission.EmplacementEntryDate,
                        GateInPlanDate = currentPermission.GateInPlanDate,
                        GateInDate = currentPermission.GateInDate,
                        EmptyGateInFlg = currentPermission.EmptyGateInFlg,
                        DemurrageFrom = currentPermission.DemurrageFrom,
                        DemurrageTo = currentPermission.DemurrageTo,
                        DemurrageRecycleFlg = currentPermission.DemurrageRecycleFlg,
                        DemurrageDt = currentPermission.DemurrageDt,
                        PickupPlaceCd = currentPermission.PickupPlaceCd,
                        TakeoffacceptanceNo = currentPermission.TakeoffacceptanceNo,
                        DeleteFlg = 0,
                        ForwardingId = currentPermission.ForwardingId,
                        ForwardingNo = currentPermission.ForwardingNo,
                        LastUpdatedByCd = operatorCd,
                        CreateDt = DateTime.Now,
                        OriginalOrderNo = currentPermission.OriginalOrderNo,
                    };
                    _context.Entry(mstPermission).State = EntityState.Added;
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
