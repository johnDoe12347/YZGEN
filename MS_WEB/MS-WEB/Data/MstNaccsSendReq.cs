using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsSendReq
    {
        public int ReqId { get; set; }
        public string? OperatorCd { get; set; }
        public string? NaccsCd { get; set; }
        public int? StatFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
