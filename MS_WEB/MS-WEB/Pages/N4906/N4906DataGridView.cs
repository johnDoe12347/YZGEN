using MS_WEB.Data;

namespace MS_WEB.Pages.N4906
{
    public class N4906DataGridView
    {
        public N4906DataGridView() { }

        public N4906DataGridView(MstPortschedule mstPortschedule, MsmVessel vessel)
        {
            CallSign = mstPortschedule?.CallSign;
            VesselNmEng = vessel.VesselNmEng?.Length > 35 ? vessel.VesselNmEng?.Substring(0, 35) : vessel.VesselNmEng;
            Eta = mstPortschedule?.Eta;
            ScheduledStartDate = mstPortschedule?.Eta;
        }

        private string ConvertCommodityNmEng(string CommodityNmEng)
        {
            if (string.IsNullOrWhiteSpace(CommodityNmEng))
                return "EMPTY CONTANINER";
            else
                return CommodityNmEng.Length > 70 ? CommodityNmEng.Substring(0, 70) : CommodityNmEng;
        }

        public N4906DataGridView(MstPortschedule mstPortschedule, MsmVessel vessel,MstBooking booking,int reqGroupId,int cnrCount)
        {
            CallSign = mstPortschedule?.CallSign;
            VesselNmEng = vessel.VesselNmEng?.Length > 35 ? vessel.VesselNmEng?.Substring(0, 35) : vessel.VesselNmEng;
            Eta = mstPortschedule?.Eta;
            ScheduledStartDate = mstPortschedule?.Eta;
            ReqGroupId = reqGroupId;
            CnrCount = cnrCount;
            Arh = booking?.FinalDestinationCd;
            CommodityNmEng = ConvertCommodityNmEng(booking?.CommodityNmEng);
            Quantity = booking?.Quantity != null ? Convert.ToInt32(booking?.Quantity) : 0;
            PackageCd = booking?.PackageCd;
            CargoWeight = booking?.CargoWeight != null ? booking.CargoWeight.ToString() : booking?.Measurement.ToString();
            CargoWeightUnit = !string.IsNullOrWhiteSpace(booking?.CargoWeightUnit) ? booking.CargoWeightUnit?.ToString() : booking?.MeasurementUnit?.ToString();
        }

        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string MaritimeAndAir { get; set; } = "S";
        public string GovernmentOffice { get; set; } = "1A";
        public string CompanyName { get; set; } = "J";
        public string PurposeOfTransportation { get; set; } = "POS";
        public string? CallSign { get; set; }
        public string? VesselNmEng { get; set; }
        public DateTime? Eta { get; set; }
        public string CommodityNmEng { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public string? CargoWeight { get; set; }
        public string? CargoWeightUnit { get; set; }
        public string? PermitNo { get; set; }
        public string Eyn { get; set; }
        public string ShippingPort { get; set; } = "JPTYO";
        public DateTime? ScheduledStartDate { get; set; }
        public DateTime? ScheduledEndDate { get; set; }
        public string ShipmentBerth { get; set; }
        public string Spr { get; set; }
        public string Tus { get; set; }
        public string Arh { get; set; }
        public DateTime? SystemDateTime { get; set; }
        public int CnrCount { get; set; }

        public MstNaccsDcc ConvertToMstNaccsDCC(string operatorCd)
        {
            return new MstNaccsDcc
            {
                ReqId = ReqId,
                ReqGroupId = ReqGroupId,
                OperatorCd = operatorCd,
                NaccsCd = "DCC",
                Sas = MaritimeAndAir,
                Skc = GovernmentOffice,
                Jth = CompanyName,
                Lvc = CallSign,
                Spn = VesselNmEng,
                Ind = Eta != null ? Eta?.ToString("yyyyMMdd") : SystemDateTime?.ToString("yyyyMMdd"),
                Umc = PurposeOfTransportation,
                Eyn = Eyn,
                Ukd = ScheduledStartDate?.ToString("yyyyMMdd"),
                Usd = ScheduledEndDate?.ToString("yyyyMMdd"),
                Dpc = ShippingPort,
                Dbc = ShipmentBerth,
                Hin = CommodityNmEng,
                Ksu = Quantity?.ToString(),
                Ntc = PackageCd,
                Qua = CargoWeight?.ToString(),
                Stc = CargoWeightUnit,
                Spr = Spr,
                Tus = Tus,
                Ysn = PermitNo?.Length > 10 ? PermitNo?.Substring(0, 10) : PermitNo,
                CnrCount = CnrCount,
                NaccsSendDt = DateTime.Now,
                LastUpdatedByCd = "DCC_UI",
                Arh = Arh,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
