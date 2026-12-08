using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmForwarder
    {
        public string? ForwarderCd { get; set; }
        public string? ForwarderNmJpn { get; set; }
        public string? OperatorCd { get; set; }
        public string? ForwarderNmEng { get; set; }
        public string? ForwarderAddress { get; set; }
        public string? ForwarderTel { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public int Id { get; set; }
    }
}
