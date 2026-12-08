using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS070
{
    public class VesselDataForGridView
    {
        public VesselDataForGridView(MsmVessel vessel, MsmShippingLine shippingLine)
        {
            VesselCd = vessel.VesselCd;
            VesselNmEng = vessel.VesselNmEng;
            VesselNmJpn = vessel.VesselNmJpn;
            VesselRnEng = vessel.VesselRnEng;
            CallSign = vessel.CallSign;
            ImoNo = vessel.ImoNo;
            Nationality = vessel.Nationality;
            ShippingCd = vessel.ShippingCd;
            BackColor = vessel.BackColor;
            TextColor = vessel.TextColor;
            Length = vessel.Length;
            BowToBridge = vessel.BowToBridge;
            GrossTonnage = vessel.GrossTonnage;
            PureTonnage = vessel.PureTonnage;
            IsInnerVessel = vessel.InnerFlg.GetValueOrDefault() == 1;
            DeleteFlg = vessel.DeleteFlg;
            TextWithBackgroundColor = "Text";

            if (shippingLine != null)
            {
                _shippingLineBackColor = shippingLine.BackColor;
                _shippingLineTextColor = shippingLine.TextColor;
            }
        }

        public VesselDataForGridView() { }

        public string VesselCd { get; set; } = "";
        public string? VesselNmEng { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VesselRnEng { get; set; }
        public string? CallSign { get; set; }
        public string? ImoNo { get; set; }
        public string? Nationality { get; set; }
        public string? ShippingCd { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public decimal? Length { get; set; }
        public decimal? BowToBridge { get; set; }
        public int? GrossTonnage { get; set; }
        public int? PureTonnage { get; set; }
        public bool IsInnerVessel { get; set; } = false;
        public int? DeleteFlg { get; set; } = 0;
        public string TextWithBackgroundColor { get; set; }

        public VesselDataForGridView Clone()
        {
            return new VesselDataForGridView
            {
                VesselCd = this.VesselCd,
                VesselNmEng = this.VesselNmEng,
                VesselNmJpn = this.VesselNmJpn,
                VesselRnEng = this.VesselRnEng,
                CallSign = this.CallSign,
                ImoNo = this.ImoNo,
                Nationality = this.Nationality,
                ShippingCd = this.ShippingCd,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                Length = this.Length,
                BowToBridge = this.BowToBridge,
                GrossTonnage = this.GrossTonnage,
                PureTonnage = this.PureTonnage,
                IsInnerVessel = this.IsInnerVessel,
                ShippingLineBackColor = this.ShippingLineBackColor,
                ShippingLineTextColor = this.ShippingLineTextColor,
                DeleteFlg = this.DeleteFlg
            };
        }

        public string ShippingLineBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineBackColor) ? DefaultColor.BackColor : _shippingLineBackColor;
            }
            set
            {
                _shippingLineBackColor = value;
            }
        }
        private string? _shippingLineBackColor;

        public string ShippingLineTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineTextColor) ? DefaultColor.TextColor : _shippingLineTextColor;
            }
            set
            {
                _shippingLineTextColor = value;
            }
        }
        private string? _shippingLineTextColor;

        public MsmVessel ConvertToMsmVessel(string userName)
        {
            return new MsmVessel
            {
                VesselCd = this.VesselCd,
                VesselNmEng = this.VesselNmEng,
                VesselNmJpn = this.VesselNmJpn,
                VesselRnEng = this.VesselRnEng,
                CallSign = this.CallSign,
                ImoNo = this.ImoNo,
                Nationality = this.Nationality,
                ShippingCd = this.ShippingCd,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                Length = this.Length,
                BowToBridge = this.BowToBridge,
                GrossTonnage = this.GrossTonnage,
                PureTonnage = this.PureTonnage,
                InnerFlg = this.IsInnerVessel == true ? 1 : 0,
                DeleteFlg = this.DeleteFlg,
                LastUpdatedByCd = userName
            };
        }
    }
}
