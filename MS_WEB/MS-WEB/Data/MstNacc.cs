using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstNacc
    {
        public int NaccsId { get; set; }
        public int? NaccsType { get; set; }
        public string? NaccsFolder { get; set; }
        public string? NaccsSendFile { get; set; }
        public string? NaccsReceiveFile { get; set; }
        public string? NaccsErrorCd { get; set; }
        public string? Message { get; set; }
        public int? SendrequestFlag { get; set; }
        public int? PortScheduleId { get; set; }
        public int? ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public int? BlId { get; set; }
        public string? BlNo { get; set; }
        public int? BookingId { get; set; }
        public string? BookingNo { get; set; }
        public string? ShippingCd { get; set; }
        public int? WorkScheduleId { get; set; }
        public DateTime? ProcessTime { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
