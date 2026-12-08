using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstPermission
    {
        public int PermitId { get; set; }
        public int? PortScheduleId { get; set; }
        public int? ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public int? BlId { get; set; }
        public string? BlNo { get; set; }
        public int? BookingId { get; set; }
        public string? BookingNo { get; set; }
        public int? ImpOrExp { get; set; }
        public int? EpPermitFlg { get; set; }
        public string? PermitTariffNm { get; set; }
        public DateTime? PermitDate { get; set; }
        public string? PermitNo { get; set; }
        public string? ExportDeclarationNumber { get; set; }
        public DateTime? ReExportPeriodFrom { get; set; }
        public DateTime? ReExportPeriodTo { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public int? VanCount { get; set; }
        public decimal? VanWeight { get; set; }
        public decimal? VanCapacity { get; set; }
        public int? AclCount { get; set; }
        public decimal? AclWeight { get; set; }
        public decimal? AclCapacity { get; set; }
        public int? GateOutWhetherFlg { get; set; }
        public int? DoPermitFlg { get; set; }
        public int? DoStateFlg { get; set; }
        public string? DoId { get; set; }
        public DateTime? DoDate { get; set; }
        public int? IcoltDiv { get; set; }
        public int? IcoltPermitFlg { get; set; }
        public int? IcoltStateFlg { get; set; }
        public string? IcoltPermissionNo { get; set; }
        public DateTime? IcoltPermissionDate { get; set; }
        public DateTime? IcoltPeriodFrom { get; set; }
        public DateTime? IcoltPeriodTo { get; set; }
        public int? OltCombinedStateFlg { get; set; }
        public string? OltCombinedPermissionNo { get; set; }
        public DateTime? OltCombinedPermissionDate { get; set; }
        public int? InspectionReturnStateFlg { get; set; }
        public int? FreetimeStateFlg { get; set; }
        public DateTime? FreetimeFrom { get; set; }
        public DateTime? FreetimeTo { get; set; }
        public string? FreetimePeriod { get; set; }
        public int? InspectionFeeStateFlg { get; set; }
        public int? GateOutForbidFlg { get; set; }
        public int? GateOutFeeStateFlg { get; set; }
        public int? ForcedOutStateFlg { get; set; }
        public int? DocVerificationFlg { get; set; }
        public int? ManagementFlg { get; set; }
        public DateTime? DsListDate { get; set; }
        public string? DsListNo { get; set; }
        public DateTime? LdListDate { get; set; }
        public string? LdListNo { get; set; }
        public DateTime? PickDt { get; set; }
        public DateTime? ReceptionDt { get; set; }
        public DateTime? WorkDate { get; set; }
        public DateTime? WorkFinishDate { get; set; }
        public DateTime? GateOutPlanDate { get; set; }
        public DateTime? GateOutDate { get; set; }
        public DateTime? EmplacementEntryDate { get; set; }
        public DateTime? GateInPlanDate { get; set; }
        public DateTime? GateInDate { get; set; }
        public int? EmptyGateInFlg { get; set; }
        public DateTime? DemurrageFrom { get; set; }
        public DateTime? DemurrageTo { get; set; }
        public int? DemurrageRecycleFlg { get; set; }
        public DateTime? DemurrageDt { get; set; }
        public string? PickupPlaceCd { get; set; }
        public string? TakeoffacceptanceNo { get; set; }
        public int? DeleteFlg { get; set; }
        public int? ForwardingId { get; set; }
        public string? ForwardingNo { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? OriginalOrderNo { get; set; }
        public int? NaccsProcessFlg { get; set; }
        public string? NaccsCd { get; set; }
        public DateTime? GateInReceptDate { get; set; }
        public DateTime? GateOutReceptDate { get; set; }
        public DateTime? DorDate { get; set; }
        public string? DoSendTo { get; set; }
        public string? PlacardNo { get; set; }
    }
}
