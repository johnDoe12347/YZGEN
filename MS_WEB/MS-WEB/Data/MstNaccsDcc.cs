using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsDcc
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Sas { get; set; } = null!;
        public string? Skc { get; set; }
        public string Jth { get; set; } = null!;
        public string Lvc { get; set; } = null!;
        public string? Spn { get; set; }
        public string Ind { get; set; } = null!;
        public string Umc { get; set; } = null!;
        public string? Eyn { get; set; }
        public string Ukd { get; set; } = null!;
        public string? Usd { get; set; }
        public string Dpc { get; set; } = null!;
        public string? Dbc { get; set; }
        public string Arh { get; set; } = null!;
        public string? Arw { get; set; }
        public string Hin { get; set; } = null!;
        public string? Ksu { get; set; }
        public string? Ntc { get; set; }
        public string? Qua { get; set; }
        public string? Stc { get; set; }
        public string? Spr { get; set; }
        public string? Tus { get; set; }
        public string? Ysn { get; set; }
        public string? Drc { get; set; }
        public int? CnrCount { get; set; }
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
