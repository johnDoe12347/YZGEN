using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsvCpcWorkList2
    {
        public string? OdrId { get; set; }
        public string? OdrIdFrom { get; set; }
        public string? OdrIdTo { get; set; }
        public decimal? CargohandringIssueClass { get; set; }
        public string? GroupId { get; set; }
        public decimal? FromVehicleStatusCd { get; set; }
        public string? ReeferClass { get; set; }
        public decimal? ToVehicleStatusCd { get; set; }
        public decimal? PowersupplyFromSw { get; set; }
        public decimal? PowersupplyToSw { get; set; }
        public decimal? OvertimeSw { get; set; }
        public decimal? PlanningGroupNo { get; set; }
        public string? VehicleIdFrom { get; set; }
        public string? VehicleIdTo { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerSize { get; set; }
        public string? FreightStatusId { get; set; }
        public string? OperationkindCd { get; set; }
        public string? PrivateOperationkindFrom { get; set; }
        public string? PrivateOperationkindTo { get; set; }
        public string? LocationFrom { get; set; }
        public string? LocationTo { get; set; }
        public string? PlacardNo { get; set; }
        public string? VesselLocation { get; set; }
        public string? VesselId { get; set; }
        public string? DsVoyageNo { get; set; }
        public string? LdVoyageNo { get; set; }
        public string? AlterCargohandlingNo { get; set; }
        public string? Dist { get; set; }
        public string? TranshipClassId { get; set; }
        public string? VesselownerId { get; set; }
        public string? BerthId { get; set; }
        public decimal? SequenceNo { get; set; }
        public decimal? ChassisStatus { get; set; }
        public string? ChassisId { get; set; }
        public decimal? ChassisAllocateCd { get; set; }
        public decimal? WashInFlg { get; set; }
        public decimal? VegetableInspectionKbn { get; set; }
        public string? FfContainreNo { get; set; }
        public decimal? RepairFlg { get; set; }
        public string? VehicleOperatorFrom { get; set; }
        public string? VehicleOperatorTo { get; set; }
        public string? StartDt { get; set; }
        public DateTime? IssueTime { get; set; }
    }
}
