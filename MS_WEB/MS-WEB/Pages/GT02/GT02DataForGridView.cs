using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.MS073;

namespace MS_WEB.Pages.GT02
{
    public class GT02DataForGridView
    {
        public GT02DataForGridView() { }

        public GT02DataForGridView(MstPermission permission, MstContainer container, MsmOperator msmOperator, string yardLocation, bool isContainerDamageExist)
        {
            ImpOrExp = container?.ImpOrExp;
            DoPermitFlg = permission?.DoPermitFlg == 0 ? null : permission?.DoPermitFlg;

            if (permission is { IcoltDiv: 0, IcoltPermissionNo: not null, IcoltPermissionDate: not null })
            {
                IcoltPermitFlg = 1;
            }
            else if (permission is { IcoltDiv: 1, IcoltPermissionNo: not null, IcoltPermissionDate: not null, IcoltPeriodFrom: not null, IcoltPeriodTo: not null })
            {
                IcoltStateFlg = 1;
                IcoltPeriodFrom = permission.IcoltPeriodFrom?.ToString("yyyy/MM/dd");
                IcoltPeriodTo = permission.IcoltPeriodTo?.ToString("yyyy/MM/dd");
            }

            var freetimeTo = permission?.FreetimeTo?.Date ?? DateTime.Now.Date;
            var demurrageTo = permission?.DemurrageTo?.Date ?? DateTime.Now.Date;
            FreeTimeDemurrageTo = (freetimeTo > demurrageTo ? permission?.FreetimeTo : permission?.DemurrageTo)?.ToString("yyyy/MM/dd");

            FreetimeStateFlg = (permission?.FreetimeTo?.Date >= DateTime.Now.Date || permission?.DemurrageTo?.Date >= DateTime.Now.Date) ? 1 : null;
            ContainerDamageFlg = isContainerDamageExist;
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container?.ContainerNo;
            ContainerSize = container?.ContainerSize;
            ContainerType = container?.ContainerType;
            ContainerHeight = container?.ContainerHeight;
            FreightformCd = container?.FreightformCd;
            OperatorCd = msmOperator?.OperatorCd;
            OperatorNmJpn = msmOperator?.OperatorNmJpn;
            GrossWeight = container?.GrossWeight ?? 0M;
            GrossWeightData = container?.GrossWeight == null ? "" : $"{(this.GrossWeight ?? 0M) / 1000.0M:0.0}";
            Seal1 = container?.Seal1;
            Seal2 = container?.Seal2;
            Seal3 = container?.Seal3;
            Reseal1 = container?.Reseal1;
            Reseal2 = container?.Reseal2;
            Reseal3 = container?.Reseal3;
            RefFlg = string.IsNullOrWhiteSpace(container?.SetReeferTemp) ? false : true;

            DangerFlg = string.IsNullOrWhiteSpace(container.DangerImdg1 + container.DangerImdg2
                + container.DangerImdg3 + container.DangerImdg4 + container.DangerImdg5 + container.DangerImdg6 + container.DangerImdg7
                + container.DangerImdg8 + container.DangerImdg9 + container.DangerImdg10 + container.DangerUn1 + container.DangerUn2
                + container.DangerUn3 + container.DangerUn4 + container.DangerUn5 + container.DangerUn6 + container.DangerUn7
                + container.DangerUn8 + container.DangerUn9 + container.DangerUn10) ? false : true;

            OverSizeFlg = container.OverTop.GetValueOrDefault() + container.OverWideLeft.GetValueOrDefault() + container.OverWideRight.GetValueOrDefault()
                + container.OverLengthFront.GetValueOrDefault() + container.OverLengthAfter.GetValueOrDefault() > 0 ? true : false;

            SetReeferTemp = container?.SetReeferTemp;

            if (container?.SetReeferUnit.GetValueOrDefault() == 0)
            {
                SetReeferUnitTempC = 1;
                SetReeferUnit = 1;
            }
            else
            {
                SetReeferUnitTempF = 1;
                SetReeferUnit = 2;
            }

            AsDryFlg = container?.AsDryFlg.GetValueOrDefault() == 0 ? null : container?.AsDryFlg;
            AmountOfVentilation = container?.AmountOfVentilation;
            VentilatorOpeningDiv = Convert.ToInt32(container.AmountOfVentilation) + container.VentOpenRate.GetValueOrDefault() > 0 ? true : false;
            VentOpenRate = container?.VentOpenRate;
            DangerImdg1 = container?.DangerImdg1;
            DangerImdg2 = container?.DangerImdg2;
            DangerImdg3 = container?.DangerImdg3;
            DangerImdg4 = container?.DangerImdg4;
            DangerImdg5 = container?.DangerImdg5;
            DangerImdg6 = container?.DangerImdg6;
            DangerImdg7 = container?.DangerImdg7;
            DangerImdg8 = container?.DangerImdg8;
            DangerImdg9 = container?.DangerImdg9;
            DangerImdg10 = container?.DangerImdg10;
            DangerUn1 = container?.DangerUn1;
            DangerUn2 = container?.DangerUn2;
            DangerUn3 = container?.DangerUn3;
            DangerUn4 = container?.DangerUn4;
            DangerUn5 = container?.DangerUn5;
            DangerUn6 = container?.DangerUn6;
            DangerUn7 = container?.DangerUn7;
            DangerUn8 = container?.DangerUn8;
            DangerUn9 = container?.DangerUn9;
            DangerUn10 = container?.DangerUn10;
            OverTop = container?.OverTop;
            OverWideLeft = container?.OverWideLeft;
            OverWideRight = container?.OverWideRight;
            OverLengthFront = container?.OverLengthFront;
            OverLengthAfter = container?.OverLengthAfter;
            YardLocation = yardLocation;
            FinalDestinationCd = container?.FinalDestinationCd;
            ReturnPlaceCd = container?.ReturnPlaceCd;
            Remarks = container?.Remarks;
            PlacardNo = Convert.ToString(container?.PlacardNo);
            PlaceOfArrivalNm = container?.PlaceOfArrivalNm;
            CurrentSetReeferTemp = container?.CurrentReeferTemp;
            CurrentSetReeferUnit = container?.CurrentReeferUnit;
            VentOpenRate = container?.VentOpenRate;
            ShippingCd = container?.ShippingCd;
            ShippingNmJpn = container?.ShippingNmJpn;
            DrayNmJpn = container?.DrayNmJpn;
            VoyageNo = container?.VoyageNo;
            Pod = container?.Pod;
            ReturnPreplace = container?.ReturnPreplace;
            PlaceOfArrivalCd = container?.PlaceOfArrivalCd;
        }

        public int? DoPermitFlg { get; set; }
        public int? IcoltPermitFlg { get; set; }
        public int? IcoltStateFlg { get; set; } = null;
        public int? FreetimeStateFlg { get; set; }
        public string? IcoltPeriodFrom { get; set; } = null;
        public string? IcoltPeriodTo { get; set; } = null;
        public string? FreeTimeDemurrageTo { get; set; }
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? FreightformCd { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? GrossWeightData { get; set; }
        public string? Seal1 { get; set; }
        public string? Seal2 { get; set; }
        public string? Seal3 { get; set; }
        public string? Reseal1 { get; set; }
        public string? Reseal2 { get; set; }
        public string? Reseal3 { get; set; }
        public bool? RefFlg { get; set; }
        public int? VanFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? OverSizeFlg { get; set; }
        public bool? ContainerDamageFlg { get; set; }
        public string? SetReeferTemp { get; set; }
        public int? AsDryFlg { get; set; }
        public int? SetReeferUnit { get; set; } = null;
        public int? SetReeferUnitTempC { get; set; } = null;
        public int? SetReeferUnitTempF { get; set; } = null;
        public bool? VentilatorOpeningDiv { get; set; }
        public string? AmountOfVentilation { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? DangerImdg2 { get; set; }
        public string? DangerImdg3 { get; set; }
        public string? DangerImdg4 { get; set; }
        public string? DangerImdg5 { get; set; }
        public string? DangerImdg6 { get; set; }
        public string? DangerImdg7 { get; set; }
        public string? DangerImdg8 { get; set; }
        public string? DangerImdg9 { get; set; }
        public string? DangerImdg10 { get; set; }
        public string? DangerUn1 { get; set; }
        public string? DangerUn2 { get; set; }
        public string? DangerUn3 { get; set; }
        public string? DangerUn4 { get; set; }
        public string? DangerUn5 { get; set; }
        public string? DangerUn6 { get; set; }
        public string? DangerUn7 { get; set; }
        public string? DangerUn8 { get; set; }
        public string? DangerUn9 { get; set; }
        public string? DangerUn10 { get; set; }
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string? YardLocation { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? Remarks { get; set; }
        public string? PlacardNo { get; set; }
        public int? ImpOrExp { get; set; }
        public string? CurrentSetReeferTemp { get; set; }
        public int? CurrentSetReeferUnit { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
        public int? VentOpenRate { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? DrayNmJpn { get; set; }
        public string? VoyageNo { get; set; }
        public string? Pod { get; set; }
        public string? ReturnPreplace { get; set; }
        public string? PlaceOfArrivalCd { get; set; }


        public MstContainer ConvertToMstContainer(ContainerDataForGridView container, string userName)
        {
            return new MstContainer()
            {
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSizeCd,
                ContainerType = container.ContainerTypeCd,
                ContainerHeight = container.ContainerHeightCd,
                DeleteFlg = 0,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public MstContainer ConvertToMstContainerForGate(string userName)
        {
            return new MstContainer()
            {
                ContainerInfoId = this.ContainerInfoId,
                Seal1 = this.Seal1?.ToUpper(),
                Seal2 = this.Seal2?.ToUpper(),
                Seal3 = this.Seal3?.ToUpper(),
                Reseal1 = this.Reseal1?.ToUpper(),
                Reseal2 = this.Reseal2?.ToUpper(),
                Reseal3 = this.Reseal3?.ToUpper(),
                Remarks = this.Remarks,
                PlaceOfArrivalNm = this.PlaceOfArrivalNm,
                FreightformCd = this.FreightformCd,
                DeleteFlg = 0,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public MstPermission ConvertToMstPermission(string userName, MstPermission permission)
        {
            return new MstPermission()
            {
                PermitId = permission.PermitId,
                ContainerInfoId = this.ContainerInfoId,
                GateOutDate = DateTime.Now,
                PickDt = permission.PickDt,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public CstostGateout ConvertGateOut(string userName)
        {
            return new CstostGateout()
            {
                RegistrationId = "0",
                ContainerNo = this.ContainerNo,
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        public MstEir ConvertToMstEir(string userName)
        {
            return new MstEir()
            {
                OperatorNmJpn = this.OperatorNmJpn,
                GateInoutDiv = 2,
                GateInoutDt = DateTime.Now,
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                GrossWeight = this.GrossWeight,
                Seal1 = !string.IsNullOrWhiteSpace(this.Reseal1) ? this.Reseal1.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal1) ? this.Seal1.ToUpper() : "",
                Seal2 = !string.IsNullOrWhiteSpace(this.Reseal2) ? this.Reseal2.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal2) ? this.Seal2.ToUpper() : "",
                Seal3 = !string.IsNullOrWhiteSpace(this.Reseal3) ? this.Reseal3.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal3) ? this.Seal3.ToUpper() : "",
                FreightformCd = this.FreightformCd,
                ReturnReplace = this.ReturnPreplace,
                VentOpenRate = this.VentOpenRate.GetValueOrDefault(),
                AmountOfVentilation = this.AmountOfVentilation,
                SetReeferTemp = this.SetReeferTemp,
                SetReeferUnitC = this.SetReeferUnitTempC,
                SetReeferUnitF = this.SetReeferUnitTempF,
                CurrentReeferTemp = this.CurrentSetReeferTemp,
                CurrentReeferUnitC = this.CurrentSetReeferUnit == 0 ? 1 : 0,
                CurrentReeferUnitF = this.CurrentSetReeferUnit == 1 ? 1 : 0,
                PlacardNo = this.PlacardNo,
                ShippingCd = this.ShippingCd,
                ShippingNmJpn = this.ShippingNmJpn,
                DrayNmJpn = this.DrayNmJpn,
                VoyageNo = this.VoyageNo,
                IsDeleted = false,
                CreatedUser = userName,
                CreatedDt = DateTime.Now,
                VentilatorOpen = FindVentilatorStatus("OPEN"),
                VentilatorClose = FindVentilatorStatus("CLOSE")
            };
        }

        public CstostVanChg ConvertToCstostVanChg()
        {
            return new CstostVanChg()
            {
                ReturnId = "1",
                OrgnlContractorCd = this.OperatorCd,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                ContainerNo = this.ContainerNo,
                PlacardNo = this.PlacardNo,
                NewPickupId = "0",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now,
            };
        }

        private int FindVentilatorStatus(string status)
        {
            bool isVentOpenRateNull = !this.VentOpenRate.HasValue;
            bool isAmountNullOrEmpty = string.IsNullOrWhiteSpace(this.AmountOfVentilation);

            if (isVentOpenRateNull && isAmountNullOrEmpty)
                return 0;

            int ventRate = this.VentOpenRate ?? 0;
            int amountOfVent = Convert.ToInt32(this.AmountOfVentilation);

            if (status == "CLOSE" && (ventRate + amountOfVent == 0))
                return 1;

            if (status == "OPEN" && (ventRate + amountOfVent > 0))
                return 1;

            return 0;
        }
    }
}
