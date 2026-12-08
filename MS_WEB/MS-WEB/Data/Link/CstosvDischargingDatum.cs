using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvDischargingDatum
    {
        public string VesselId { get; set; } = null!;
        public string? DsVoyageNo { get; set; }
        public DateTime? EtaDt { get; set; }
        public string? BookingNo { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string? BlNo { get; set; }
        public string VesselLocation { get; set; } = null!;
        public string Orig { get; set; } = null!;
        public string OrigPol { get; set; } = null!;
        public string Pol { get; set; } = null!;
        public string TransPod { get; set; } = null!;
        public string Pod { get; set; } = null!;
        public string Dest { get; set; } = null!;
        public string TranshipVesselId { get; set; } = null!;
        public string TranshipVoyageNo { get; set; } = null!;
        public string TranshipClassId { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string? ContainerType { get; set; }
        public string? ContainerSize { get; set; }
        public string ContainerOriginalSize { get; set; } = null!;
        public string? ContainerHeight { get; set; }
        public string Material { get; set; } = null!;
        public string CargoTypeId { get; set; } = null!;
        public string FreightStatusId { get; set; } = null!;
        public int HazardInfo { get; set; }
        public string? Hzdimdg1 { get; set; }
        public string? Hzdun1 { get; set; }
        public string? Hzdimdg2 { get; set; }
        public string? Hzdun2 { get; set; }
        public string? Hzdimdg3 { get; set; }
        public string? Hzdun3 { get; set; }
        public string? Hzdimdg4 { get; set; }
        public string? Hzdun4 { get; set; }
        public string? Hzdimdg5 { get; set; }
        public string? Hzdun5 { get; set; }
        public string? Hzdimdg6 { get; set; }
        public string? Hzdun6 { get; set; }
        public string? Hzdimdg7 { get; set; }
        public string? Hzdun7 { get; set; }
        public string? Hzdimdg8 { get; set; }
        public string? Hzdun8 { get; set; }
        public string? Hzdimdg9 { get; set; }
        public string? Hzdun9 { get; set; }
        public string? Hzdimdg10 { get; set; }
        public string? Hzdun10 { get; set; }
        public string? SetReeferTemp { get; set; }
        public string Powersupply { get; set; } = null!;
        public int Oh { get; set; }
        public int Owl { get; set; }
        public int Owr { get; set; }
        public int Olf { get; set; }
        public int Ola { get; set; }
        public string FlatbedCnt { get; set; } = null!;
        public string FlatbedContainerNo1 { get; set; } = null!;
        public string FlatbedContainerNo2 { get; set; } = null!;
        public string FlatbedContainerNo3 { get; set; } = null!;
        public string FlatbedContainerNo4 { get; set; } = null!;
        public string FlatbedContainerNo5 { get; set; } = null!;
        public string FlatbedContainerNo6 { get; set; } = null!;
        public string FlatbedContainerNo7 { get; set; } = null!;
        public string FlatbedContainerNo8 { get; set; } = null!;
        public string FlatbedContainerNo9 { get; set; } = null!;
        public string? Remark1 { get; set; }
        public string Remark2 { get; set; } = null!;
        public int GrossWeight { get; set; }
        public string SealNumber1Nm { get; set; } = null!;
        public string SealNumber2Nm { get; set; } = null!;
        public string SealNumber3Nm { get; set; } = null!;
        public string CscPlateExist { get; set; } = null!;
        public string? CustomsSw { get; set; }
        public string? ExportpermitNo { get; set; }
        public DateTime? ExportpermitYmd { get; set; }
        public string RankCd { get; set; } = null!;
        public string InspectionCheckFlag { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
