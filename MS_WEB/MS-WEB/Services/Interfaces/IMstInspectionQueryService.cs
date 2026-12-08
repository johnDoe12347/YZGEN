using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstInspectionQueryService
    {
        public ValueTask<MstInspection> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstInspection>> FetchByOperatorCdAndInspectionDataAsync(string operatorCd, DateTime inspectionDate);
        public ValueTask<List<MstInspection>> FetchByInspectionListAsync(string operatorCd, List<MstInspection> inspectionList);
        public ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId, string operatorCd);
        public ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId);
        public ValueTask<List<MstInspection>> FetchImportInspectionListAsync(List<int> containerInfoIds, List<int?> portscheduleIds);
        public ValueTask<MstInspection> FetchByContainerInfoIdAndCreateDtAsync(int containerInfoId, DateTime todayDt);
        public ValueTask<List<MstInspection>> FetchByPortScheduleIdAsync(int portscheduleId);
        public ValueTask<List<MstInspection>> FetchByImportPortScheduleIdAsync(int portScheduleId);
        public ValueTask<List<MstInspection>> FetchExportInspectionListAsync(int portScheduleId);
    }
}
