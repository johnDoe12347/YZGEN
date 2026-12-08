using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsDcl01
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string? Tno { get; set; }
        public string Sen { get; set; } = null!;
        public string Dpr { get; set; } = null!;
        public string? Eda { get; set; }
        public string Sca { get; set; } = null!;
        public string Cyc { get; set; } = null!;
        public string? Brt { get; set; }
        public string? Cmc { get; set; }
        public string? Cmn { get; set; }
        public string? Cma { get; set; }
        public int CnrCount { get; set; }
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
