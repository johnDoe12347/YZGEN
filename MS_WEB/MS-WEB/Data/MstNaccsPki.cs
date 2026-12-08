using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsPki
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Sdt { get; set; } = null!;
        public string? Stm { get; set; }
        public string Edt { get; set; } = null!;
        public string? Etm { get; set; }
        public string Sen { get; set; } = null!;
        public string Dpr { get; set; } = null!;
        public string? Eda { get; set; }
        public string? Plc { get; set; }
        public string? Brt { get; set; }
        public string Dcn { get; set; } = null!;
        public string? Ovr { get; set; }
        public string Sca1 { get; set; } = null!;
        public string? Sca2 { get; set; }
        public string? Sca3 { get; set; }
        public string? Sca4 { get; set; }
        public string? Sca5 { get; set; }
        public string? Sca6 { get; set; }
        public string? Sca7 { get; set; }
        public string? Sca8 { get; set; }
        public string? Sca9 { get; set; }
        public string? Sca10 { get; set; }
        public string? Sca11 { get; set; }
        public string? Sca12 { get; set; }
        public string? Sca13 { get; set; }
        public string? Sca14 { get; set; }
        public string? Sca15 { get; set; }
        public string? Sca16 { get; set; }
        public string? Sca17 { get; set; }
        public string? Sca18 { get; set; }
        public string? Sca19 { get; set; }
        public string? Sca20 { get; set; }
        public string? ListNo { get; set; }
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
