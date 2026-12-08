using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstContainerQueryService
    {
        public ValueTask<List<MstContainer>> FetchImportContainerAsync(int portScheduleId, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByOperatorCdAsync(string operatorCd);
        public ValueTask<List<MstContainer>> FetchByPortscheduleIdAndOperatorCdAsync(int portscheduleId, string operatorCd);
        public ValueTask<MstContainer> FetchInManagementByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<MstContainer> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstContainer>> FetchByBookingIdAsync(int bookingId);
        public ValueTask<List<MstContainer>> FetchContainerListByContainerNoAsync(string containerNo);
        public ValueTask<List<MstContainer>> FetchInManagementByContainerNoAsync(string containerNo);
        public ValueTask<List<MstContainer>> FetchInManagementByBookingIdAsync(int bookingId);
        public ValueTask<List<MstContainer>> FetchExportVesselAsync(int portScheduleId, string operatorCd);
        public ValueTask<MstContainer> FetchByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd);
        public ValueTask<bool> HasSameContainerAsync(int containerInfoId, string operatorCd, DateTime? updateDt);
        public ValueTask<List<MstContainer>> FetchByContainerInfoAsync(MstContainer container);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndOperatorCdAsync(IEnumerable<string> containerInfoIdList, string operatorCd);
        public ValueTask<bool> HasSameContainerAsync(int containerInfoId, int portScheduleId, int bookingId, DateTime? updateTd, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByContainerNoListAndOperatorCdAsync(List<string> containerNoList, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByForwardingIdListAndOperatorCdAsync(List<string> forwardingIdList, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByOperatorCdAndDeleteFlgAsync(string operatorCd);
        public ValueTask<List<MstContainer>> FetchAllAsync();
        public ValueTask<List<MstContainer>> FetchByForwardingIdAsync(int forwardingId);
        public ValueTask<List<MstContainer>> FetchEmptyContainersAsync(string operatorCd, string shippingCd, List<string> sizes, List<string> types);
        public ValueTask<List<MstContainer>> FetchByInventoryStatusAndOperatorCdAsync(string operatorCd);
        public ValueTask<MstContainer> FetchByContainerInfoIdAndOperatorCdAsync(int containerInfoId, string operatorCd);
        public ValueTask<bool> IsUsingSameVesselAsync(string vesselCd);
        public ValueTask<MstContainer> FetchContainerInfoByIdAsync(int containerInfoId);
        public ValueTask<List<MstContainer>> FetchByForwardingIdAndContainerNoAsync(string _inputContainerNo, int forwardingId);
        public ValueTask<MstContainer> FetchByInventoryStatusAndForwardingIdAsync(int forwardingId);
        public ValueTask<List<MstContainer>> FetchByForwardingIdAndInventoryStatusAndVanFlgAsync(int forwardingId);
        public ValueTask<List<MstContainer>> FetchAllContainerListByContainerNoAsync(string containerNo);
        public ValueTask<List<MstContainer>> FetchByContainerListSizeAndTypeAndInventoryStatusAsync(string containerSize, string containerType);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndIsSocAndOperatorCdAsync(IEnumerable<string> containerInfoIdList, string shippingCd, string operatorCd);
        public ValueTask<MstContainer?> FetchManageContainerByContainerNoAsync(string containerNo);
        public ValueTask<List<MstContainer>> FetchByBookingIdAndShippingCdAndOperatorCdAsync(int bookingId, string shippingCd, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByShippingCdAndContainerInfoIdAndPodAsync(string shippingCd, List<int> containerInfoIds, string pod);
        public ValueTask<List<MstContainer>> FetchByTerminalCdShippingCdRankCdAndInventoryStatusAsync(string terminalCd, string shippingCd, string damageRankMajorItem, string damageRankSmallItem, string statusCd);
        public ValueTask<List<MstContainer>> FetchByContainerNumbersAsync(IEnumerable<string> containerNumbers);
        public ValueTask<List<MstContainer>> FetchByShippingCdAsync(string shippingCdForReportOutput);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdAsync(List<int> containerInfoIds);
        public ValueTask<List<MstContainer>> FetchAllByShippingCdAsync();
        public ValueTask<List<MstContainer>> FetchExportSpecialContainerAsync(int portscheduleId, string operatorCd);
        public ValueTask<List<MstContainer>> FetchExportAndTranshipVesselAsync(int portScheduleId, string operatorCd, int bookingId);
        public ValueTask<List<MstContainer>> FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(int portScheduleId, string operatorCd, int blId = 0);
        public ValueTask<MstContainer?> FetchByVanpoolContainerNoAsync(string containerNo);
        public ValueTask<MstContainer?> FetchByDeletedVanpoolContainerNoAsync(string containerNo);
        public ValueTask<MstContainer> FetchContainerByContainerNoAndOperatorCdAsync(string containerNo, string value);
        public ValueTask<MstContainer> FetchByContainerNoAsync(string? containerNo);
    }
}