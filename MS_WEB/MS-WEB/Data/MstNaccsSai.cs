using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNaccsSai
    {
        public int ReqId { get; set; }
        public int ReqGroupId { get; set; }
        public string OperatorCd { get; set; } = null!;
        public string NaccsCd { get; set; } = null!;
        public string Bln { get; set; } = null!;
        public string Rsn { get; set; } = null!;
        public string? Olt { get; set; }
        public string? Dtm { get; set; }
        public string? Tim { get; set; }
        public string Sen { get; set; } = null!;
        public string? Snm { get; set; }
        public string Dpr { get; set; } = null!;
        public string Idt { get; set; } = null!;
        public string? Lpr { get; set; }
        public string? Dst { get; set; }
        public string? Dsn { get; set; }
        public string? Shs { get; set; }
        public string? Shn { get; set; }
        public string? Sha { get; set; }
        public string? Sh1 { get; set; }
        public string? Sh2 { get; set; }
        public string? Sh3 { get; set; }
        public string? Sh4 { get; set; }
        public string? Shp { get; set; }
        public string? Shc { get; set; }
        public string? Sht { get; set; }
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
        public string Cmd { get; set; } = null!;
        public string? Hsn { get; set; }
        public string Mrk { get; set; } = null!;
        public string Aps { get; set; } = null!;
        public string Put { get; set; } = null!;
        public string Gwt { get; set; } = null!;
        public string Wut { get; set; } = null!;
        public string Nwt { get; set; } = null!;
        public string Nwu { get; set; } = null!;
        public string? Vol { get; set; }
        public string? Vut { get; set; }
        public string? Org { get; set; }
        public string? Krr { get; set; }
        public string? Krs { get; set; }
        public string? Krd { get; set; }
        public string? Nte { get; set; }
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
