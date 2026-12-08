using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstEdiMonitor
    {
        public int MessegeId { get; set; }
        public string? EdiType { get; set; }
        public string? SendFile { get; set; }
        public string? ReceiveFile { get; set; }
        public bool? Error { get; set; }
        public string? Message { get; set; }
        public string? OperatorCd { get; set; }
        public int? ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public DateTime? ProcessTime { get; set; }
        public int? DisplayFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
