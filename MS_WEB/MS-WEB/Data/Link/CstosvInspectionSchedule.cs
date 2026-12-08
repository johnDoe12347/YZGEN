using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvInspectionSchedule
    {
        public string ContainerNo { get; set; } = null!;
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string CargoTypeId { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string InspectionCd { get; set; } = null!;
        public string InspectionName { get; set; } = null!;
        public string InspectionTypeCd { get; set; } = null!;
        public string InspectionTypeNm { get; set; } = null!;
        public string ReturnFlg { get; set; } = null!;
        public DateTime? InspectionDt { get; set; }
        public string ResealNumber1Nm { get; set; } = null!;
        public string ResealNumber2Nm { get; set; } = null!;
        public string ResealNumber3Nm { get; set; } = null!;
        public DateTime? InspectionFinishDt { get; set; }
        public string ContinueFlg { get; set; } = null!;
        public DateTime? InspectionStartDt { get; set; }
        public DateTime? InspectionEndDt { get; set; }
        public string Remark { get; set; } = null!;
        public int ImportExportClass { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
