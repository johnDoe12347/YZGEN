using MS_WEB.Data;

namespace MS_WEB.Pages.MS042
{
    public class InspectionDataForCsv
    {
        public InspectionDataForCsv() { }

        public InspectionDataForCsv(MstInspection mstInspection, MsmShippingLine msmShippingLine, MstContainer mstContainer, MsmCommon msmCommon, MstBl mstBl, MstBooking mstBooking, MsmShippingLine msmShippingLineForBl, MsmShippingLine msmShippingLineForBooking)
        {
            Now = $"{DateTime.Now:yyyy/MM/dd}";
            ShippingCd = mstInspection.ShippingCd;
            VesselCd = mstInspection.VesselCd;
            VoyageNo = mstInspection.VoyageNo;
            OperatorCd = mstInspection.OperatorCd;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            InspectionCd = mstInspection.InspectionCd;
            InspectionNm = mstInspection.InspectionNm;
            InspectionContentsDiv = msmCommon == null ? null : msmCommon.Value1;
            WithoutReturnFlg = mstInspection.WithoutReturnFlg == 1 ? "返却無" : "";
            InspectionDate = $"{mstInspection.InspectionDate:yyyy/MM/dd}";
            InspectionCompletionDate = $"{mstInspection.InspectionCompletionDate:yyyy/MM/dd}";
            InspectionStartDt = $"{mstInspection.InspectionStartDt:HH:mm}";
            InspectionEndDt = $"{mstInspection.InspectionEndDt:HH:mm}";
            HsCd = mstContainer.HsCd;
            BlNoBookingNo = mstBl != null ? mstBl.BlNo : mstBooking != null ? mstBooking.BookingNo : null;
            Seal1 = mstContainer.Seal1;
            Seal2 = mstContainer.Seal2;
            Seal3 = mstContainer.Seal3;
            Reseal1 = mstContainer.Reseal1;
            Reseal2 = mstContainer.Reseal2;
            Reseal3 = mstContainer.Reseal3;
            SamplePermitNo = mstInspection.SamplePermitNo;
            InspectionCompletionFlg = mstInspection.InspectionCompletionFlg == 1 ? "完了" : "";
            ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg == 1 ? "継続" : "";
            NaccsCd = msmShippingLineForBl != null ? msmShippingLineForBl.NaccsCd : (msmShippingLineForBooking != null ? msmShippingLineForBooking.NaccsCd : null);
            Remarks = mstInspection.Remarks;
        }

        public string Now { get; set; }
        public string ShippingCd { get; set; }
        public string VesselCd { get; set; }
        public string VoyageNo { get; set; }
        public string OperatorCd { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string InspectionCd { get; set; }
        public string InspectionNm { get; set; }
        public string InspectionContentsDiv { get; set; }
        public string WithoutReturnFlg { get; set; }
        public string InspectionDate { get; set; }
        public string InspectionCompletionDate { get; set; }
        public string InspectionStartDt { get; set; }
        public string InspectionEndDt { get; set; }
        public string HsCd { get; set; }
        public string BlNoBookingNo { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public string SamplePermitNo { get; set; }
        public string InspectionCompletionFlg { get; set; }
        public string ContinuationInspectionFlg { get; set; }
        public string NaccsCd { get; set; }
        public string Remarks { get; set; }
    }
}
