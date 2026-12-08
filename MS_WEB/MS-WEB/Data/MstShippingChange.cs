using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstShippingChange
    {
        public int ShippingChangeId { get; set; }
        public string? OrgShippingCd { get; set; }
        public string? OrgShippingNm { get; set; }
        public string? OrgAddress { get; set; }
        public string? OrgNmOfRepresentative { get; set; }
        public string? NewShippingCd { get; set; }
        public string? NewShippingNm { get; set; }
        public string? NewAddress { get; set; }
        public string? NewNmOfRepresentative { get; set; }
        public DateTime? PrintingDt { get; set; }
        public string? PrintingUserCd { get; set; }
        public string? NoticeNo { get; set; }
        public int? FinishedFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
