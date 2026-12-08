using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS043
{
    public class InspectionDataForView
    {
        public int InspectionId { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string InspectionCd { get; set; }
        public string InspectionNm { get; set; }
        public int InspectionCompletionFlg { get; set; }
        public int? InspectionContentsDiv { get; set; }
        public bool IsNotReturn { get; set; }
        public string SamplePermitNo { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? TakeOutStartDate { get; set; }
        public DateTime? TakeOutEndDate { get; set; }
        public DateTime? InspectionStartDate { get; set; }
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public string Reseal4 { get; set; }
        public string Reseal5 { get; set; }
        public string Reseal6 { get; set; }
        public bool IsReseal { get; set; }
        public DateTime? InspectionEndDate { get; set; }
        public DateTime? InspectionCompletionDate { get; set; }
        public bool IsContinuationInspection { get; set; }
        public string Remarks { get; set; }
        public bool GateOutForbidFlg { get; set; } = false;
        public bool WithoutReturnFlg { get; set; } = false;
        public string ContainerNoBackColor { get; set; } = DefaultColor.BackColor;
        public string InspectionCdBackColor { get; set; } = DefaultColor.BackColor;
        public string SamplePermitNoBackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal1BackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal2BackColor { get; set; } = DefaultColor.BackColor;
        public string Reseal3BackColor { get; set; } = DefaultColor.BackColor;
        public string InspectionDateBackColor { get; set; } = DefaultColor.BackColor;

        public MstInspection ConvertToMstInspection(MstContainer mstContainer, string operatorCd, string operatorNmJpn, string userName)
        {
            return new MstInspection
            {
                InspectionId = this.InspectionId != null ? Convert.ToInt32(this.InspectionId) : 0,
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
                InspectionCompletionFlg = this.InspectionCompletionDate != null ? 1 : 0,
                InspectionDate = this.InspectionDate,
                InspectionStartDt = this.InspectionDate == null ? null : this.InspectionDate.Value.Date.Add(this.InspectionStartDate == null ? new TimeSpan() : this.InspectionStartDate.Value.TimeOfDay),
                TakeOutStartDate = this.TakeOutStartDate,
                TakeOutEndDate = this.TakeOutEndDate,
                InspectionCompletionDate = this.InspectionCompletionDate,
                InspectionEndDt = this.InspectionCompletionDate == null ? null : this.InspectionCompletionDate.Value.Date.Add(this.InspectionEndDate == null ? new TimeSpan() : this.InspectionEndDate.Value.TimeOfDay),
                SamplePermitNo = this.SamplePermitNo,
                ContinuationInspectionFlg = this.IsContinuationInspection ? 1 : 0,
                WithoutReturnFlg = this.IsNotReturn == true ? 1 : 0,
                Remarks = this.Remarks,
                LastUpdatedByCd = userName,
            };
        }

        public InspectionDataForView Clone()
        {
            return new InspectionDataForView
            {
                InspectionCd = this.InspectionCd,
                InspectionId = this.InspectionId,
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                InspectionContentsDiv = this.InspectionContentsDiv,
                GateOutForbidFlg = this.GateOutForbidFlg,
                IsNotReturn = this.IsNotReturn,
                SamplePermitNo = string.IsNullOrWhiteSpace(this.SamplePermitNo) ? "" : this.SamplePermitNo,
                InspectionDate = this.InspectionDate,
                InspectionStartDate = this.InspectionStartDate,
                TakeOutStartDate = this.TakeOutStartDate,
                TakeOutEndDate = this.TakeOutEndDate,
                Reseal1 = string.IsNullOrWhiteSpace(this.Reseal1) ? "" : this.Reseal1,
                Reseal2 = string.IsNullOrWhiteSpace(this.Reseal2) ? "" : this.Reseal2,
                Reseal3 = string.IsNullOrWhiteSpace(this.Reseal3) ? "" : this.Reseal3,
                Reseal4 = string.IsNullOrWhiteSpace(this.Reseal4) ? "" : this.Reseal4,
                Reseal5 = string.IsNullOrWhiteSpace(this.Reseal5) ? "" : this.Reseal5,
                Reseal6 = string.IsNullOrWhiteSpace(this.Reseal6) ? "" : this.Reseal6,
                InspectionCompletionDate = this.InspectionCompletionDate,
                InspectionEndDate = this.InspectionEndDate,
                IsContinuationInspection = this.IsContinuationInspection,
                Remarks = string.IsNullOrWhiteSpace(this.Remarks) ? "" : this.Remarks,
            };
        }

        public bool IsEditedContainerFrom(InspectionDataForView? other)
        {
            if (ContainerInfoId != 0 && ContainerInfoId != other.ContainerInfoId)
                return true;

            if (InspectionCd != other.InspectionCd)
                return true;

            if (InspectionContentsDiv != other.InspectionContentsDiv)
                return true;

            if (IsNotReturn != other.IsNotReturn)
                return true;

            if (GateOutForbidFlg != other.GateOutForbidFlg)
                return true;

            var samplePermitNo = string.IsNullOrWhiteSpace(SamplePermitNo) ? "" : SamplePermitNo;
            if (samplePermitNo != other.SamplePermitNo)
                return true;

            if (InspectionDate != other.InspectionDate)
                return true;

            if (InspectionStartDate != other.InspectionStartDate)
                return true;

            if (TakeOutStartDate != other.TakeOutStartDate)
                return true;

            if (TakeOutEndDate != other.TakeOutEndDate)
                return true;

            var reseal1 = string.IsNullOrWhiteSpace(Reseal1) ? "" : Reseal1;
            if (reseal1 != other.Reseal1)
                return true;

            var reseal2 = string.IsNullOrWhiteSpace(Reseal2) ? "" : Reseal2;
            if (reseal2 != other.Reseal2)
                return true;

            var reseal3 = string.IsNullOrWhiteSpace(Reseal3) ? "" : Reseal3;
            if (reseal3 != other.Reseal3)
                return true;

            var reseal4 = string.IsNullOrWhiteSpace(Reseal4) ? "" : Reseal4;
            if (reseal4 != other.Reseal4)
                return true;

            var reseal5 = string.IsNullOrWhiteSpace(Reseal5) ? "" : Reseal5;
            if (reseal5 != other.Reseal5)
                return true;

            var reseal6 = string.IsNullOrWhiteSpace(Reseal6) ? "" : Reseal6;
            if (reseal6 != other.Reseal6)
                return true;

            if (InspectionCompletionDate != other.InspectionCompletionDate)
                return true;

            if (InspectionEndDate != other.InspectionEndDate)
                return true;

            if (IsContinuationInspection != other.IsContinuationInspection)
                return true;

            var remarks = string.IsNullOrWhiteSpace(Remarks) ? "" : Remarks;
            if (remarks != other.Remarks)
                return true;

            return false;
        }
    }
}
