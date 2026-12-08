namespace MS_WEB.Data
{
    public partial class MstNaccsClr
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Lfd { get; set; } = null!;
        public string Knd { get; set; } = null!;
        public string? Lno { get; set;}
        public string? Cdt { get; set; }
        public string? Sen { get; set; }
        public string? Sna { get; set; }
        public string? Lpr { get; set; }
        public string? Voy { get; set; }
        public string? Plc { get; set; }
        public string? Brt { get; set; }
        public string? Cmc { get; set; }
        public string? Cmn { get; set; }
        public string? Cma { get; set; }
        public string? Ovr { get; set; }
        public int? CnrCount { get; set; }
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
