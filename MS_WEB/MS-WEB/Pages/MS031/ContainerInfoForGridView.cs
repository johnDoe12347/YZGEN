using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS031
{
    public class ContainerInfoForGridView
    {
        // ゲート搬出
        public const string IO_Full = "輸入搬出(実)";
        public const string IO_Empty = "輸入搬出(空)";
        public const string EO_Full = "輸出搬出(実)";
        public const string EO_Empty = "輸出搬出(空)";
        public const string CO_Full_Import = "輸入搬出(検)";
        public const string CO_Full_Export = "輸出搬出(検)";
        public const string VO_Empty_Import = "輸入搬出(空)";
        public const string VO_Empty_Export = "輸出搬出(空)";
        public const string PO_Empty_Except_ImportOrExport = "回送搬出(空)";

        // ゲート搬入
        public const string II_Full = "輸入搬入(実)";
        public const string II_Empty = "輸入搬入(空)";
        public const string EI_Full = "輸出搬入(実)";
        public const string EI_Empty = "輸出搬入(空)";
        public const string CI_Full_Import = "輸入搬入(検)";
        public const string CI_Full_Export = "輸出搬入(検)";
        public const string VI_Empty_Import = "輸入搬入(空)";
        public const string VI_Empty_Export = "輸出搬入(空)";
        public const string PI_Empty_Except_ImportOrExport = "回送搬入(空)";

        // 本船
        public const string DS_Full_Import = "輸入陸揚(実)";
        public const string DS_Empty_Import = "輸入陸揚(空)";
        public const string LD_Full_Export = "輸出船積(実)";
        public const string LD_Empty_Export = "輸出船積(空)";
        public const string SD_Full_Except_ImportOrExport = "仮揚(実)";
        public const string SD_Empty_Except_ImportOrExport = "仮揚(空)";
        public const string SL_Full_Except_ImportOrExport = "積戻(実)";
        public const string SL_Empty_Except_ImportOrExport = "積戻(空)";

        // シフト
        public const string RS_Full = "SHIFT(実)";
        public const string BS_Full = "SHIFT(実)";
        public const string RS_Empty = "SHIFT(空)";
        public const string BS_Empty = "SHIFT(空)";

        public ContainerInfoForGridView(MstContainer mstContainer, CtstWorkResult ctstWorkResult, MstBl mstBl, MstBooking mstBooking, MstForwarding mstForwarding,
            MsmVessel msmVessel, MsmCommon msmCommon, MstPortschedule mstPortSchedule, MsmShippingLine msmShippingLine, MsmOperator msmOperator)
        {
            OperationCd = ctstWorkResult.OperationkindCd;
            ShippingCd = msmShippingLine.ShippingCd;
            OperatorNmJpn = msmOperator.OperatorNmJpn;
            VesselCd = msmVessel.VesselCd;
            DsVoyageNo = ctstWorkResult.DsVoyageNo;
            LdVoyageNo = ctstWorkResult.LdVoyageNo;
            BlBookingForwardingNo = mstBl.BlNo ?? mstBooking.BookingNo ?? mstForwarding.ForwardingNo ?? "";
            WorkContents = msmCommon?.Value1;
            WorkFinishDate = $"{ctstWorkResult.VehicleWorkEndToDt:yyyy/MM/dd HH:mm}";
            FreightformCd = mstContainer?.FreightformCd;
            YardLocationFrom = ReviseLocation(ctstWorkResult.LocationFrom, mstContainer?.ContainerSize);
            YardLocationTo = ReviseLocation(ctstWorkResult.LocationTo, mstContainer?.ContainerSize);
            CarrierJp = mstContainer?.CarrierJp;
            Movement = mstContainer?.Movement;
            MovementPlaceCd = mstContainer?.MovementPlaceCd;
            LdCy = mstContainer?.LdCy;
            InnerVesselCd = msmVessel.InnerFlg == 1 ? mstContainer?.VesselCd : "";
            InnerVoyageNo = msmVessel.InnerFlg == 1 ? mstContainer?.VoyageNo : "";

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
        public string OperatorNmJpn { get; set; }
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
        public int ImpOrExp { get; set; }

        public string OperationLabel
        {
            get
            {
                var fullOrEmpty = FreightformCd == "F" ? "F" : "E";
                return ConvertIdToOperationKindName(OperationCd, fullOrEmpty, ImpOrExp);
            }
        }
        private string ConvertIdToOperationKindName(string OperationKindCd, string FreightStatusId, int impOrExp)
        {
            string operationKindName = "";

            switch (OperationKindCd)
            {
                case "VI":
                    operationKindName = (impOrExp == 1)
                        ? ContainerInfoForGridView.VI_Empty_Import
                        : ContainerInfoForGridView.VI_Empty_Export;
                    break;

                case "PI":
                    operationKindName = ContainerInfoForGridView.PI_Empty_Except_ImportOrExport;
                    break;

                case "EI":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.EI_Full
                        : ContainerInfoForGridView.EI_Empty;
                    break;

                case "II":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.II_Full
                        : ContainerInfoForGridView.II_Empty;
                    break;

                case "CI":
                    operationKindName = (impOrExp == 1)
                        ? ContainerInfoForGridView.CI_Full_Import
                        : ContainerInfoForGridView.CI_Full_Export;
                    break;

                case "VO":
                    operationKindName = (impOrExp == 1)
                        ? ContainerInfoForGridView.VO_Empty_Import
                        : ContainerInfoForGridView.VO_Empty_Export;
                    break;

                case "PO":
                    operationKindName = ContainerInfoForGridView.PO_Empty_Except_ImportOrExport;
                    break;

                case "EO":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.EO_Full
                        : ContainerInfoForGridView.EO_Empty;
                    break;

                case "IO":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.IO_Full
                        : ContainerInfoForGridView.IO_Empty;
                    break;

                case "CO":
                    operationKindName = (impOrExp == 1)
                        ? ContainerInfoForGridView.CO_Full_Import
                        : ContainerInfoForGridView.CO_Full_Export;
                    break;

                case "RS":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.RS_Full
                        : ContainerInfoForGridView.RS_Empty;
                    break;

                case "BS":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.BS_Full
                        : ContainerInfoForGridView.BS_Empty;
                    break;

                case "DS":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.DS_Full_Import
                        : ContainerInfoForGridView.DS_Empty_Import;
                    break;

                case "SD":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.SD_Full_Except_ImportOrExport
                        : ContainerInfoForGridView.SD_Empty_Except_ImportOrExport;
                    break;

                case "SL":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.SL_Full_Except_ImportOrExport
                        : ContainerInfoForGridView.SL_Empty_Except_ImportOrExport;
                    break;

                case "LD":
                    operationKindName = (FreightStatusId == "F")
                        ? ContainerInfoForGridView.LD_Full_Export
                        : ContainerInfoForGridView.LD_Empty_Export;
                    break;
            }
            return operationKindName;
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

        private string ReviseLocation(string locationTo, string containerSize)
        {
            var yardLocation = string.Empty;

            if (string.IsNullOrWhiteSpace(locationTo) || string.IsNullOrWhiteSpace(containerSize))
                return yardLocation;

            if (containerSize.StartsWith("4"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/"
                    + (Convert.ToInt32(locationTo.Substring(4, 2)) + 1).ToString("00") + "-" + locationTo.Substring(6);
            }
            else if (containerSize.StartsWith("2"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/\u00A0\u00A0"
                    + "-" + locationTo.Substring(6);
            }

            return yardLocation;
        }
    }
}
