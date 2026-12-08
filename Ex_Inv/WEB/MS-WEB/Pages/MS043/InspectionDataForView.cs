using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS043
{
    public class InspectionDataForView
    {
        public int InspectionId { get; set; }
        public int ContainerInfoId { get; set; }
        public string InspectionCd { get; set; }
        public string InspectionNm { get; set; }
        public int? InspectionContentsDiv { get; set; }
        public bool IsNotReturn { get; set; }
        public string SamplePermitNo { get; set; }
        public DateTime? InspectionDate { get; set; } = DateTime.Now;
        public string InspectionStartDate { get; set; } = "09:00";
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public DateTime? InspectionEndDate { get; set; }
        public bool IsInspectionCompletion { get; set; }
        public bool IsContinuationInspection { get; set; }
        public string Remarks { get; set; }
        public string ContainerInfoIdBackColor { get; set; } = DefaultColor.BackColor;
        public string InspectionCdBackColor { get; set; } = DefaultColor.BackColor;
        public string InspectionContentsDivBackColor { get; set; } = DefaultColor.BackColor;
        public string SamplePermitNoBackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal1BackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal2BackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal3BackColor { get; set; } = DefaultColor.BackColor;

        public MstInspection ConvertToMstInspection(MstContainer mstContainer, string operatorCd, string operatorNmJpn, string userName)
        {
            return new MstInspection
            {
                InspectionId = this.InspectionId,
                PortScheduleId = mstContainer.PortScheduleId,
                ContainerInfoId = mstContainer.ContainerInfoId,
                OperatorCd = operatorCd,
                OperatorNmJpn = operatorNmJpn,
                ShippingCd = mstContainer.ShippingCd,
                ShippingNmJpn = mstContainer.ShippingNmJpn,
                VesselCd = mstContainer.VesselCd,
                VesselNmJpn = mstContainer.VesselNmJpn,
                ImpOrExp = mstContainer.ImpOrExp,
                VoyageNo = mstContainer.VoyageNo,
                InspectionCd = this.InspectionCd,
                InspectionNm = this.InspectionNm,
                InspectionContentsDiv = this.InspectionContentsDiv,
                InspectionCompletionFlg = this.IsInspectionCompletion ? 1 : 0,
                InspectionDate = this.InspectionDate,
                InspectionStartDt = this.InspectionDate == null ? null : this.InspectionDate.Value.Date.Add(this.InspectionStartDate == null ? new TimeSpan() : TimeSpan.Parse(this.InspectionStartDate)),
                InspectionCompletionDate = this.InspectionEndDate?.Date,
                InspectionEndDt = this.InspectionEndDate,
                SamplePermitNo = this.SamplePermitNo,
                ContinuationInspectionFlg = this.IsContinuationInspection ? 1 : 0,
                WithoutReturnFlg = this.InspectionContentsDiv == 1 ? 1 : this.IsNotReturn == true ? 1 : 0,
                Remarks = this.Remarks,
                LastUpdatedByCd = userName,
            };
        }
    }
}
