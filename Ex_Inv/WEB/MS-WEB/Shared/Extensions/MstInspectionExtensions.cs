using MS_WEB.Data;
using MS_WEB.Pages.MS043;

namespace MS_WEB.Shared.Extensions
{
    public static class MstInspectionExtensions
    {
        public static InspectionDataForView? ConvertToInspectionDataForView(this MstInspection mstInspection, MstContainer mstContainer)
        {
            return new InspectionDataForView
            {
                InspectionId = mstInspection.InspectionId,
                ContainerInfoId = mstContainer.ContainerInfoId,
                InspectionCd = mstInspection.InspectionCd,
                InspectionNm = mstInspection.InspectionNm,
                InspectionContentsDiv = mstInspection.InspectionContentsDiv,
                InspectionDate = mstInspection.InspectionDate,
                InspectionStartDate = mstInspection.InspectionStartDt == null ? "09:00" : $"{mstInspection.InspectionStartDt:HH:mm}",
                InspectionEndDate = mstInspection.InspectionEndDt,
                SamplePermitNo = mstInspection.SamplePermitNo,
                Reseal1 = mstContainer.Reseal1,
                Reseal2 = mstContainer.Reseal2,
                Reseal3 = mstContainer.Reseal3,
                IsNotReturn = mstInspection.WithoutReturnFlg == 1,
                IsInspectionCompletion = mstInspection.InspectionCompletionFlg == 1,
                IsContinuationInspection = mstInspection.ContinuationInspectionFlg == 1,
                Remarks = mstInspection.Remarks,
            };
        }
    }
}
