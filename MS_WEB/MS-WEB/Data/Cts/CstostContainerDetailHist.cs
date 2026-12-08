using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostContainerDetailHist
    {
        public long Seq { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string FreightStatusId { get; set; } = null!;
        public string? VesselId { get; set; }
        public string? Line { get; set; }
        public string? DsVoyageNo { get; set; }
        public string? LdVoyageNo { get; set; }
        public string? TranshipClassId { get; set; }
        public string? Pol { get; set; }
        public string Pot { get; set; } = null!;
        public string? Pod { get; set; }
        public string? GrossWeight { get; set; }
        public string? RankCd { get; set; }
        public string? CargoTypeId { get; set; }
        public int AsDryFlg { get; set; }
        public string? UdOdId { get; set; }
        public string? SetReeferTemp { get; set; }
        public int? CustomsSw { get; set; }
        public string? SealNumber1Nm { get; set; }
        public string? SealNumber2Nm { get; set; }
        public string? SealNumber3Nm { get; set; }
        public string? ReserveNo { get; set; }
        public string? BookingNo { get; set; }
        public string? BlNo { get; set; }
        public string? PositioningNo { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string? ShipperNm { get; set; }
        public string? ConisigneeNm { get; set; }
        public string? GateInoutClassNm { get; set; }
        public int? ExportLockSw { get; set; }
        public int? RankLockSw { get; set; }
        public string GateDamageContents { get; set; } = null!;
        public DateTime? OutScheduleDt { get; set; }
        public DateTime? RankChangedDt { get; set; }
        public DateTime? ClearancePermitDt { get; set; }
        public DateTime? InDt { get; set; }
        public string? ContainerRemark { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
