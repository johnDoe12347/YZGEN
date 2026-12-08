using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtsvContainerSearch
    {
        public string? VesselId { get; set; }
        public string? OdrIdFrom { get; set; }
        public string? OdrIdTo { get; set; }
        public string? ChassisId { get; set; }
        public string? VesselownerId { get; set; }
        public string? BerthId { get; set; }
        public decimal? VesselStowageType { get; set; }
        public decimal? AlterSequenceNo { get; set; }
        public decimal? VesselBlockIndexNo { get; set; }
        public decimal? VesselBlockNo { get; set; }
        public decimal? ChassisStatus { get; set; }
        public decimal? VesselBlockStatus { get; set; }
        public decimal? VesselLinkNo { get; set; }
        public string? VesselLocation { get; set; }
        public string? DsVoyageNo { get; set; }
        public string? LdVoyageNo { get; set; }
        public string? ContainerNo { get; set; }
        public string? AlterGantryCraneId { get; set; }
        public decimal? VesselMasterSerialNo { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerSize { get; set; }
        public string? FreightStatusId { get; set; }
        public string? OperationkindCd { get; set; }
        public string? PrivateOperationkindFrom { get; set; }
        public string? PrivateOperationkindTo { get; set; }
        public string? LocationFrom { get; set; }
        public string? LocationTo { get; set; }
        public string? CargoTypeId { get; set; }
        public string? Dist { get; set; }
        public string? TranshipClassId { get; set; }
        public string? AlterCargohandlingNo { get; set; }
        public decimal? VesselStatus { get; set; }
        public decimal? VesselNcFlag { get; set; }
        public string? Pod { get; set; }
        public string? CorrectionContainerNo { get; set; }
        public string? CorrectionContainerType { get; set; }
        public decimal? TopDamageCnt { get; set; }
        public string? TopDamageInf { get; set; }
        public decimal? SideDamageCnt { get; set; }
        public string? SideDamageInf { get; set; }
        public decimal? SealSw { get; set; }
        public decimal? CustomsSw { get; set; }
        public decimal? CscPlateSw { get; set; }
    }
}
