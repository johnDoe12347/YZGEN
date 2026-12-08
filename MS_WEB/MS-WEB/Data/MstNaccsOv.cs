using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsOv
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Vec { get; set; } = null!;
        public string? Vna { get; set; }
        public string? Apz { get; set; }
        public string Bec { get; set; } = null!;
        public string Pac { get; set; } = null!;
        public string Lsc { get; set; } = null!;
        public string Tkd { get; set; } = null!;
        public string Tkt { get; set; } = null!;
        public string Tsd { get; set; } = null!;
        public string Tst { get; set; } = null!;
        public string Hin { get; set; } = null!;
        public string Qua { get; set; } = null!;
        public string Stc { get; set; } = null!;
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
