using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsCcx
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string? Cgo { get; set; }
        public string? Cno { get; set; }
        public string? Spc { get; set; }
        public string? Dch { get; set; }
        public string? Dm1 { get; set; }
        public string? Dm2 { get; set; }
        public string? Dm3 { get; set; }
        public string? Dm4 { get; set; }
        public string? Dm5 { get; set; }
        public string? Sel1 { get; set; }
        public string? Sel2 { get; set; }
        public string? Sel3 { get; set; }
        public string? Sel4 { get; set; }
        public string? Sel5 { get; set; }
        public string? Sel6 { get; set; }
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
