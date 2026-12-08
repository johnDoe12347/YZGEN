using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS007;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class BlCombineTransactionService : IBlCombineTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private DateTime? _updateDtNow;
        private MstBl _savedCombineBl = new();
        private List<int> _beforeBlIds = new();
        private List<MstContainer> _beforeBlContainers = new();

        public BlCombineTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask RegisterCombinedBlAsync(List<BlDataForGridView> blInfoList, BlDataForGridView combinedBl, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            List<int> containerInfoIdList = new List<int>();
            _updateDtNow = DateTime.Now;

            foreach (var blInfo in blInfoList)
            {
                var oldBlInfo = await FetchBlInfoByBlIdOperatorCdAndUpdateDtAsync(blInfo.BlId, operatorCd, blInfo.UpdateDt);
                if (oldBlInfo != null)
                {
                    oldBlInfo.UpdateDt = DateTime.Now;
                    oldBlInfo.LastUpdatedByCd = combinedBl.LastUpdatedByCd;
                    oldBlInfo.DeleteFlg = 1;
                    _context.Entry(oldBlInfo).State = EntityState.Modified;

                    _beforeBlIds.Add(blInfo.BlId);
                    _beforeBlContainers.AddRange(oldBlInfo.Containers);
                }
            }

            await CreateCombinedBlAsync(combinedBl, operatorCd);

            _savedCombineBl = await FetchBlInfoByBlNoAndOperatorCdAsync(combinedBl.BlNo, operatorCd);

            await UpdateMstPermissionAsync();

            await _context.SaveChangesAsync();

            await UpdateBlContainerRelationsAsync();
        }

        private async ValueTask UpdateMstPermissionAsync()
        {
            foreach (var blIdBeforeCombine in _beforeBlIds)
            {
                var permission = await FetchPermissionByBlIdAsync(blIdBeforeCombine);
                if (permission is null) continue;

                permission.BlId = _savedCombineBl.BlId;
                permission.BlNo = _savedCombineBl.BlNo;
                permission.LastUpdatedByCd = _savedCombineBl.LastUpdatedByCd;
                permission.UpdateDt = _updateDtNow;

                _context.Entry(permission).State = EntityState.Modified;
            }
        }

        private async ValueTask CreateCombinedBlAsync(BlDataForGridView combinedBl, string operatorCd)
        {
            var query = await FetchBlInfoByBlIdAndOperatorCdAsync(combinedBl.BlId, operatorCd);
            if (query is null) return;

            var blToSave = new MstBl()
            {
                BlNo = combinedBl.BlNo,
                PortScheduleId = query.PortScheduleId,
                OperatorCd = query.OperatorCd,
                OperatorNmJpn = query.OperatorNmJpn,
                ShippingCd = query.ShippingCd,
                ShippingNmJpn = query.ShippingNmJpn,
                VesselCd = query.VesselCd,
                VesselNmJpn = query.VesselNmJpn,
                VoyageNo = query.VoyageNo,
                Por = query.Por,
                Pot = query.Pot,
                Pol = query.Pol,
                Pod = query.Pod,
                FinalDestinationCd = query.FinalDestinationCd,
                ShipperNm = query.ShipperNm,
                ShipperAddr = query.ShipperAddr,
                ConsigneeNm = query.ConsigneeNm,
                ConsigneeAddr = query.ConsigneeAddr,
                NotifyPartyNm = query.NotifyPartyNm,
                NotifyPartyAddr = query.NotifyPartyAddr,
                Marks = query.Marks,
                CommodityNmJpn = query.CommodityNmJpn,
                HsCd = query.HsCd,
                Quantity = combinedBl.Quantity,
                PackageCd = combinedBl.PackageCd,
                CargoWeight = combinedBl.CargoWeight,
                Measurement = combinedBl.Measurement,
                DsServiceCd = query.DsServiceCd,
                LdServiceCd = query.LdServiceCd,
                ForwarderNm = query.ForwarderNm,
                ForwarderAddress = query.ForwarderAddress,
                FreightformCd = query.FreightformCd,
                DsService = query.DsService,
                GrossWeight = query.GrossWeight,
                SpecialRemarksCd = query.SpecialRemarksCd,
                Remarks = query.Remarks,
                MarkNo = query.MarkNo,
                TempDsReasonCd = query.TempDsReasonCd,
                TempDsFrom = query.TempDsFrom,
                TempDsTo = query.TempDsTo,
                TransportCd = query.TransportCd,
                TransportFrom = query.TransportFrom,
                TransportTo = query.TransportTo,
                PlaceOfArrivalCd = query.PlaceOfArrivalCd,
                PlaceOfArrivalNm = query.PlaceOfArrivalNm,
                OtherLawCd1 = query.OtherLawCd1,
                OtherLawCd2 = query.OtherLawCd2,
                OtherLawCd3 = query.OtherLawCd3,
                OtherLawCd4 = query.OtherLawCd4,
                OtherLawCd5 = query.OtherLawCd5,
                Article = query.Article,
                DeleteFlg = 0,
                LastUpdatedByCd = combinedBl.LastUpdatedByCd,
                CreateDt = _updateDtNow,
                UpdateDt = _updateDtNow
            };

            _context.Entry(blToSave).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }


        private async ValueTask UpdateBlContainerRelationsAsync()
        {
            await AddRelationsOfNewBlContainerAsync();
            await RemoveRelationsOfUnsavedExistingBlContainerAsync();
        }

        private async ValueTask AddRelationsOfNewBlContainerAsync()
        {
            _savedCombineBl.Containers.AddRange(_beforeBlContainers);
            _context.Update(_savedCombineBl);
            await _context.SaveChangesAsync();
        }

        private async ValueTask RemoveRelationsOfUnsavedExistingBlContainerAsync()
        {
            foreach (var beforeBlContainer in _beforeBlContainers)
            {
                foreach (var beforeBlId in _beforeBlIds)
                {
                    var removeBl = beforeBlContainer.Bls.SingleOrDefault(b => b.BlId == beforeBlId);

                    if (removeBl is not null)
                        beforeBlContainer.Bls.Remove(removeBl);
                }
                _context.Update(beforeBlContainer);
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstBl?> FetchBlInfoByBlIdOperatorCdAndUpdateDtAsync(int blId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstBls
                .Include(mstBl => mstBl.Containers)
                .SingleOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd
                    && mstBl.UpdateDt == updateDt);
        }

        private async ValueTask<MstBl> FetchBlInfoByBlIdAndOperatorCdAsync(int blId, string operatorCd)
        {
            return await _context.MstBls
                .SingleOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd);
        }

        private async ValueTask<MstBl> FetchBlInfoByBlNoAndOperatorCdAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .SingleAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlNo == blNo
                    && mstBl.OperatorCd == operatorCd);
        }

        private async ValueTask<MstPermission?> FetchPermissionByBlIdAsync(int blId)
        {
            return await _context.MstPermissions
                .SingleOrDefaultAsync(mstPermission =>
                    mstPermission.DeleteFlg == 0
                    && mstPermission.BlId == blId);
        }
    }
}
