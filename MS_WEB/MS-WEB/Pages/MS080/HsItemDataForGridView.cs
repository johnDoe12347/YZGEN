using MS_WEB.Data;

namespace MS_WEB.Pages.MS080
{
    public class HsItemDataForGridView
    {
        public HsItemDataForGridView(MsmHsItem msmHsItem)
        {
            HsCd = msmHsItem.HsCd;
            CommodityNmJpn = msmHsItem.CommodityNmJpn;
            CommodityNmEng = msmHsItem.CommodityNmEng;
            LastUpdatedByCd = msmHsItem.LastUpdatedByCd;
            DeleteFlg = msmHsItem.DeleteFlg;
        }

        public HsItemDataForGridView() { }

        public string HsCd { get; set; } = null!;
        public string? CommodityNmEng { get; set; }
        public string? CommodityNmJpn { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public int? DeleteFlg { get; set; }

        public HsItemDataForGridView Clone()
        {
            return new HsItemDataForGridView
            {
                HsCd = this.HsCd,
                CommodityNmJpn = this.CommodityNmJpn,
                CommodityNmEng = this.CommodityNmEng,
                LastUpdatedByCd = this.LastUpdatedByCd,
                DeleteFlg = this.DeleteFlg
            };
        }

        public MsmHsItem ConvertToMsmHsItem()
        {
            return new MsmHsItem
            {
                HsCd = this.HsCd,
                CommodityNmJpn = this.CommodityNmJpn,
                CommodityNmEng = this.CommodityNmEng,
                LastUpdatedByCd = this.LastUpdatedByCd,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
