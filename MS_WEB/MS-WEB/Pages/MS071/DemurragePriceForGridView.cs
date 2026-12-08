using MS_WEB.Data;

namespace MS_WEB.Pages.MS071
{
    public class DemurragePriceForGridView
    {
        public int Id { get; set; }
        public string? PresetName { get; set; }
        public string? RoutesCd { get; set; }
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public int ApplicableLimitDays { get; set; }
        public int UnitPrice { get; set; }
        public int DeleteFlg { get; set; }


        public DemurragePriceForGridView() { }

        public DemurragePriceForGridView(MsmDemurragePrice demurragePrice)
        {
            Id = demurragePrice.Id;
            PresetName = demurragePrice.PresetName;
            RoutesCd = demurragePrice.RoutesCd;
            ContainerSize = demurragePrice.ContainerSize;
            ContainerType = demurragePrice.ContainerType;
            ApplicableLimitDays = demurragePrice.ApplicableLimitDays;
            UnitPrice = demurragePrice.UnitPrice;
            DeleteFlg = demurragePrice.DeleteFlg;
        }

        public DemurragePriceForGridView Clone()
        {
            return new DemurragePriceForGridView
            {
                Id = this.Id,
                PresetName = this.PresetName,
                RoutesCd = this.RoutesCd,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ApplicableLimitDays = this.ApplicableLimitDays,
                UnitPrice = this.UnitPrice,
                DeleteFlg = this.DeleteFlg
            };
        }

        public MsmDemurragePrice ConvertToMsmDemurragePrice()
        {
            return new MsmDemurragePrice
            {
                Id = this.Id,
                PresetName = this.PresetName,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ApplicableLimitDays = this.ApplicableLimitDays,
                UnitPrice = this.UnitPrice,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
