using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsCcl
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Sen { get; set; } = null!;
        public string Sna { get; set; } = null!;
        public string Lpr { get; set; } = null!;
        public string Voy { get; set; } = null!;
        public DateTime? NaccsSendDt { get; set; }
        public DateTime? ProcResDt { get; set; }
        public string NaccsErrorCd { get; set; } = null!;
        public string Message { get; set; } = null!;
        public int? ReSendCmpFlg { get; set; }
        public string ProcContInfo { get; set; } = null!;
        public string NaccsIolinkId { get; set; } = null!;
        public string ProcTkovInfo { get; set; } = null!;
        public int? DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; } = null!;
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
