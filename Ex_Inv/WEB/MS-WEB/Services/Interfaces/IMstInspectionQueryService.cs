using MS_WEB.Data;
using MS_WEB.Pages.MS042;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstInspectionQueryService
    {
        public ValueTask<MstInspection> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstInspection>> FetchByOperatorCdAndInspectionDataAsync(string operatorCd, InspectionDataForSearch inspectionData, List<int> containerInfoIdList);
        public ValueTask<List<MstInspection>> FetchByInspectionListAsync(string operatorCd, List<MstInspection> inspectionList);
        public ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId, string operatorCd);
        public ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId);
    }
}
