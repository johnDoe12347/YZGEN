using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using System.Diagnostics.CodeAnalysis;

namespace MS_WEB.Pages.MS008
{
    public class ImportPermittedBlContainer
    {
        private protected readonly User _user;
        private protected readonly MstBl _bl;
        private protected readonly MstContainer _container;
        private protected readonly MstPermission? _permission;
        private protected readonly MstInspection? _inspection;

        public MstBl RawBl => _bl;
        public MstContainer RawContainer => _container;
        public MstPermission? RawPermission => _permission;
        public MstInspection? RawInspection => _inspection;

        public int? PortScheduleId => _bl.PortScheduleId;
        public string VesselName => _bl.VesselNmJpn ?? "";
        public string VoyageNumber => _bl.VoyageNo ?? "";
        public int BlId => _bl.BlId;
        public string BlNumber => _bl.BlNo ?? "";
        public int ContainerInfoId => _container.ContainerInfoId;
        public string ContainerNumber => _container.ContainerNo ?? "";
        public int BlCount => _container.Bls.Count;
        public string? ContainerSize => _container.ContainerSize;
        public string? ContainerHeight => _container.ContainerHeight;
        public string? FreightformCode => _container.FreightformCd;
        public bool IsSoc { get; set; }
        public string? ContainerType => _container.ContainerType;
        public string? Seal1 => _container.Seal1;
        public string? Seal2 => _container.Seal2;
        public string? Seal3 => _container.Seal3;
        public string? Reseal1 => _container.Reseal1;
        public string? Reseal2 => _container.Reseal2;
        public string? Reseal3 => _container.Reseal3;
        public string? DeliveryNumber { get; set; }
        public string? ListCustomsClearance => _permission?.DsListNo;
        public DateTime? ListCustomsClearanceDate { get; set; }
        public DateTime? FreeTimeTo => _permission?.FreetimeTo;
        public DateTime? DemurrageTo => _permission?.DemurrageTo;
        public DateTime? DemurrageFrom => _permission?.DemurrageFrom;
        public bool IsEditableCollectsDemurrage => _permission?.DemurrageRecycleFlg == 1;
        public int FreeTimeOverDays => Math.Max(0, (DateTime.Today - DisplayFreeTimePeriod)?.Days ?? 0);
        public int DemurragePeriod => Math.Max(0, (DemurrageTo - DemurrageFrom)?.Days ?? 0);
        public DateTime? DisplayFreeTimePeriod { get; set; }
        public bool IsPermittedReception => !string.IsNullOrWhiteSpace(_container.DeliveryNo);
        public string? Address { get; private set; }
        public DateTime? GateOutDate => _permission?.GateOutReceptDate;
        public bool IsCompletedGateOut => _permission?.GateOutDate != null;
        public int InspectionId => _inspection?.InspectionId ?? 0;

        public bool ClaimsPendingGateOut { get; set; }
        public int Quantity { get; set; } = 0;
        public string QuantityUnit { get; set; } = "";
        //public string QuantityUnitName { get; set; } = "";
        public decimal CargoWeight { get; set; } = 0;
        public decimal GrossWeight { get; set; } = 0;
        public decimal Measurement { get; set; } = 0;
        public int? DoStateFlg => _permission?.DoStateFlg;
        public bool IsDoLess { get; set; }
        public bool DorVerified { get; set; }
        public bool IsPermittedDo { get; set; }
        public string? DoIdNumber { get; set; }
        public string? DoUserCode { get; set; }
        public DateTime? DorReceiveDate { get; set; }
        public DateTime? DoPermitDate { get; set; }
        public int? IcoltDiv { get; private set; }
        public string? IcPermissionNumber { get; set; }
        public string? OltPermissionNumber { get; set; }
        public DateTime? IcPermissionDate { get; set; }
        public DateTime? OltPermissionDate { get; set; }
        public DateTime? OltPeriodFrom { get; set; }
        public DateTime? OltPeriodTo { get; set; }
        public string ForwarderCode { get; set; } = "";
        public string ForwarderName { get; set; } = "";
        public string ForwarderAddress { get; set; } = "";
        public string BlRemarks { get; set; } = "";

        public bool IsCompletedCarryingProcedure { get; set; }
        public bool IsForbiddenGateOut { get; set; }
        public DateTime? ClaimsFreeTimeExtension { get; set; }
        public bool CollectsDemurrage { get; set; }
        public string DestinationCode { get; set; } = "";
        public string DestinationName { get; set; } = "";
        public string ReturnPlaceCode { get; set; } = "";
        public string ReturnPlaceName { get; set; } = "";
        public string ContainerRemarks { get; set; } = "";
        public bool ClaimsGateOutPermission { get; set; }
        public bool IsForcedOut => _permission?.ForcedOutStateFlg == 1;

        public bool? IsGateOutFeeStated { get; set; }
        public bool? IsInspectionFeeStated { get; set; }

        public ImportPermittedBlContainer()
        {
            _user = new();
            _bl = new();
            _container = new();
            _permission = new();
        }

        public ImportPermittedBlContainer(User user, MstBl bl, MstContainer container, bool isSoc, MstPermission? permission, MstInspection? inspection = null, string? location = null)
        {
            _user = user;
            _bl = bl;
            _container = container;
            IsSoc = isSoc;
            _permission = permission;
            _inspection = inspection;
            if (_bl is MstBl)
                InitializeBlProperties(_bl);

            if (_container is MstContainer)
                InitializeContainerProperties(_container);

            InitializePermissionProperties(_permission);

            Address = IsCompleted() ? "" : location;
        }

        public bool Equals([NotNullWhen(true)] ImportPermittedBlContainer? other)
        {
            if (other is null)
                return false;

            if (BlId != other.BlId)
                return false;

            if (ContainerInfoId != other.ContainerInfoId)
                return false;

            return true;
        }

        public bool IsEditedBlFrom(ImportPermittedBlContainer? other)
        {
            if (!Equals(other))
                return false;

            if (ClaimsPendingGateOut != other.ClaimsPendingGateOut)
                return true;

            if (Quantity != other.Quantity)
                return true;

            if (QuantityUnit != other.QuantityUnit)
                return true;

            if (CargoWeight != other.CargoWeight)
                return true;

            if (GrossWeight != other.GrossWeight)
                return true;

            if (Measurement != other.Measurement)
                return true;

            if (IsDoLess != other.IsDoLess)
                return true;

            if (DorVerified != other.DorVerified)
                return true;

            if (DoIdNumber != other.DoIdNumber)
                return true;

            if (DorReceiveDate != other.DorReceiveDate)
                return true;

            if (IsPermittedDo != other.IsPermittedDo)
                return true;

            if (DoUserCode != other.DoUserCode)
                return true;

            if (DoPermitDate != other.DoPermitDate)
                return true;

            if (IsEditedIcOltFrom(other))
                return true;

            if (ForwarderCode != other.ForwarderCode)
                return true;

            if (ForwarderName != other.ForwarderName)
                return true;

            if (ForwarderAddress != other.ForwarderAddress)
                return true;

            if (BlRemarks != other.BlRemarks)
                return true;

            return false;
        }

        public bool IsEditedIcOltFrom(ImportPermittedBlContainer other)
        {
            if (IcoltDiv != other.IcoltDiv)
            {
                return true;
            }
            else if (IsImportForConsumption())
            {
                if (IcPermissionNumber != other.IcPermissionNumber)
                    return true;

                if (IcPermissionDate != other.IcPermissionDate)
                    return true;

                if (OltPeriodFrom != other.OltPeriodFrom)
                    return true;

                if (OltPeriodTo != other.OltPeriodTo)
                    return true;
            }
            else if (IsOverLandTransport())
            {
                if (OltPermissionNumber != other.OltPermissionNumber)
                    return true;

                if (OltPermissionDate != other.OltPermissionDate)
                    return true;

                if (OltPeriodFrom != other.OltPeriodFrom)
                    return true;

                if (OltPeriodTo != other.OltPeriodTo)
                    return true;
            }

            return false;
        }
        public bool IsEditedContainerFrom(ImportPermittedBlContainer? other)
        {
            if (!Equals(other))
                return false;

            if (DeliveryNumber != other.DeliveryNumber)
                return true;

            if (IsForbiddenGateOut != other.IsForbiddenGateOut)
                return true;

            if (ClaimsFreeTimeExtension != other.ClaimsFreeTimeExtension)
                return true;

            if (CollectsDemurrage != other.CollectsDemurrage)
                return true;

            if (DestinationCode != other.DestinationCode)
                return true;

            if (DestinationName != other.DestinationName)
                return true;

            if (ReturnPlaceCode != other.ReturnPlaceCode)
                return true;

            if (ReturnPlaceName != other.ReturnPlaceName)
                return true;

            if (ContainerRemarks != other.ContainerRemarks)
                return true;

            return false;
        }


        public ImportPermittedBlContainer Copy() => new(_user, _bl, _container, IsSoc, _permission, _inspection, Address);

        private void InitializeBlProperties(MstBl bl)
        {
            Quantity = bl.Quantity ?? 0;
            QuantityUnit = bl.PackageCd ?? "";
            CargoWeight = bl.CargoWeight ?? 0;
            GrossWeight = bl.GrossWeight ?? 0;
            Measurement = bl.Measurement ?? 0;
            ForwarderCode = bl.ForwarderCd ?? "";
            ForwarderName = bl.ForwarderNm ?? "";
            ForwarderAddress = bl.ForwarderAddress ?? "";
            BlRemarks = bl.Remarks ?? "";
        }

        private void InitializeContainerProperties(MstContainer container)
        {
            DeliveryNumber = container.DeliveryNo ?? "";
            DestinationCode = container.PlaceOfArrivalCd ?? "";
            DestinationName = container.PlaceOfArrivalNm ?? "";
            ReturnPlaceCode = container.ReturnPlaceCd ?? "";
            ReturnPlaceName = container.ReturnPreplace ?? "";
            ContainerRemarks = container.Remarks ?? "";
        }

        private void InitializePermissionProperties(MstPermission? permission)
        {
            ClaimsPendingGateOut = permission?.GateOutWhetherFlg == 1;
            //DO_STATE_FLG
            //0：NG
            //1：DO=OK
            //2：DOR(IDなし)
            //3：DOR(IDあり)
            //4：DOR(照合済)
            IsDoLess = permission?.DoStateFlg == 2 || permission?.DoStateFlg == 3 || permission?.DoStateFlg == 4;
            DorVerified = permission?.DoStateFlg == 4;
            DoIdNumber = permission?.DoId;
            DorReceiveDate = permission?.DorDate;
            IsPermittedDo = permission?.DoPermitFlg == 1;
            DoUserCode = permission?.DoSendTo;
            DoPermitDate = permission?.DoDate;
            IsForbiddenGateOut = permission?.GateOutForbidFlg == 1;
            ListCustomsClearanceDate = permission?.DsListDate;
            DisplayFreeTimePeriod = DemurrageTo ?? FreeTimeTo;
            CollectsDemurrage = permission?.DemurrageRecycleFlg == 1;

            IcoltDiv = permission?.IcoltDiv;
            OltPeriodFrom = permission?.IcoltPeriodFrom;
            OltPeriodTo = permission?.IcoltPeriodTo;

            if (IsImportForConsumption())
            {
                IcPermissionNumber = permission?.IcoltPermissionNo;
                IcPermissionDate = permission?.IcoltPermissionDate;
            }

            if (IsOverLandTransport())
            {
                OltPermissionNumber = permission?.IcoltPermissionNo;
                OltPermissionDate = permission?.IcoltPermissionDate;
            }

            IsGateOutFeeStated = permission?.GateOutFeeStateFlg is not null && permission?.GateOutFeeStateFlg != 0;
            IsInspectionFeeStated = permission?.InspectionFeeStateFlg is not null && permission?.InspectionFeeStateFlg != 0;

        }

        public bool IsCompleted() => GateOutDate is not null;
        public bool IsImportForConsumption() => IcoltDiv == 0;
        public bool IsOverLandTransport() => IcoltDiv == 1;
        public bool IsValidDo => _permission?.DoPermitFlg == 1;
        public bool IsValidDor => (_permission?.DoStateFlg == 2 || _permission?.DoStateFlg == 4) && DorReceiveDate is not null;
        public bool IsValidIc => IsImportForConsumption() && !string.IsNullOrWhiteSpace(IcPermissionNumber);
        public bool IsValidOlt => IsOverLandTransport() && !string.IsNullOrWhiteSpace(OltPermissionNumber) && OltPeriodFrom <= DateTime.Today && DateTime.Today <= OltPeriodTo;
        public void SetImportForConsumption() => IcoltDiv = 0;
        public void SetOverLandTransport() => IcoltDiv = 1;

        public MstBl ConvertToMstBl()
        {
            MstBl bl = new();
            bl.BlId = _bl.BlId;
            bl.PortScheduleId = _bl.PortScheduleId;
            bl.ShippingCd = _bl.ShippingCd;
            bl.OperatorCd = _bl.OperatorCd;
            bl.UpdateDt = _bl.UpdateDt;
            bl.Containers = _bl.Containers;

            bl.BlNo = BlNumber;
            bl.Quantity = Quantity;
            bl.PackageCd = QuantityUnit;
            bl.CargoWeight = CargoWeight;
            bl.GrossWeight = GrossWeight;
            bl.Measurement = Measurement;
            bl.ForwarderCd = ForwarderCode?.Trim();
            bl.ForwarderNm = ForwarderName;
            bl.ForwarderAddress = ForwarderAddress;
            bl.Remarks = BlRemarks;
            bl.LastUpdatedByCd = _user.Name;
            return bl;
        }

        public MstContainer ConvertToMstContainer()
        {
            MstContainer container = new();
            container.ContainerInfoId = _container.ContainerInfoId;
            container.PortScheduleId = _container.PortScheduleId;
            container.ContainerNo = ContainerNumber;
            container.Bls = _container.Bls;
            container.ContainerSize = ContainerSize;
            container.ContainerHeight = ContainerHeight;
            container.ContainerType = ContainerType;
            container.RoutesCd = _container.RoutesCd;
            container.Seal1 = _container.Seal1;
            container.Seal2 = _container.Seal2;
            container.Seal3 = _container.Seal3;
            container.Reseal1 = _container.Reseal1;
            container.Reseal2 = _container.Reseal2;
            container.Reseal3 = _container.Reseal3;
            container.DeliveryNo = DeliveryNumber;
            container.YardLocation = _container.YardLocation;
            container.UpdateDt = _container.UpdateDt;

            if (ClaimsFreeTimeExtension != null)
            {
                container.ExtendedDemurrageFreeTimeEndDate = ClaimsFreeTimeExtension;
            }
            else
            {
                container.ExtendedDemurrageFreeTimeEndDate = _container.ExtendedDemurrageFreeTimeEndDate;
            }

            container.PlaceOfArrivalCd = DestinationCode.Trim();
            container.PlaceOfArrivalNm = DestinationName;
            container.ReturnPlaceCd = ReturnPlaceCode.Trim();
            container.ReturnPreplace = ReturnPlaceName;
            container.Remarks = ContainerRemarks;
            container.LastUpdatedByCd = _user.Name;
            return container;
        }

        public MstPermission ConvertToMstPermission()
        {
            MstPermission permission = new();
            permission.PermitId = _permission?.PermitId ?? 0;
            permission.PortScheduleId = _permission?.PortScheduleId;
            permission.ContainerInfoId = _permission?.ContainerInfoId;
            permission.ContainerNo = _permission?.ContainerNo;
            permission.BlId = _permission?.BlId;
            permission.BlNo = BlNumber;
            permission.UpdateDt = _permission?.UpdateDt;

            if (IsDoLess)
            {
                if (string.IsNullOrWhiteSpace(DoIdNumber))
                {
                    permission.DoStateFlg = 2;
                }
                else if (DorVerified)
                {
                    permission.DoStateFlg = 4;
                }
                else
                {
                    permission.DoStateFlg = 3;
                }
            }
            else if (IsPermittedDo)
            {
                permission.DoStateFlg = 1;
            }
            else
            {
                permission.DoStateFlg = 0;
            }

            permission.DoPermitFlg = IsPermittedDo ? 1 : 0;

            permission.DoId = DoIdNumber;
            permission.DorDate = DorReceiveDate;
            permission.DoSendTo = DoUserCode;
            permission.DoDate = DoPermitDate;
            permission.GateOutForbidFlg = IsForbiddenGateOut ? 1 : 0;
            permission.GateOutFeeStateFlg = IsGateOutFeeStated == true ? 1 : 0;
            permission.InspectionFeeStateFlg = IsInspectionFeeStated == true ? 1 : 0;
            permission.LastUpdatedByCd = _user.Name;
            permission.GateOutWhetherFlg = ClaimsPendingGateOut ? 1 : null;
            permission.ForcedOutStateFlg = ClaimsGateOutPermission ? 1 : 0;

            permission.IcoltDiv = IcoltDiv;
            if (IsImportForConsumption())
            {
                permission.IcoltPermissionNo = IcPermissionNumber;
                permission.IcoltPermissionDate = IcPermissionDate;
                permission.IcoltPeriodFrom = OltPeriodFrom;
                permission.IcoltPeriodTo = OltPeriodTo;
            }
            else if (IsOverLandTransport())
            {
                permission.IcoltPermissionNo = OltPermissionNumber;
                permission.IcoltPermissionDate = OltPermissionDate;
                permission.IcoltPeriodFrom = OltPeriodFrom;
                permission.IcoltPeriodTo = OltPeriodTo;
            }

            if (ClaimsFreeTimeExtension != null)
            {
                permission.DemurrageFrom = FreeTimeTo;
                permission.DemurrageTo = ClaimsFreeTimeExtension;
                permission.DemurrageDt = ClaimsFreeTimeExtension;
                permission.DemurrageRecycleFlg = 1;
            }
            else
            {
                permission.DemurrageFrom = _permission?.DemurrageFrom;
                permission.DemurrageTo = _permission?.DemurrageTo;
                permission.DemurrageDt = _permission?.DemurrageDt;
                permission.DemurrageRecycleFlg = CollectsDemurrage ? 1 : 0;
            }

            return permission;
        }

        public int GetDemurrageDays()
        {
            if (FreeTimeOverDays <= 0)
                return 0;

            if (IsCompleted())
                return 0;

            if (CollectsDemurrage)
                return DemurragePeriod;

            return FreeTimeOverDays;
        }

        public string GetDemurrageDaysBackColor()
        {
            if (CollectsDemurrage && DemurrageFrom is DateTime && DemurrageTo is DateTime)
                return DefaultColor.DisabledColor;

            if (IsCompleted())
                return DefaultColor.DisabledColor;

            return GetDemurrageDays() > 0 ? DefaultColor.ErrorColor : DefaultColor.DisabledColor;
        }

        public int GetDemurrageFee(List<MsmDemurragePrice> demurragePrices)
        {
            return GetDemurrageDays() > 0
                ? demurragePrices
                    .GetDemurrageList(_container)
                    .GetDemurragePrice(GetDemurrageDays())
                : 0;
        }
    }
}
