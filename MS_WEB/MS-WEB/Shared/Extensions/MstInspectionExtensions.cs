using MS_WEB.Data;
using MS_WEB.Pages.MS043;

namespace MS_WEB.Shared.Extensions
{
    public static class MstInspectionExtensions
    {
        public static InspectionDataForView? ConvertToInspectionDataForView(this MstInspection mstInspection, MstContainer mstContainer, bool gateOutForbidFlg)
        {
            return new InspectionDataForView
            {
                InspectionId = mstInspection.InspectionId,
                ContainerInfoId = mstContainer.ContainerInfoId,
                InspectionCd = mstInspection.InspectionCd,
                InspectionNm = mstInspection.InspectionNm,
                GateOutForbidFlg = gateOutForbidFlg,
                InspectionCompletionFlg = mstInspection.InspectionCompletionFlg.GetValueOrDefault(),
                InspectionContentsDiv = mstInspection.InspectionContentsDiv.GetValueOrDefault(),
                InspectionDate = mstInspection.InspectionDate,
                InspectionStartDate = mstInspection.InspectionStartDt,
                SamplePermitNo = mstInspection.SamplePermitNo,
                TakeOutStartDate = mstInspection.TakeOutStartDate,
                TakeOutEndDate = mstInspection.TakeOutEndDate,
                Reseal1 = mstContainer.Reseal1,
                Reseal2 = mstContainer.Reseal2,
                Reseal3 = mstContainer.Reseal3,
                Reseal4 = mstContainer.Reseal4,
                Reseal5 = mstContainer.Reseal5,
                Reseal6 = mstContainer.Reseal6,
                InspectionCompletionDate = mstInspection.InspectionCompletionDate,
                InspectionEndDate = mstInspection.InspectionEndDt,
                IsNotReturn = mstInspection.WithoutReturnFlg == 1,
                IsContinuationInspection = mstInspection.ContinuationInspectionFlg == 1,
                Remarks = mstInspection.Remarks,
            };
        }
    }
}
