using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstForwarding
    {
        public int ForwardingId { get; set; }
        public string? ForwardingNo { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public string? VoyageNo { get; set; }
        public int? ForwardingDiv { get; set; }
        public string? ForwardingFrom { get; set; }
        public string? ForwardingTo { get; set; }
        public DateTime? ForwardingDate { get; set; }
        public string? DsServiceCd { get; set; }
        public string? LdServiceCd { get; set; }
        public string? Remarks { get; set; }
        public string? RemarksAdd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
