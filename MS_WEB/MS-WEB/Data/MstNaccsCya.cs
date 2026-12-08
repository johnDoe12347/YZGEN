using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsCya
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Cno { get; set; } = null!;
        public string Dtm { get; set; } = null!;
        public string? Tim { get; set; }
        public string? Bns { get; set; }
        public string? Sen { get; set; }
        public string? Voy { get; set; }
        public string? Efg { get; set; }
        public string Ckd { get; set; } = null!;
        public string? Siz { get; set; }
        public string? Typ { get; set; }
        public string? Dch { get; set; }
        public string? Dm1 { get; set; }
        public string? Dm2 { get; set; }
        public string? Dm3 { get; set; }
        public string? Dm4 { get; set; }
        public string? Dm5 { get; set; }
        public string? Sca { get; set; }
        public string? Bok { get; set; }
        public string? Dpr { get; set; }
        public string? Rcp { get; set; }
        public string? Lpr { get; set; }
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
