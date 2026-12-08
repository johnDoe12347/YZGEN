using System;
using System.Collections.Generic;
using System.Text;

namespace MsExInvLinkage
{
    internal class YotWorkResult : DbTableBase
    {
        public int OrderId { get; set; }
        public int? WorkScheduleId { get; set; }
        public string ContainerNo { get; set; }
        public int? ContainerInfoId { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public decimal? GrossWeight { get; set; }
        public string FreightformCd { get; set; }
        public DateTime? WorkStartDt { get; set; }
        public DateTime? WorkEndDt { get; set; }
        public string RequestingAgencyCd { get; set; }
        public string OperationCd { get; set; }
        public string WorkPriority { get; set; }
        public string LocationFrom { get; set; }
        public string LocationTo { get; set; }
        public string ChassisAllocateCd { get; set; }
        public string BerthCd { get; set; }
        public string OperatorCd { get; set; }
        public string SpecialRemarksCd { get; set; }
        public int? PlacardNo { get; set; }
        public string VesselCd { get; set; }
        public string BookingNo { get; set; }
        public string BlNo { get; set; }
        public string Pod { get; set; }
        public string DsVoyageNo { get; set; }
        public string LdVoyageNo { get; set; }
        public string VehicleIdFrom { get; set; }
        public string VehicleIdTo { get; set; }
        public string SetReeferTemp { get; set; }
        public int? PowersupplyFromSw { get; set; }
        public int? PowersupplyToSw { get; set; }
        public int? OvertimeSw { get; set; }
        public int? WashInFlg { get; set; }
        public int? InspectionId { get; set; }
        public string FfContainreNo { get; set; }
        public int? RepairFlg { get; set; }
        public string WorkStateCd { get; set; }
        public string CargohandringIssueClass { get; set; }
        public DateTime? WorkIssuedDt { get; set; }
        public string EirNo { get; set; }
        public string Remarks { get; set; }
        public string ForwardingNo { get; set; }
        public bool? IsRequestingSendingEdifact { get; set; }
        public DateTime? SentEdifactAt { get; set; }
        public int? DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string TerminalCd { get; set; }
        public string InventoryStatusFrom { get; set; }
        public string InventoryStatusTo { get; set; }
        public string DamageSoundDiv { get; set; }
        public string PreviousTerminalCd { get; set; }
        public string NextTerminalCd { get; set; }
        public string ShippingCd { get; set; }
    }

    internal class YotWorkResultList : List<YotWorkResult>
    {
    }
}
