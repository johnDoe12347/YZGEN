namespace MS_WEB.Pages.MS112
{
    public class FGWorkProgress
    {
        public int OrderId { get; set; }
        public int WorkScheduleId { get; set; }
        public string WorkStateCd { get; set; }
        public string WorkStateName
        {
            get
            {
                string workStateName = "";

                if (WorkStateCd == "0") workStateName = "予定";
                else if (WorkStateCd == "1") workStateName = "作業待ち";
                else if (WorkStateCd == "2") workStateName = "作業中";
                else if (WorkStateCd == "3") workStateName = "完了";

                return workStateName;
            }
        }
        public string OperationCd { get; set; }
        public DateTime? WorkStartDt { get; set; }
        public string WorkStartDtString
        {
            get
            {
                return WorkStartDt?.ToString("yyyy/MM/dd HH:mm") ?? "";
            }
        }
        public string ContainerNo { get; set; }
        public string BlNo { get; set; }
        public string BookingNo { get; set; }
        public string BlBookingNo
        {
            get
            {
                return BlNo + BookingNo + ForwardingNo;

            }
        }
        public string VesselCd { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string DsVoyageNo { get; set; }
        public string LdVoyageNo { get; set; }
        public string DsLdVoyageNo
        {
            get
            {
                string s = "";
                if (!string.IsNullOrWhiteSpace(DsVoyageNo))
                {
                    s = DsVoyageNo;
                }
                if (!string.IsNullOrWhiteSpace(LdVoyageNo))
                {
                    s += string.IsNullOrWhiteSpace(s) ? LdVoyageNo : " / " + LdVoyageNo;
                }
                return s;

            }
        }
        public string Remarks { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string SpecialRemarksCd { get; set; }
        public string LocationFrom { get; set; }
        public string LocationTo { get; set; }
        public string VehicleIdFromCd { get; set; }
        public string VehicleIdFromString { get; set; }
        public string VehicleIdToCd { get; set; }
        public string VehicleIdToString { get; set; }
        public string VehicleIdFromTo
        {
            get
            {
                string vehicleIdFromTo = "";
                if (OperationCd == "EI" || OperationCd == "VI" || OperationCd == "CI" || OperationCd == "PI" || OperationCd == "DS" || OperationCd == "SI")
                {
                    vehicleIdFromTo = VehicleIdToString;
                }
                else if (OperationCd == "IO" || OperationCd == "VO" || OperationCd == "CO" || OperationCd == "PO" || OperationCd == "LD" || OperationCd == "SO")
                {
                    vehicleIdFromTo = VehicleIdFromString;
                }
                return vehicleIdFromTo;

            }
        }
        public string VehicleIdFromToCd
        {
            get
            {
                string vehicleIdFromToCd = "";
                if (OperationCd == "EI" || OperationCd == "VI" || OperationCd == "CI" || OperationCd == "PI" || OperationCd == "DS" || OperationCd == "SI")
                {
                    vehicleIdFromToCd = VehicleIdToCd;
                }
                else if (OperationCd == "IO" || OperationCd == "VO" || OperationCd == "CO" || OperationCd == "PO" || OperationCd == "LD" || OperationCd == "SO")
                {
                    vehicleIdFromToCd = VehicleIdFromCd;
                }
                return vehicleIdFromToCd;
            }
        }
        public DateTime? WorkEndDt { get; set; }
        public string WorkEndDtString
        {
            get
            {
                return WorkEndDt?.ToString("yyyy/MM/dd HH:mm") ?? "";
            }
        }

        public string ForwardingNo { get; set; }
        public string? PlaCardNo { get; set; }
    }
}
