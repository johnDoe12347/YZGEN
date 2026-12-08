using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS007
{
    public class BlForGridView
    {
        public int BlId { get; set; }
        public string? BlNo { get; set; }
        public string? ShippingCd { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? CommodityNmJpn { get; set; }
        public string? ForwarderCd { get; set; }
        public string? Pol { get; set; }
        public decimal? CargoWeight { get; set; }
        public decimal? Measurement { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? MeasurementUnitName { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public string? PackageCdName { get; set; }
        public string ShippingCdBackColor { get; set; }
        public string ShippingCdTextColor { get; set; }


        public BlForGridView() { }
        public BlForGridView(MstBl mstBl, MsmShippingLine msmShippingLine, List<MsmCommon> packageCdNameList)
        {
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo;
            ShippingCd = mstBl.ShippingCd;
            ConsigneeNm = mstBl.ConsigneeNm;
            CommodityNmJpn = mstBl.CommodityNmJpn;
            ForwarderCd = mstBl.ForwarderCd;
            Pol = mstBl.Pol;
            CargoWeight = mstBl.CargoWeight;
            Measurement = mstBl.Measurement;
            MeasurementUnit = mstBl.MeasurementUnit;
            MeasurementUnitName = MeasurementUnitRange.Parse(mstBl.MeasurementUnit).UnitName;
            Quantity = mstBl.Quantity;
            PackageCd = mstBl.PackageCd;
            PackageCdName = packageCdNameList.FindByPackageCd(PackageCd).Value1;

            if (msmShippingLine != null)
            {
                ShippingCdTextColor = string.IsNullOrWhiteSpace(msmShippingLine.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
                ShippingCdBackColor = string.IsNullOrWhiteSpace(msmShippingLine.BackColor) ? DefaultColor.DisabledColor : msmShippingLine.BackColor;
            }
            else
            {
                ShippingCdTextColor = DefaultColor.TextColor;
                ShippingCdBackColor = DefaultColor.DisabledColor;
            }
        }
    }
}
