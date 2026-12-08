using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS133
{
    public class InspectionContainerForGridView
    {
        public InspectionContainerForGridView() { }

        public InspectionContainerForGridView(MstContainer mstContainer, MstInspection mstInspection, MstPortschedule mstPortSchedule, MstPermission mstPermission,
            YotWorkSchedule yotWorkSchedule, YotEir yotEir, MstBl mstBl, MstBooking mstBooking, MsmCommon msmCommon, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            InspectionId = mstInspection.InspectionId;
            OperatorCd = mstInspection.OperatorCd;
            OperatorNmJpn = mstInspection.OperatorNmJpn;
            ShippingCd = mstInspection.ShippingCd;
            ShippingNmJpn = mstInspection.ShippingNmJpn;
            VesselCd = mstInspection.VesselCd;
            VesselNmJpn = mstInspection.VesselNmJpn;
            VoyageNo = mstInspection.VoyageNo;
            ImpOrExp = mstContainer.ImpOrExp;
            Por = mstBl != null ? mstBl.Por : mstBooking.Por;
            Pol = mstContainer.Pol;
            Pod = mstContainer.Pod;
            FinalDestinationCd = mstContainer.FinalDestinationCd;
            ConsigneeNm = mstBl != null ? mstBl.ConsigneeNm : mstBooking.ConsigneeNm;
            RemarksAdd = mstBl != null ? mstBl.RemarksAdd : mstBooking.RemarksAdd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            IsGateOutWhether = mstPermission.GateOutWhetherFlg == 1 ? true : false;
            IsDocVerification = mstPermission.DocVerificationFlg == 1 ? true : false;
            HandOverSealNo1 = mstContainer.HandOverSealNo1;
            HandOverSealNo2 = mstContainer.HandOverSealNo2;
            HandOverSealNo3 = mstContainer.HandOverSealNo3;
            Remarks = mstContainer.Remarks;
            CarrierJp = "";
            GrossWeight = mstContainer.GrossWeight;
            CarrierJp = mstContainer.CarrierJp;
            DangerImdg1 = mstContainer.DangerImdg1;
            DangerImdg2 = mstContainer.DangerImdg2;
            DangerImdg3 = mstContainer.DangerImdg3;
            DangerImdg4 = mstContainer.DangerImdg4;
            DangerImdg5 = mstContainer.DangerImdg5;
            DangerUn1 = mstContainer.DangerUn1;
            DangerUn2 = mstContainer.DangerUn2;
            DangerUn3 = mstContainer.DangerUn3;
            DangerUn4 = mstContainer.DangerUn4;
            DangerUn5 = mstContainer.DangerUn5;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = Convert.ToInt32(mstContainer.SetReeferUnit);
            IsAsDry = mstContainer.AsDryFlg == 1 ? true : false;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv;
            VentilatorOpeningDivFlg = string.IsNullOrWhiteSpace(VentilatorOpeningDiv) ? 1 : 2;
            VentilationStatus = msmCommon.Value2;
            AmountOfVentilation = !string.IsNullOrWhiteSpace(VentilatorOpeningDiv) ? VentilationStatus : mstContainer.AmountOfVentilation;
            OverTop = mstContainer.OverTop;
            OverWideLeft = mstContainer.OverWideLeft;
            OverWideRight = mstContainer.OverWideRight;
            OverLengthFront = mstContainer.OverLengthFront;
            OverLengthAfter = mstContainer.OverLengthAfter;
            LastUpdatedByCd = mstContainer.LastUpdatedByCd;
            UserNm = yotEir.UserNm;
            LocationTo = yotWorkSchedule.LocationTo;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
            TextColorVoy = mstContainer.ImpOrExp == 1 ? mstPortSchedule.TextColorImp : mstContainer.ImpOrExp == 2 ? mstPortSchedule.TextColorExp : DefaultColor.TextColor;
            BackColorVoy = mstContainer.ImpOrExp == 1 ? mstPortSchedule.BackColorImp : mstContainer.ImpOrExp == 2 ? mstPortSchedule.BackColorExp : DefaultColor.BackColor;
        }

        public int? InspectionId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string VoyageNo { get; set; }
        public string RoutesCd { get; set; }
        public int? ImpOrExp { get; set; }
        public string Por { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public string ConsigneeNm { get; set; }
        public string RemarksAdd { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public bool IsGateOutWhether { get; set; } = false;
        public bool IsDocVerification { get; set; } = false;
        public string HandOverSealNo1 { get; set; }
        public string HandOverSealNo2 { get; set; }
        public string HandOverSealNo3 { get; set; }
        public string Remarks { get; set; }
        public string CarrierJp { get; set; }
        public decimal? GrossWeight { get; set; }
        public string DangerImdg1 { get; set; }
        public string DangerImdg2 { get; set; }
        public string DangerImdg3 { get; set; }
        public string DangerImdg4 { get; set; }
        public string DangerImdg5 { get; set; }
        public string DangerUn1 { get; set; }
        public string DangerUn2 { get; set; }
        public string DangerUn3 { get; set; }
        public string DangerUn4 { get; set; }
        public string DangerUn5 { get; set; }
        public string SetReeferTemp { get; set; }
        public int SetReeferUnit { get; set; } = 0;
        public bool IsAsDry { get; set; } = false;
        public string VentilatorOpeningDiv { get; set; }
        public int VentilatorOpeningDivFlg { get; set; } = 0;
        public string VentilationStatus { get; set; }
        public string AmountOfVentilation { get; set; }
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string UserNm { get; set; }
        public string LocationTo { get; set; }
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string TextColorVoy { get; set; }
        public string BackColorVoy { get; set; }
        public int NumberOfPlacard { get; set; } = 2;
        public string LastUpdatedByCd { get; set; }

        public MstContainer ConvertToMstContainer()
        {
            return new MstContainer
            {
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                HandOverSealNo1 = this.HandOverSealNo1,
                HandOverSealNo2 = this.HandOverSealNo2,
                HandOverSealNo3 = this.HandOverSealNo3,
                Remarks = this.Remarks,
                CarrierJp = this.CarrierJp,
                DangerImdg1 = this.DangerImdg1,
                DangerImdg2 = this.DangerImdg2,
                DangerImdg3 = this.DangerImdg3,
                DangerImdg4 = this.DangerImdg4,
                DangerImdg5 = this.DangerImdg5,
                DangerUn1 = this.DangerUn1,
                DangerUn2 = this.DangerUn2,
                DangerUn3 = this.DangerUn3,
                DangerUn4 = this.DangerUn4,
                DangerUn5 = this.DangerUn5,
                LastUpdatedByCd = this.LastUpdatedByCd
            };
        }
    }
}
