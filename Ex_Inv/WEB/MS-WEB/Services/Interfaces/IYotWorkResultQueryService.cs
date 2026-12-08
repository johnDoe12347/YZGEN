using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotWorkResultQueryService
    {
        public ValueTask<List<YotWorkResult>> FetchByWorkEndDtPeriodAsync(DateTime beginDate, DateTime endDate);
        public ValueTask<YotWorkResult> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<YotWorkResult>> FetchYotWorkResultsByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<YotWorkResult> FetchByContainerInfoIdOrderByOrderIdAsync(int containerInfoId);
        public ValueTask<YotWorkResult> FetchByPlacardNoAsync(int placardNo);
        public ValueTask<List<YotWorkResult>> FetchByContainerInfoIdsAsync(List<int> containerInfoIds);
        public ValueTask<List<YotWorkResult>> FetchByContainerInfoIdsAsync(List<int> containerInfoIds, string operationCd, string workStateCd);
        public ValueTask<bool> ContainsBookingContainerWorkResults(IEnumerable<MstContainer> bookingContainers, string operatorCd);
        public ValueTask<List<YotWorkResult>> FetchByContainerNoOrderByWorkEndDtAsync(string containerNo);
        public ValueTask<List<YotWorkResult>> FetchByOperationCdAsync(string operatorCd);
        public ValueTask<List<YotWorkResult>> FetchByOperationEqualCdAsync();
        public ValueTask<bool> IsUsingSameForwardingContainerAsync(int containerInfoId);
        public ValueTask<YotWorkResult?> FetchDischargeContainerAsync(MstContainer container);
        public ValueTask<YotWorkResult?> FetchLoadingContainerAsync(MstContainer container);
        public ValueTask<List<YotWorkResult>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        public ValueTask<List<YotWorkResult>> FetchByContainerInfoIdListAndOperationCdAsync(List<int> containerInfoIdList);
        public ValueTask<List<YotWorkResult>> FetchBetweenByWorkEndDt(DateTime? carryOutFromDate, DateTime? carryOutToDate);
        public ValueTask<List<int?>> FetchByDailyEmptyRelease(DateTime workEndDate);
        public ValueTask<List<int?>> FetchByDailyEmptyReturn(DateTime workEndDate);
        public ValueTask<List<YotWorkResult>> FetchListByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<YotWorkResult?> FetchTerminalChargeModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult?> FetchTerminalChargeModeExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<List<YotWorkResult>> FetchPtiPcModeContainerAsync(DateTime periodFrom, DateTime periodTo, string? vesselCode, string? importVoy, string? exportVoy);
        public ValueTask<YotWorkResult?> FetchStowageModeDischargeContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult?> FetchStowageModeImportOutContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult?> FetchRefMonitoringModeImportOrExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo, string operationCode);
        public ValueTask<YotWorkResult?> FetchTruckFullModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult?> FetchTruckEmptyModeImportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult?> FetchTruckEmptyModeExportContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<List<int?>> FetchByDailyEmptyReturn(string damageSoundDiv, DateTime workEndDate);
        public ValueTask<List<YotWorkResult>> FetchByContainerInfoListAsync(List<MstContainer> containerInfoList);
        public ValueTask<YotWorkResult?> FetchTruckFullModeDischargeContainerAsync(int containerInfoId, DateTime? periodFrom, DateTime? periodTo);
        public ValueTask<YotWorkResult> FetchByContainerInfoIdOrderByWorkEndDateAsync(string containerNo);
        public ValueTask<YotWorkResult?> FetchByContainerInfoIdAndInventoryStatusAsync(int containerInfoId, string inventoryStatus);
        public ValueTask<List<YotWorkResult>> FetchAllAsync();
    }
}
