using MS_WEB.Data;

namespace MS_WEB.Pages.MS076
{
    public class CommonChangeDataForGridView
    {
        public CommonChangeDataForGridView(MsmCommonChange commonChange)
        {
            CommonDiv = commonChange.CommonDiv;
            CommonCd = commonChange.CommonCd;
            Value1 = commonChange.Value1;
            Value2 = commonChange.Value2;
            Value3 = commonChange.Value3;
            Value4 = commonChange.Value4;
            Value5 = commonChange.Value5;
            DeleteFlg = commonChange.DeleteFlg;
            UpdateDt = commonChange.UpdateDt;
        }

        public CommonChangeDataForGridView() { }

        public string CommonDiv { get; set; }
        public string CommonCd { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
        public string Value3 { get; set; }
        public string Value4 { get; set; }
        public string Value5 { get; set; }
        public int? DeleteFlg { get; set; } = 0;
        public DateTime? UpdateDt { get; set; }
        public string LastUpdatedByCd { get; set; }

        public CommonChangeDataForGridView Clone()
        {
            return new CommonChangeDataForGridView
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

        public MsmCommonChange ConvertToMsmCommonChange(string userName)
        {
            return new MsmCommonChange
            {
                CommonDiv = this.CommonDiv,
                CommonCd = this.CommonCd,
                Value1 = this.Value1,
                Value2 = this.Value2,
                Value3 = this.Value3,
                Value4 = this.Value4,
                Value5 = this.Value5,
                DeleteFlg = this.DeleteFlg,
                UpdateDt = this.UpdateDt,
                LastUpdatedByCd = userName
            };
        }
    }
}
