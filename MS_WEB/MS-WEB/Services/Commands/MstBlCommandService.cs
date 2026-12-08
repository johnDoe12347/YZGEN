using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstBlCommandService : IMstBlCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MstBlCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstBl bl)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetBlAsync(bl);
            if (result.sameDataExists)
                await UpdateAsync(result.currentBl, bl);
            else
                await CreateAsync(bl);
        }

        public async ValueTask DeleteAsync(List<MstBl> blList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var bl in blList)
            {
                await DeleteAsync(bl);
            }
        }

        public async ValueTask DeleteAsync(MstBl bl)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetBlAsync(bl);
            if (!result.sameDataExists)
                return;

            var deletedBl = result.currentBl;
            deletedBl.DeleteFlg = 1;
            _context.Entry(deletedBl).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MstBl bl)
        {
            bl.DeleteFlg = 0;
            bl.CreateDt = DateTime.Now;
            bl.UpdateDt = DateTime.Now;

            _context.Entry(bl).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstBl currentBl, MstBl editedBl)
        {
            //TODO:
            //currentBl.LastUpdatedByCd = this.LoginId; 
            currentBl.BlNo = editedBl.BlNo;
            currentBl.PortScheduleId = editedBl.PortScheduleId;
            currentBl.OperatorCd = editedBl.OperatorCd;
            currentBl.OperatorNmJpn = editedBl.OperatorNmJpn;
            currentBl.ShippingCd = editedBl.ShippingCd;
            currentBl.ShippingNmJpn = editedBl.ShippingNmJpn;
            currentBl.VesselCd = editedBl.VesselCd;
            currentBl.VesselNmJpn = editedBl.VesselNmJpn;
            currentBl.VoyageNo = editedBl.VoyageNo;
            currentBl.Por = editedBl.Por;
            currentBl.Pot = editedBl.Pot;
            currentBl.Pol = editedBl.Pol;
            currentBl.Pod = editedBl.Pod;
            currentBl.FinalDestinationCd = editedBl.FinalDestinationCd;
            currentBl.ShipperNm = editedBl.ShipperNm;
            currentBl.ShipperAddr = editedBl.ShipperAddr;
            currentBl.ConsigneeNm = editedBl.ConsigneeNm;
            currentBl.ConsigneeAddr = editedBl.ConsigneeAddr;
            currentBl.NotifyPartyNm = editedBl.NotifyPartyNm;
            currentBl.NotifyPartyAddr = editedBl.NotifyPartyAddr;
            currentBl.MarkNo = editedBl.MarkNo;
            currentBl.CommodityNmJpn = editedBl.CommodityNmJpn;
            currentBl.HsCd = editedBl.HsCd;
            currentBl.Quantity = editedBl.Quantity;
            currentBl.PackageCd = editedBl.PackageCd;
            currentBl.Measurement = editedBl.Measurement;
            currentBl.DsServiceCd = editedBl.DsServiceCd;
            currentBl.LdServiceCd = editedBl.LdServiceCd;
            currentBl.ForwarderNm = editedBl.ForwarderNm;
            currentBl.ForwarderAddress = editedBl.ForwarderAddress;
            currentBl.FreightformCd = editedBl.FreightformCd;
            currentBl.CargoWeight = editedBl.CargoWeight;
            currentBl.CoastalTransportFlg = editedBl.CoastalTransportFlg;
            currentBl.Remarks = editedBl.Remarks;
            currentBl.TempDsReasonCd = editedBl.TempDsReasonCd;
            currentBl.TempDsFrom = editedBl.TempDsFrom;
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
            currentBl.UpdateDt = DateTime.Now;

            _context.Entry(currentBl).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstBl? currentBl)> TryGetBlAsync(MstBl bl)
        {
            var targetBl = await _context.MstBls.FindAsync(bl.BlId);
            return (targetBl is not null, targetBl);
        }

        public async ValueTask UpdateFreeTimeAsync(List<MstBl> blList)
        {
            _context = await _factory.CreateDbContextAsync();

            var updateTime = DateTime.Now;

            foreach (var bl in blList)
            {
                var result = await TryGetBlAsync(bl);

                if (!result.sameDataExists)
                    return;

                var blToUpdate = result.currentBl;

                blToUpdate.SpecialDemurrageFreetimeDays = bl.SpecialDemurrageFreetimeDays;
                blToUpdate.UpdateDt = updateTime;
                blToUpdate.LastUpdatedByCd = bl.LastUpdatedByCd;

                _context.Entry(blToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        public async ValueTask UpdateIsPlanedInspectionList(List<MstBl> isPlanedInspectionList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var item in isPlanedInspectionList)
            {
                var result = await TryGetBlAsync(item);
                if (result.sameDataExists)
                    await UpdateIsPlanedInspectionAsync(result.currentBl, item);
            }
        }

        private async ValueTask UpdateIsPlanedInspectionAsync(MstBl? currentBl, MstBl item)
        {
            currentBl.IsPlanedInspection = item.IsPlanedInspection;
            currentBl.UpdateDt = DateTime.Now;
            currentBl.DeleteFlg = 0;
            currentBl.LastUpdatedByCd = item.LastUpdatedByCd;

            _context.Entry(currentBl).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
