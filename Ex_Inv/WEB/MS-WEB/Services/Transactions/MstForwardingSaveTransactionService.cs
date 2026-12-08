using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS036;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;

namespace MS_WEB.Services.Transactions
{
    public class MstForwardingSaveTransactionService : IMstForwardingSaveTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private DateTime _now;

        public MstForwardingSaveTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(ForwardingForView editedForwarding, List<ContainerInformation> containerInfoList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            _now = DateTime.Now;

            if (await IsUsingForwardingNoAsync(editedForwarding.ForwardingNo))
                throw new InvalidOperationException("既に存在する回送番号のため、保存できません。");

            var msmOperator = await FetchByOperatorCdAsync(operatorCd);

            var mstForwarding = new MstForwarding()
            {
                ForwardingNo = editedForwarding.ForwardingNo,
                OperatorCd = operatorCd,
                OperatorNmJpn = msmOperator?.OperatorNmJpn,
                ShippingCd = editedForwarding.ShippingCd,
                ShippingNmJpn = editedForwarding.ShippingNmJpn,
                VesselCd = editedForwarding.ForwardingDiv == 1 ? editedForwarding.VesselCd : null,
                VesselNmJpn = editedForwarding.ForwardingDiv == 1 ? editedForwarding.VesselNmJpn : null,
                VoyageNo = editedForwarding.ForwardingDiv == 1 ? editedForwarding.VoyageNo : null,
                ForwardingDiv = editedForwarding.ForwardingDiv,
                ForwardingFrom = editedForwarding.ForwardingDiv == 1 ? editedForwarding.ForwardingFrom : null,
                ForwardingTo = editedForwarding.ForwardingDiv == 2 ? editedForwarding.ForwardingTo : null,
                ForwardingDate = editedForwarding.ForwardingDate,
                Remarks = editedForwarding.Remarks,
                DeleteFlg = 0,
                //LastUpdatedByCd = this.LoginId,
                CreateDt = _now,
                UpdateDt = _now
            };

            _context.Entry(mstForwarding).State = EntityState.Added;
            await _context.SaveChangesAsync();

            await SaveContainerInformationAsync(containerInfoList, editedForwarding, mstForwarding);
        }

        private async ValueTask<bool> IsUsingForwardingNoAsync(string forwardingNo)
        {
            return await _context.MstForwardings
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingNo == forwardingNo);
        }

        private async ValueTask<MsmOperator?> FetchByOperatorCdAsync(string operatorCd)
        {
            return await _context.MsmOperators
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask SaveContainerInformationAsync(List<ContainerInformation> containerInfoList, ForwardingForView editedForwarding, MstForwarding mstForwarding)
        {
            foreach (var containerInfo in containerInfoList)
            {
                var containerNo = !string.IsNullOrWhiteSpace(containerInfo.ContainerNo) ? containerInfo.ContainerNo : null;
                var cntrHeight = await GetContainerHeight(containerInfo.ContainerType);

                if (!string.IsNullOrWhiteSpace(containerNo))
                {
                    if (!await IsUsingSameContainerNoAsync(containerNo))
                    {
                        var cntrWeight = await GetTareAndMaxGrossWeightt(containerInfo.ContainerSize, containerInfo.ContainerType, cntrHeight);

                        var msmContainers = new MsmContainer()
                        {
                            ContainerNo = containerInfo.ContainerNo,
                            ContainerSizeCd = containerInfo.ContainerSize,
                            ContainerTypeCd = containerInfo.ContainerType,
                            ContainerHeightCd = cntrHeight,
                            TareWeight = cntrWeight.TareWeight,
                            MaxGrossWeight = cntrWeight.MaxGrossWeight,
                            DeleteFlg = 0,
                            //LastUpdatedByCd = LoginId,
                            CreateDt = _now
                        };
                        _context.Entry(msmContainers).State = EntityState.Added;
                    }

                    var vyContainer = await FetchByContainerNoAndManagementFlgAsync(containerNo);

                    if (vyContainer != null)
                    {
                        vyContainer.InventoryStatus = InventoryStatus.VanPositioningGateOutEndOfManage.Code;
                        vyContainer.UpdateDt = _now;
                        _context.Entry(vyContainer).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                }

                var container = new MstContainer();

                container.ContainerNo = containerNo;
                container.ContainerSize = containerInfo.ContainerSize;
                container.ContainerType = containerInfo.ContainerType;
                container.ContainerHeight = cntrHeight;
                container.ForwardingId = mstForwarding.ForwardingId;
                container.ImpOrExp = 2;
                container.VoyageNo = editedForwarding.VoyageNo;
                container.ShippingCd = editedForwarding.ShippingCd;
                container.ShippingNmJpn = editedForwarding.ShippingNmJpn;
                container.VesselCd = editedForwarding.VesselCd;
                container.VesselNmJpn = editedForwarding.VesselNmJpn;
                container.FreightformCd = "E";
                container.RankCd = containerInfo.RankCd;
                container.VanFlg = string.IsNullOrWhiteSpace(containerNo) ? 0 : 1;
                if (mstForwarding.ForwardingDiv == 2)
                {
                    container.InventoryStatus = InventoryStatus.VanpoolStockContainer.Code;
                }
                else
                {
                    container.InventoryStatus = InventoryStatus.VanPositioningGateOut.Code;
                }
                container.DeleteFlg = 0;
                //LastUpdatedByCd = LoginId,
                container.CreateDt = _now;

                _context.Entry(container).State = EntityState.Added;
                await _context.SaveChangesAsync();

                var permission = new MstPermission();
                permission.ContainerInfoId = container.ContainerInfoId;
                permission.ContainerNo = containerNo;
                permission.ImpOrExp = 2;
                permission.GateOutPlanDate = mstForwarding.ForwardingDiv == 2 ? mstForwarding.ForwardingDate : null;
                permission.GateInPlanDate = mstForwarding.ForwardingDiv == 1 ? mstForwarding.ForwardingDate : null;
                permission.ForwardingId = mstForwarding.ForwardingId;
                permission.ForwardingNo = mstForwarding.ForwardingNo;
                permission.DeleteFlg = 0;
                //permission.LastUpdatedByCd = LoginId;
                permission.CreateDt = _now;

                _context.Entry(permission).State = EntityState.Added;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<MstContainer?> FetchByContainerNoAndManagementFlgAsync(string containerNo)
        {
            return await _context.MstContainers
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && x.ManagementFlg != 1);
        }

        private async ValueTask<bool> IsUsingSameContainerNoAsync(string containerNo)
        {
            return await _context.MsmContainers
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo);
        }

        private async ValueTask<string?> GetContainerHeight(string containerTypeCd)
        {
            if (string.IsNullOrEmpty(containerTypeCd))
                return "";

            var containerTypeDiv = "MS0062";

            var common = await _context.MsmCommons
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.CommonDiv == containerTypeDiv
                    && x.CommonCd == containerTypeCd);

            return common != null ? common.Value2 : null;
        }

        private async ValueTask<MsmContainer> GetTareAndMaxGrossWeightt(string containerSizeCd, string containerTypeCd, string containerHeightCd)
        {
            if (string.IsNullOrEmpty(containerSizeCd) || string.IsNullOrEmpty(containerTypeCd) || string.IsNullOrEmpty(containerHeightCd))
                return new MsmContainer();

            var commonDiv = "ST";

            var commonChange = await _context.MsmCommonChanges
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.CommonDiv == commonDiv
                    && x.Value1 == containerSizeCd
                    && x.Value2 == containerTypeCd
                    && x.Value3 == containerHeightCd);


            if (commonChange == null)
                return new MsmContainer();

            decimal tmpTare = 0;
            decimal tmpMax = 0;

            if (!decimal.TryParse(commonChange.Value4, out tmpTare))
                return new MsmContainer();

            if (!decimal.TryParse(commonChange.Value5, out tmpMax))
                return new MsmContainer();

            return new MsmContainer()
            {
                ContainerSizeCd = containerSizeCd,
                ContainerTypeCd = containerTypeCd,
                ContainerHeightCd = containerHeightCd,
                TareWeight = tmpTare,
                MaxGrossWeight = tmpMax
            };
        }

        public async ValueTask UpdateAsync(ForwardingForView forwarding, List<ContainerInformation> containerInfoList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            _now = DateTime.Now;

            if (!await IsUsingForwardingNoButNoForwardingIdAsync(forwarding.ForwardingNo, forwarding.ForwardingId))
                throw new InvalidOperationException("既に存在する回送番号のため、保存できません。");

            var msmOperator = await FetchByOperatorCdAsync(operatorCd);
            var mstForwarding = await FetchByForwardingIdAndOperatorCdAsync(forwarding.ForwardingId, operatorCd);

            if (mstForwarding == null)
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

            mstForwarding.ForwardingNo = forwarding.ForwardingNo;
            mstForwarding.OperatorCd = operatorCd;
            mstForwarding.OperatorNmJpn = msmOperator?.OperatorNmJpn;
            mstForwarding.ShippingCd = forwarding.ShippingCd;
            mstForwarding.ShippingNmJpn = forwarding.ShippingNmJpn;
            mstForwarding.VesselCd = forwarding.ForwardingDiv == 1 ? forwarding.VesselCd : null;
            mstForwarding.VesselNmJpn = forwarding.ForwardingDiv == 1 ? forwarding.VesselNmJpn : null;
            mstForwarding.VoyageNo = forwarding.ForwardingDiv == 1 ? forwarding.VoyageNo : null;
            mstForwarding.ForwardingDiv = forwarding.ForwardingDiv;
            mstForwarding.ForwardingFrom = forwarding.ForwardingDiv == 1 ? forwarding.ForwardingFrom : null;
            mstForwarding.ForwardingTo = forwarding.ForwardingDiv == 2 ? forwarding.ForwardingTo : null;
            mstForwarding.ForwardingDate = forwarding.ForwardingDate;
            mstForwarding.Remarks = forwarding.Remarks;
            mstForwarding.UpdateDt = _now;
            //mstForwarding.LastUpdatedByCd = this.LoginId;

            _context.Entry(mstForwarding).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await UpdateContainerInformationAsync(containerInfoList, forwarding, mstForwarding);
        }

        private async ValueTask UpdateContainerInformationAsync(List<ContainerInformation> containerInfoList, ForwardingForView editedForwarding, MstForwarding mstForwarding)
        {
            foreach (var containerInfo in containerInfoList)
            {
                var containerNo = !string.IsNullOrWhiteSpace(containerInfo.ContainerNo) ? containerInfo.ContainerNo : null;
                var cntrHeight = await GetContainerHeight(containerInfo.ContainerType);

                if (!string.IsNullOrWhiteSpace(containerNo))
                {
                    if (!await IsUsingSameContainerNoAsync(containerNo))
                    {
                        var cntrWeight = await GetTareAndMaxGrossWeightt(containerInfo.ContainerSize, containerInfo.ContainerType, cntrHeight);

                        var msmContainers = new MsmContainer()
                        {
                            ContainerNo = containerInfo.ContainerNo,
                            ContainerSizeCd = containerInfo.ContainerSize,
                            ContainerTypeCd = containerInfo.ContainerType,
                            ContainerHeightCd = cntrHeight,
                            TareWeight = cntrWeight.TareWeight,
                            MaxGrossWeight = cntrWeight.MaxGrossWeight,
                            DeleteFlg = 0,
                            //LastUpdatedByCd = LoginId,
                            CreateDt = _now
                        };
                        _context.Entry(msmContainers).State = EntityState.Added;
                    }
                }

                if (containerInfo.ContainerInfoId > 0)
                {
                    var mstContainer = await FetchByContainerInfoIdAndUpdateDtAsync(containerInfo.ContainerInfoId, Convert.ToDateTime(containerInfo.UpdateDt));

                    if (mstContainer == null)
                        throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

                    if(mstContainer.ContainerNo != containerNo)
                    {
                        if (!string.IsNullOrEmpty(mstContainer.ContainerNo))
                        {
                            var outOfManagementContainer = await FetchOutOfManagementByContainerNoAsync(mstContainer.ContainerNo);

                            if(outOfManagementContainer != null)
                            {
                                outOfManagementContainer.InventoryStatus = InventoryStatus.VanPositioningGateOut.Code;

                                _context.Entry(outOfManagementContainer).State = EntityState.Modified;
                                await _context.SaveChangesAsync();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(containerNo))
                        {
                            var container = await FetchNotOutOfManagementByContainerNoAsync(containerNo);

                            if (container != null)
                            {
                                container.InventoryStatus = InventoryStatus.VanPositioningGateOutEndOfManage.Code;

                                _context.Entry(container).State = EntityState.Modified;
                                await _context.SaveChangesAsync();
                            }
                        }
                    }

                    mstContainer.ContainerNo = containerNo;
                    mstContainer.ContainerSize = containerInfo.ContainerSize;
                    mstContainer.ContainerType = containerInfo.ContainerType;
                    mstContainer.ContainerHeight = cntrHeight;
                    mstContainer.VoyageNo = editedForwarding.VoyageNo;
                    mstContainer.ShippingCd = editedForwarding.ShippingCd;
                    mstContainer.ShippingNmJpn = editedForwarding.ShippingNmJpn;
                    mstContainer.VesselCd = editedForwarding.VesselCd;
                    mstContainer.VesselNmJpn = editedForwarding.VesselNmJpn;
                    mstContainer.RankCd = containerInfo.RankCd;
                    mstContainer.VanFlg = string.IsNullOrWhiteSpace(containerNo) ? 0 : 1;
                    mstContainer.DeleteFlg = 0;
                    //mstContainer.LastUpdatedByCd = LoginId;
                    mstContainer.UpdateDt = _now;

                    _context.Entry(mstContainer).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var container = new MstContainer();
                    container.ContainerNo = containerNo;
                    container.ContainerSize = containerInfo.ContainerSize;
                    container.ContainerType = containerInfo.ContainerType;
                    container.ContainerHeight = cntrHeight;
                    container.ForwardingId = mstForwarding.ForwardingId;
                    container.ImpOrExp = 2;
                    container.VoyageNo = editedForwarding.VoyageNo;
                    container.ShippingCd = editedForwarding.ShippingCd;
                    container.ShippingNmJpn = editedForwarding.ShippingNmJpn;
                    container.VesselCd = editedForwarding.VesselCd;
                    container.VesselNmJpn = editedForwarding.VesselNmJpn;
                    container.FreightformCd = "E";
                    container.RankCd = containerInfo.RankCd;
                    container.VanFlg = string.IsNullOrWhiteSpace(containerNo) ? 0 : 1;
                    if (mstForwarding.ForwardingDiv == 2)
                    {
                        container.InventoryStatus = InventoryStatus.VanpoolStockContainer.Code;
                    }
                    else
                    {
                        container.InventoryStatus = InventoryStatus.VanSchedule.Code;
                    }
                    container.DeleteFlg = 0;
                    //container.LastUpdatedByCd = LoginId;
                    container.UpdateDt = _now;
                    container.CreateDt = _now;

                    _context.Entry(container).State = EntityState.Added;
                    await _context.SaveChangesAsync();
                }

                var permission = await FetchByContainerInfoIdAsync(containerInfo.ContainerInfoId);

                if(permission != null)
                {
                    permission.ContainerNo = containerNo;
                    permission.GateOutPlanDate = mstForwarding.ForwardingDiv == 2 ? mstForwarding.ForwardingDate : null;
                    permission.GateInPlanDate = mstForwarding.ForwardingDiv == 1 ? mstForwarding.ForwardingDate : null;
                    permission.ForwardingId = mstForwarding.ForwardingId;
                    permission.ForwardingNo = mstForwarding.ForwardingNo;
                    //permission.LastUpdatedByCd = LoginId;
                    permission.UpdateDt = _now;

                    _context.Entry(permission).State = EntityState.Modified;
                }
                else
                {
                    permission = new MstPermission();
                    permission.ContainerInfoId = containerInfo.ContainerInfoId;
                    permission.ContainerNo = containerNo;
                    permission.ImpOrExp = 2;
                    permission.GateOutPlanDate = mstForwarding.ForwardingDiv == 2 ? mstForwarding.ForwardingDate : null;
                    permission.GateInPlanDate = mstForwarding.ForwardingDiv == 1 ? mstForwarding.ForwardingDate : null;
                    permission.ForwardingId = mstForwarding.ForwardingId;
                    permission.ForwardingNo = mstForwarding.ForwardingNo;
                    permission.DeleteFlg = 0;
                    //permission.LastUpdatedByCd = LoginId;
                    permission.CreateDt = _now;

                    _context.Entry(permission).State = EntityState.Added;
                }

                await _context.SaveChangesAsync();
            }

            var containerToDeleteList = await FetchByForwardingIdAndUpdateDt(mstForwarding.ForwardingId);

            var deleteContainerNoList = new List<string>();

            if(containerToDeleteList.Any())
            {
                foreach (var container in containerToDeleteList)
                {
                    if (!string.IsNullOrEmpty(container.ContainerNo))
                        deleteContainerNoList.Add(container.ContainerNo);
                }

                _context.MstContainers.RemoveRange(containerToDeleteList);
            }

            var permissionToDeleteList = await FetchPermissionByForwardingIdAndUpdateDt(mstForwarding.ForwardingId);

            if(permissionToDeleteList.Any())
            {
                _context.MstPermissions.RemoveRange(permissionToDeleteList);
            }
            
            await _context.SaveChangesAsync();

            foreach(var deleteContainerNo in deleteContainerNoList)
            {
                var outOfManagementContainer = await FetchOutOfManagementByContainerNoAsync(deleteContainerNo);

                if(outOfManagementContainer != null)
                {
                    outOfManagementContainer.InventoryStatus = InventoryStatus.VanSchedule.Code;

                    _context.Entry(outOfManagementContainer).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
            }
        }

        private async ValueTask<List<MstPermission>> FetchPermissionByForwardingIdAndUpdateDt(int forwardingId)
        {
            return await _context.MstPermissions
               .Where(x =>
                   x.DeleteFlg == 0
                   && x.ForwardingId == forwardingId
                   && x.UpdateDt != _now)
               .ToListAsync();
        }

        private async ValueTask<List<MstContainer>> FetchByForwardingIdAndUpdateDt(int forwardingId)
        {
            return await _context.MstContainers
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingId == forwardingId
                    && x.UpdateDt != _now)
                .ToListAsync();
        }

        private async ValueTask<MstPermission?> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
               .FirstOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.ContainerInfoId == containerInfoId);
        }

        private async ValueTask<MstContainer?> FetchOutOfManagementByContainerNoAsync(string containerNo)
        {
            var codeList = InventoryStatus.OutOfManageCodeList();
            return await _context.MstContainers
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && x.ManagementFlg != 1
                    && codeList.Any(code => code == x.InventoryStatus));
        }

        private async ValueTask<MstContainer?> FetchNotOutOfManagementByContainerNoAsync(string containerNo)
        {
            var codeList = InventoryStatus.ManageCodeList();
            return await _context.MstContainers
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerNo == containerNo
                    && x.ManagementFlg != 1
                    && codeList.Any(code => code == x.InventoryStatus));
        }

        private async ValueTask<MstContainer> FetchByContainerInfoIdAndUpdateDtAsync(int containerInfoId, DateTime updateDt)
        {
            return await _context.MstContainers
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId
                    && x.UpdateDt == updateDt);
        }

        private async ValueTask<bool> IsUsingForwardingNoButNoForwardingIdAsync(string forwardingNo, int forwardingId)
        {
            return await _context.MstForwardings
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingNo == forwardingNo
                    && x.ForwardingId == forwardingId);
        }

        private async ValueTask<MstForwarding> FetchByForwardingIdAndOperatorCdAsync(int forwardingId, string operatorCd)
        {
            return await _context.MstForwardings
               .FirstOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.ForwardingId == forwardingId
                   && x.OperatorCd == operatorCd);
        }
    }
}
