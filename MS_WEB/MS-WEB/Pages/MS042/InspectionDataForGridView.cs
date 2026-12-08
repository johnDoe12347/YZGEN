using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS042
{
    public class InspectionDataForGridView
    {
        public InspectionDataForGridView(int inspectionId)
        {
            InspectionId = inspectionId;
        }

        public InspectionDataForGridView(MstInspection mstInspection, MsmShippingLine msmShippingLine, MsmVessel msmVessel, MstContainer mstContainer, MstPortschedule mstPortschedule, MsmCommon msmCommon, MstBl mstBl, MstBooking mstBooking, MsmShippingLine msmShippingLineForBl, MsmShippingLine msmShippingLineForBooking, MstPermission mstPermission)
        {
            Status = mstInspection.InspectionCompletionFlg.GetValueOrDefault() == 1 ? "完了" : "未完了";
            GateOutForbidFlg = mstPermission.GateOutForbidFlg.GetValueOrDefault() == 1 ? true : false;
            InspectionId = mstInspection.InspectionId;
            ShippingCd = mstInspection.ShippingCd;
            ShippingLineTextColor = msmShippingLine == null ? DefaultColor.TextColor : msmShippingLine.TextColor == null ? DefaultColor.TextColor : msmShippingLine.TextColor;
            ShippingLineBackColor = msmShippingLine == null ? DefaultColor.BackColor : msmShippingLine.BackColor == null ? DefaultColor.BackColor : msmShippingLine.BackColor;
            VesselCd = mstInspection.VesselCd;
            TextColor = msmVessel.TextColor;
            BackColor = msmVessel.BackColor;
            VoyageNo = mstInspection.VoyageNo;
            VoyageTextColor = mstInspection.ImpOrExp == 1 ? mstPortschedule.TextColorImp : mstInspection.ImpOrExp == 2 ? mstPortschedule.TextColorExp : DefaultColor.TextColor;
            VoyageBackColor = mstInspection.ImpOrExp == 1 ? mstPortschedule.BackColorImp : mstInspection.ImpOrExp == 2 ? mstPortschedule.BackColorExp : DefaultColor.BackColor;
            OperatorCd = mstInspection.OperatorCd;
            OperatorNmJpn = mstInspection.OperatorNmJpn;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            InspectionCd = mstInspection.InspectionCd;
            InspectionNm = mstInspection.InspectionNm;
            InspectionContentsLabel = msmCommon == null ? null : msmCommon.Value1;
            WithoutReturnFlg = mstInspection.WithoutReturnFlg;
            InspectionDate = $"{mstInspection.InspectionDate:yyyy/MM/dd}";
            InspectionCompletionDate = $"{mstInspection.InspectionCompletionDate:yyyy/MM/dd}";
            TakeOutStartDate = $"{mstInspection.TakeOutStartDate:yyyy/MM/dd}";
            TakeOutEndDate = $"{mstInspection.TakeOutEndDate:yyyy/MM/dd}";
            InspectionStartDt = $"{mstInspection.InspectionStartDt:HH:mm}";
            InspectionEndDt = $"{mstInspection.InspectionEndDt:HH:mm}";
            HsCd = mstContainer.HsCd;
            BlNo = mstBl == null ? null : mstBl.BlNo;
            BookingNo = mstBooking == null ? null : mstBooking.BookingNo;
            Seal1 = mstContainer.Seal1;
            Seal2 = mstContainer.Seal2;
            Seal3 = mstContainer.Seal3;
            Reseal1 = mstContainer.Reseal1;
            Reseal2 = mstContainer.Reseal2;
            Reseal3 = mstContainer.Reseal3;
            SamplePermitNo = mstInspection.SamplePermitNo;
            ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg;
            NaccsCd = msmShippingLineForBl != null ? msmShippingLineForBl.NaccsCd : (msmShippingLineForBooking != null ? msmShippingLineForBooking.NaccsCd : null);
            Remarks = mstContainer.Remarks;
            UpdateDt = mstInspection.UpdateDt;
        }

        public int InspectionId { get; set; }
        public string Status { get; set; }
        public bool GateOutForbidFlg { get; set; }
        public string ShippingCd { get; set; }
        public string VesselCd { get; set; }
        public string VoyageNo { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string InspectionCd { get; set; }
        public string InspectionNm { get; set; }
        public string InspectionContentsLabel { get; set; }
        public int? WithoutReturnFlg { get; set; }

        public bool IsNotReturn
        {
            get
            {
                return WithoutReturnFlg.GetValueOrDefault() == 1;
            }
        }

        public string InspectionDate { get; set; }
        public string InspectionCompletionDate { get; set; }
        public string InspectionStartDt { get; set; }
        public string InspectionEndDt { get; set; }
        public string HsCd { get; set; }
        public string BlNo { get; set; }
        public string BookingNo { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public string SamplePermitNo { get; set; }
        public string TakeOutStartDate { get; set; }
        public string TakeOutEndDate { get; set; }
        public int? ContinuationInspectionFlg { get; set; }

        public bool IsContinuationInspection
        {
            get
            {
                return ContinuationInspectionFlg.GetValueOrDefault() == 1;
            }
        }

        public int ReportedFlg { get; set; }
        public string NaccsCd { get; set; }
        public string Remarks { get; set; }
        public string ShippingLineTextColor { get; set; }
        public string ShippingLineBackColor { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string VoyageTextColor { get; set; }
        public string VoyageBackColor { get; set; }
        public DateTime? UpdateDt { get; set; }

        public MstInspection ConverToMstInspection()
        {
            return new MstInspection
            {
                InspectionId = this.InspectionId,
                UpdateDt = this.UpdateDt,
            };
        }
    }
}
