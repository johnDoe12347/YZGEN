using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstInspection
    {
        public int InspectionId { get; set; }
        public int? PortScheduleId { get; set; }
        public int? ContainerInfoId { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? ShippingCd { get; set; }
        public string? ShippingNmJpn { get; set; }
        public string? VesselCd { get; set; }
        public string? VesselNmJpn { get; set; }
        public int? ImpOrExp { get; set; }
        public string? VoyageNo { get; set; }
        public string? InspectionCd { get; set; }
        public string? InspectionNm { get; set; }
        public int? InspectionContentsDiv { get; set; }
        public int? WithoutReturnFlg { get; set; }
        public int? InspectionCompletionFlg { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? InspectionStartDt { get; set; }
        public DateTime? InspectionCompletionDate { get; set; }
        public DateTime? InspectionEndDt { get; set; }
        public DateTime? TakeOutStartDate { get; set; }
        public DateTime? TakeOutEndDate { get; set; }
        public string? SamplePermitNo { get; set; }
        public int? ContinuationInspectionFlg { get; set; }
        public string? Remarks { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public string? NaccsCd { get; set; }
    }
}
