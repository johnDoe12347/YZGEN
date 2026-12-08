namespace MS_WEB.Data
{
    public partial class MstNaccsCyb
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Cno { get; set; } = null!;
        public string Dtm { get; set; } = null!;
        public string? Tim { get; set; }
        public string? Sl1 { get; set; }
        public string? Sl2 { get; set; }
        public string? Sl3 { get; set; }
        public string? Sl4 { get; set; }
        public string? Sl5 { get; set; }
        public string? Sl6 { get; set; }
        public string Siz { get; set; } = null!;
        public string Typ { get; set; } = null!;
        public string? Dlv { get; set; }
        public string? Cow { get; set; }
        public string? Van { get; set; }
        public string Ctr { get; set; } = null!;
        public string? Dch { get; set; }
        public string? Dm1 { get; set; }
        public string? Dm2 { get; set; }
        public string? Dm3 { get; set; }
        public string? Dm4 { get; set; }
        public string? Dm5 { get; set; }
        public string Bln { get; set; } = null!;
        public int? BlCount { get; set; }
        public string? Olt { get; set; }
        public string? Sen { get; set; }
        public string? Snm { get; set; }
        public string? Krr { get; set; }
        public string? Dpr { get; set; }
        public string? Idt { get; set; }
        public string? Org { get; set; }
        public string? Lpr { get; set; }
        public string? Cns { get; set; }
        public string? Cnn { get; set; }
        public string? Cna { get; set; }
        public string? Cn1 { get; set; }
        public string? Cn2 { get; set; }
        public string? Cn3 { get; set; }
        public string? Cn4 { get; set; }
        public string? Cnp { get; set; }
        public string? Cnc { get; set; }
        public string? Ctl { get; set; }
        public string? Cmd { get; set; }
        public string? Hsn { get; set; }
        public string? Mrk { get; set; }
        public string? Aps { get; set; }
        public string? Put { get; set; }
        public string? Gwt { get; set; }
        public string? Wut { get; set; }
        public string? Vol { get; set; }
        public string? Vut { get; set; }
        public string? Spc { get; set; }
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
