using MS_WEB.Data;

namespace MS_WEB.Pages.MS094
{
    public class CommonDataForGridView
    {
        public CommonDataForGridView(MsmCommon common)
        {
            CommonDiv = common.CommonDiv;
            CommonCd = common.CommonCd;
            Value1 = common.Value1;
            Value2 = common.Value2;
            Value3 = common.Value3;
            Value4 = common.Value4;
            Value5 = common.Value5;
            DeleteFlg = common.DeleteFlg;
            UpdateDt = common.UpdateDt;
        }

        public CommonDataForGridView() { }

        public string CommonDiv { get; set; }
        public string CommonCd { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public string Value3 { get; set; }
        public string Value4 { get; set; }
        public string Value5 { get; set; }
        public int? DeleteFlg { get; set; } = 0;
        public DateTime? UpdateDt { get; set; }

        public CommonDataForGridView Clone()
        {
            return new CommonDataForGridView
            {
                CommonDiv = this.CommonDiv,
                CommonCd = this.CommonCd,
                Value1 = this.Value1,
                Value2 = this.Value2,
                Value3 = this.Value3,
                Value4 = this.Value4,
                Value5 = this.Value5,
                DeleteFlg = this.DeleteFlg,
                UpdateDt = this.UpdateDt
            };
        }

        public MsmCommon ConvertToMsmCommon()
        {
            return new MsmCommon
            {
                CommonDiv = this.CommonDiv,
                CommonCd = this.CommonCd,
                Value1 = this.Value1,
                Value2 = this.Value2,
                Value3 = this.Value3,
                Value4 = this.Value4,
                Value5 = this.Value5,
                DeleteFlg = this.DeleteFlg,
                UpdateDt = this.UpdateDt
            };
        }
    }
}
