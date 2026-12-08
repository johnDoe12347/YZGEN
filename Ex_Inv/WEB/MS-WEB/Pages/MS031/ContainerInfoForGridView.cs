using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS031
{
    public class ContainerInfoForGridView
    {
        public ContainerInfoForGridView(MstContainer mstContainer, YotWorkResult yotWorkResult, MstBl mstBl, MstBooking mstBooking, MstForwarding mstForwarding,
            MsmVessel msmVessel, MsmCommon msmCommon, MstPortschedule mstPortSchedule, MsmShippingLine msmShippingLine, MstPermission mstPermission)
        {
            OperationCd = yotWorkResult.OperationCd;
            ShippingCd = mstContainer.ShippingCd;
            OperatorCd = yotWorkResult.OperatorCd;
            VesselCd = msmVessel.VesselCd;
            DsVoyageNo = mstBl != null ? mstBl.VoyageNo : mstBooking != null ? mstBooking.VoyageNo : mstForwarding != null ? mstForwarding.VoyageNo : "";
            LdVoyageNo = mstBl != null ? mstBl.VoyageNo : mstBooking != null ? mstBooking.VoyageNo : mstForwarding != null ? mstForwarding.VoyageNo : "";
            BlBookingForwardingNo = mstBl != null ? mstBl.BlNo : mstBooking != null ? mstBooking.BookingNo : mstForwarding != null ? mstForwarding.ForwardingNo : "";
            WorkContents = msmCommon.Value1;
            WorkFinishDate = $"{yotWorkResult.WorkEndDt:yy/MM/dd}";
            FreightformCd = yotWorkResult.FreightformCd;
            YardLocationFrom = yotWorkResult.LocationFrom;
            YardLocationTo = yotWorkResult.LocationTo;
            CarrierJp = mstContainer.CarrierJp;
            Movement = mstContainer.Movement;
            MovementPlaceCd = mstContainer.MovementPlaceCd;
            LdCy = mstContainer.LdCy;
            InnerVesselCd = msmVessel.InnerFlg == 1 ? mstContainer.VesselCd : "";
            InnerVoyageNo = msmVessel.InnerFlg == 1 ? mstContainer.VoyageNo : "";

            TextColor = msmVessel.TextColor;
            BackColor = msmVessel.BackColor;
            TextColorImp = mstPortSchedule.TextColorImp;
            BackColorImp = mstPortSchedule.BackColorImp;
            TextColorExp = mstPortSchedule.TextColorExp;
            BackColorExp = mstPortSchedule.BackColorExp;
            TextColorShippingLine = msmShippingLine.TextColor;
            BackColorShippingLine = msmShippingLine.BackColor;
        }

        public string OperationCd { get; set; }
        public string ShippingCd { get; set; }
        public string OperatorCd { get; set; }
        public string VesselCd { get; set; }
        public string DsVoyageNo { get; set; }
        public string LdVoyageNo { get; set; }
        public string BlBookingForwardingNo { get; set; }
        public string WorkContents { get; set; }
        public string WorkFinishDate { get; set; }
        public string FreightformCd { get; set; }
        public string YardLocationFrom { get; set; }
        public string YardLocationTo { get; set; }
        public string CarrierJp { get; set; }
        public string Movement { get; set; }
        public string MovementPlaceCd { get; set; }
        public string LdCy { get; set; }
        public string InnerVesselCd { get; set; }
        public string InnerVoyageNo { get; set; }

        public string OperationLabel
        {
            get
            {
                var fullOrEmpty = FreightformCd == "F" ? "F" : "E";
                var inOrOut = IsGateOut ? "搬出" : (IsGateIn ? "搬入" : null);
                return string.IsNullOrWhiteSpace(inOrOut) ? null : fullOrEmpty + inOrOut;
            }
        }

        public string GateOutFrom
        {
            get
            {
                return IsGateOut ? MovementPlaceCd : null;
            }
        }

        public string GateInFrom
        {
            get
            {
                return IsGateIn ? MovementPlaceCd : null;
            }
        }

        public bool IsGateIn
        {
            get
            {
                return OperationCd == "DS" || OperationCd?.ElementAtOrDefault(1) == 'I';
            }
        }

        public bool IsGateOut
        {
            get
            {
                return OperationCd == "LD" || OperationCd?.ElementAtOrDefault(1) == 'O';
            }
        }

        private string _textColor { get; set; }
        private string _backColor { get; set; }
        private string _textColorImp { get; set; }
        private string _backColorImp { get; set; }
        private string _textColorExp { get; set; }
        private string _backColorExp { get; set; }
        private string _textColorShippingLine { get; set; }
        private string _backColorShippingLine { get; set; }

        public string TextColor
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColor) ? DefaultColor.TextColor : _textColor;
            }
            set
            {
                _textColor = value;
            }
        }

        public string BackColor
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColor) ? DefaultColor.BackColor : _backColor;
            }
            set
            {
                _backColor = value;
            }
        }

        public string TextColorImp
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColorImp) ? DefaultColor.TextColor : _textColorImp;
            }
            set
            {
                _textColorImp = value;
            }
        }

        public string BackColorImp
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColorImp) ? DefaultColor.BackColor : _backColorImp;
            }
            set
            {
                _backColorImp = value;
            }
        }

        public string TextColorExp
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColorExp) ? DefaultColor.TextColor : _textColorExp;
            }
            set
            {
                _textColorExp = value;
            }
        }

        public string BackColorExp
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColorExp) ? DefaultColor.BackColor : _backColorExp;
            }
            set
            {
                _backColorExp = value;
            }
        }

        public string TextColorShippingLine
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColorShippingLine) ? DefaultColor.TextColor : _textColorShippingLine;
            }
            set
            {
                _textColorShippingLine = value;
            }
        }

        public string BackColorShippingLine
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColorShippingLine) ? DefaultColor.BackColor : _backColorShippingLine;
            }
            set
            {
                _backColorShippingLine = value;
            }
        }
    }
}
