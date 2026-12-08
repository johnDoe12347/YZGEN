namespace MS_WEB.Data
{
    public partial class MstNaccsImi
    {
        public int ReqId { get; set; }
        public string ReqGroupId { get; set; }
        public string OperatorCd { get; set; }
        public string NaccsCd { get; set; }
        public string Kbn { get; set; }
        public string Sen { get; set; }
        public string Dpr { get; set; }
        public string? Eda { get; set; }
        public string? Sca { get; set; }
        public string? Cyc { get; set; }
        public string? Bln { get; set; }
        public DateTime? NaccsSendDt { get; set; }
        public DateTime? ProcResDt { get; set; }
        public string? NaccsErrorCd { get; set; }
        public string? Message { get; set; }
        public int? ReSendCmpFlg { get; set; }
        public string? ProcContInfo { get; set; }
        public string? NaccsIoLinkId { get; set; }
        public string? ProcTkovInfo { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
