using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsFtr
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Mdc { get; set; } = null!;
        public string? Hzt { get; set; }
        public string? Vec { get; set; }
        public string? Kon { get; set; }
        public string? Scc { get; set; }
        public string? Ind { get; set; }
        public string? Lcd { get; set; }
        public string? B1 { get; set; }
        public string? B2 { get; set; }
        public string? B3 { get; set; }
        public string? B4 { get; set; }
        public string? B5 { get; set; }
        public string? B6 { get; set; }
        public string? B7 { get; set; }
        public string? B8 { get; set; }
        public string? B9 { get; set; }
        public string? B10 { get; set; }
        public string? B11 { get; set; }
        public string? B12 { get; set; }
        public string? B13 { get; set; }
        public string? B14 { get; set; }
        public string? B15 { get; set; }
        public string? B16 { get; set; }
        public string? B17 { get; set; }
        public string? B18 { get; set; }
        public string? B19 { get; set; }
        public string? B20 { get; set; }
        public string? I1 { get; set; }
        public string? I2 { get; set; }
        public string? I3 { get; set; }
        public string? I4 { get; set; }
        public string? I5 { get; set; }
        public string? I6 { get; set; }
        public string? I7 { get; set; }
        public string? I8 { get; set; }
        public string? I9 { get; set; }
        public string? I10 { get; set; }
        public string? I11 { get; set; }
        public string? I12 { get; set; }
        public string? I13 { get; set; }
        public string? I14 { get; set; }
        public string? I15 { get; set; }
        public string? I16 { get; set; }
        public string? I17 { get; set; }
        public string? I18 { get; set; }
        public string? I19 { get; set; }
        public string? I20 { get; set; }
        public int CnrCount { get; set; }
        public int BlCount { get; set; }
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
