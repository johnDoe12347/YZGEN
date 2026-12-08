using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPortscheduleQueryService
    {
        public ValueTask<List<MstPortschedule>> FetchAllAsync();
        public ValueTask<MstPortschedule> FetchByPortScheduleIdAndOperatorCdAsync(int? portScheduleId, string operatorCd);
        public ValueTask<MstPortschedule> FetchByShippingCdAsync(string shippingCd, int portScheduleId);
        public ValueTask<bool> ContainsSameVesselCdOfImpVoyageNoAsync(string vesselCd, string impVoyageNo);
        public ValueTask<bool> ContainsSameVesselCdOfExpVoyageNoAsync(string vesselCd, string expVoyageNo);
        public ValueTask<List<MstPortschedule>> FetchImportPortscheduleAsync(string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchExportPortscheduleAsync(string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchSameVesselCdAsync(string vesselCd);
        public ValueTask<MstPortschedule?> FetchbyVesselCdAndExpVoyageNoAsync(string vesselCd, string expVoyageNo);
        public ValueTask<List<MstPortschedule>> GetPortschedulesAsync(string vesselCd, DateTime? date, string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchIncompleteImportAsync(string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchIncompleteExportAsync(string operatorCd);
        public ValueTask<MstPortschedule> FetchByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<List<MstPortschedule>> FetchBilledContainersSchedulesAsync(IEnumerable<MstContainer> containers, string operatorCode);
        public ValueTask<List<int>> FetchImportContainersAsync();
        public ValueTask<List<int>> FetchExportContainersAsync();
        public ValueTask<List<string>> FetchPortScheduleIdByVesselCdAndImpVoyageNoAsync(string vesselCd, string impVoyageNo);
        public ValueTask<List<MstPortschedule>> FetchByOperatorCdAsync(string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchExportPortScheduleByVesselCdListAndOperatorCdAsync(List<string> vesselCdList, string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchByVesselCdListAndOperatorCdAsync(List<string> vesselCdList, string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchByVesselCdAndOperatorCdAsync(string vesselCd, string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchByPortscheduleIdListAsync(List<int?> portscheduleIdList);
        public ValueTask<bool> IsUsingSameVesselAsync(string vesselCd);
        public ValueTask<List<MstPortschedule>> FetchImpAndExpVoyageNoAsync(string vesselCd);
        public ValueTask<List<MstPortschedule>> FetchByExportVesselInfoAsync(string vesselCode, string voyageNo);
        public ValueTask<List<MstPortschedule>> FetchByImportVesselInfoAsync(string vesselCode, string voyageNo);
        public ValueTask<List<MstPortschedule>> FetchByVesselInfoAsync(string vesselCode, string? importVoyageNo, string? exportVoyageNo);
        public ValueTask<List<MstPortschedule>> FindByEtaDateBetweenAsync();
        public ValueTask<List<MstPortschedule>> FindByEtaDateUsualRangeAsync();
        public ValueTask<MstPortschedule?> FindByBlNumberBetweenUsualEtaRangeAsync(string blNumber);
        public ValueTask<MstPortschedule?> FindByContainerNumberBetweenUsualEtaRangeAsync(string containerNumber);
        public ValueTask<List<MstPortschedule>> FetchByMasterCooperationPortScheduleIdAsync(int masterPortScheduleId);
        public ValueTask<List<MstPortschedule>> FetchPortScheduleAsync();
        public ValueTask<List<MstPortschedule>> FetchByPortScheduleIdListAndOperatorCdAsync(List<int> portscheduleIdList, string operatorCd);
        public ValueTask<MstPortschedule?> FetchByVesselCdAndVoyageNoAsync(string vesselCode, string? importVoyageNo, string? exportVoyageNo, string operatorCd);
        public ValueTask<List<MstPortschedule>> FetchExportIncompletePortscheduleAsync(string operatorCd);
    }
}
