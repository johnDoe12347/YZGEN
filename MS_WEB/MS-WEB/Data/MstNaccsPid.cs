using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsPid
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Sen { get; set; } = null!;
        public string Dpr { get; set; } = null!;
        public string? Dpe { get; set; }
        public string Idt { get; set; } = null!;
        public DateTime? ProcResDt { get; set; }
        public string? NaccsErrorCd { get; set; }
        public string? Message { get; set; }
        public bool? ReSendCmpFlg { get; set; }
        public string? ProcContInfo { get; set; }
        public string? NaccsIolinkId { get; set; }
        public string? ProcTkovInfo { get; set; }
        public bool? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public DateTime? NaccsSendDt { get; set; }
    }
}
