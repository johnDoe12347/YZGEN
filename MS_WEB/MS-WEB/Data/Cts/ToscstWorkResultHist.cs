using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstWorkResultHist
    {
        public long Seq { get; set; }
        public string? OdrId { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string? GrossWeight { get; set; }
        public string? CargoTypeId { get; set; }
        public string? SetReeferTemp { get; set; }
        public DateTime? WorkCreationDt { get; set; }
        public string? RequestingAgencyCd { get; set; }
        public string OperationkindCd { get; set; } = null!;
        public string LocationFrom { get; set; } = null!;
        public string LocationTo { get; set; } = null!;
        public string? PlacardNo { get; set; }
        public string BerthId { get; set; } = null!;
        public string? BerthIdFrom { get; set; }
        public string? BerthIdTo { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string? ShiftReasonCd { get; set; }
        public string? VesselId { get; set; }
        public string? Pod { get; set; }
        public string? DsVoyageNo { get; set; }
        public string? LdVoyageNo { get; set; }
        public string? VesselLocation { get; set; }
        public string? VehicleIdFrom { get; set; }
        public string? VehicleIdTo { get; set; }
        public string? ChassisId { get; set; }
        public DateTime? VehicleWorkStartFromDt { get; set; }
        public DateTime? VehicleWorkEndFromDt { get; set; }
        public DateTime? VehicleWorkStartToDt { get; set; }
        public DateTime? VehicleWorkEndToDt { get; set; }
        public string? AlterGantryCraneId { get; set; }
        public int? AlterSequenceNo { get; set; }
        public string? AlterCargohandlingNo { get; set; }
        public string? TranshipClassId { get; set; }
        public string? ContainerNoTo { get; set; }
        public string? ContainerSizeFrom { get; set; }
        public string? ContainerSizeTo { get; set; }
        public string? ContainerTypeFrom { get; set; }
        public string? ContainerTypeTo { get; set; }
        public string? SealNumber1NmFrom { get; set; }
        public string? SealNumber1NmTo { get; set; }
        public string? SealNumber2NmFrom { get; set; }
        public string? SealNumber2NmTo { get; set; }
        public string? SealNumber3NmFrom { get; set; }
        public string? SealNumber3NmTo { get; set; }
        public string? VesselownerId { get; set; }
        public string? FreightStatusId { get; set; }
        public string? ContainerOriginalSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerOriginalHeight { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
