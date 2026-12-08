using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsDca
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Rno1 { get; set; } = null!;
        public string Ard1 { get; set; } = null!;
        public string Arh1 { get; set; } = null!;
        public string? Arw1 { get; set; }
        public string? Acc1 { get; set; }
        public string? Rno2 { get; set; }
        public string? Ard2 { get; set; }
        public string? Arh2 { get; set; }
        public string? Arw2 { get; set; }
        public string? Acc2 { get; set; }
        public string? Rno3 { get; set; }
        public string? Ard3 { get; set; }
        public string? Arh3 { get; set; }
        public string? Arw3 { get; set; }
        public string? Acc3 { get; set; }
        public string? Rno4 { get; set; }
        public string? Ard4 { get; set; }
        public string? Arh4 { get; set; }
        public string? Arw4 { get; set; }
        public string? Acc4 { get; set; }
        public string? Rno5 { get; set; }
        public string? Ard5 { get; set; }
        public string? Arh5 { get; set; }
        public string? Arw5 { get; set; }
        public string? Acc5 { get; set; }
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
