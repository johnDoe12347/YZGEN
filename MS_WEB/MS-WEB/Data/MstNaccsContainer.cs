using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsContainer
    {
        public int LinkId { get; set; }
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string? Cno { get; set; }
        public string? Efg { get; set; }
        public string? Se1 { get; set; }
        public string? Se2 { get; set; }
        public string? Se3 { get; set; }
        public string? Se4 { get; set; }
        public string? Se5 { get; set; }
        public string? Se6 { get; set; }
        public string? Siz { get; set; }
        public string? Typ { get; set; }
        public string? Dlv { get; set; }
        public string? Cow { get; set; }
        public string? Van { get; set; }
        public string? Ctr { get; set; }
        public string? Dch { get; set; }
        public string? Bln { get; set; }
        public string? Dm1 { get; set; }
        public string? Dm2 { get; set; }
        public string? Dm3 { get; set; }
        public string? Dm4 { get; set; }
        public string? Dm5 { get; set; }
        public string? Ftd { get; set; }
        public string? Bkn { get; set; }
        public string? Blk { get; set; }
        public string? Nol { get; set; }
        public string? Jpn { get; set; }
        public string? Cmd { get; set; }
        public bool? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
