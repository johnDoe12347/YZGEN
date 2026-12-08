using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstContainerQueryService
    {
        public ValueTask<List<MstContainer>> FetchImportContainerAsync(int portScheduleId, string operatorCd);
        public ValueTask<List<MstContainer>> FetchBlContainersAsync(User user, MstPortschedule portschedule, string blNumber);
        public ValueTask<MstContainer?> IncludeRelatedContainersAsync(User user, MstContainer container);
        public ValueTask<List<MstContainer>> FetchBilledContainersAsync(string shippingCode, string operatorCd);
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
        public ValueTask<List<MstContainer>> FetchImportContainerByContainerNoAndOperatorCdAsync(List<MstPortschedule> portSchedules, string containerNo, string operatorCd);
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
        public ValueTask<MstContainer> FetchByContainerInfoIdAndOperatorCdAsync(int containerInfoId, string operatorCd);
        public ValueTask<bool> IsUsingSameVesselAsync(string vesselCd);
        public ValueTask<MstContainer> FetchContainerInfoByIdAsync(int containerInfoId);
        public ValueTask<List<MstContainer>> FetchByForwardingIdAndContainerNoAsync(string _inputContainerNo, int forwardingId);
        public ValueTask<MstContainer> FetchByInventoryStatusAndForwardingIdAsync(int forwardingId);
        public ValueTask<List<MstContainer>> FetchByForwardingIdAndInventoryStatusAndVanFlgAsync(int forwardingId);
        public ValueTask<List<MstContainer>> FetchAllContainerListByContainerNoAsync(string containerNo);
        public ValueTask<List<MstContainer>> FetchByContainerListSizeAndTypeAndInventoryStatusAsync(string containerSize, string containerType);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndIsSocAndOperatorCdAsync(IEnumerable<string> containerInfoIdList, string shippingCd, string operatorCd);
        public ValueTask<MstContainer> FetchByContainerNoAsync(string containerNo);
        public ValueTask<MstContainer> FetchExportContainerByContainerNoAsync(string containerNo);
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
        public ValueTask<List<MstContainer>> FetchByOperatorCdAndPortScheduleIdAsync(string operatorCd, int portScheduleId);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        /// <summary>
        /// コンテナ情報を取得
        /// </summary>
        /// <param name="containerNoList">コンテナNoリスト</param>
        /// <param name="VesselIdList">本船IDリスト</param>
        /// <param name="VoyageIdList">VoyageIDリスト</param>
        /// <returns></returns>
        public ValueTask<List<MstContainer>> FetchByContainerSerchListsAsync(List<string> containerNoList, List<string> VesselIdList, List<string> VoyageIdList);
        public ValueTask<bool> FetchByPortscheduleIdAndContainerInfoIdsAndOperatorCdAsync(MstPortschedule portSchedule, List<int> containerInfoIdList);
        public ValueTask<MstContainer> FetchByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd);
        public ValueTask<MstContainer> FetchContainerByBookingIdAndOperatorCdAsync(int bookingId, string operatorCd);
        public ValueTask<MstContainer> FetchByContainerInfoIdOperatorCdAsync(int containerInfoId, string operatorCd);
        public ValueTask<List<MstContainer>> FetchByContainerInfoIdListAndOperatorCdAsync(List<int> containerInfoIdList, string operatorCd);
        public ValueTask<MstContainer?> FetchReeferContainerAsync(string containerNo, string operatorCd);
        public ValueTask<List<MstContainer>> FetchReeferContainersByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<MstContainer> FetctBookingContainerByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd);
        public ValueTask<MstContainer> FetctBlContainerByContainerNoAndOperatorCdAndImpOrExpAsync(string containerNo, string operatorCd);
        public ValueTask<MstContainer> FetctContainerByContainerNoAndOperatorCdAsync(string containerNo, string operatorCd);
        public ValueTask<MstContainer> FetctBlContainerByContainerNoAndVesselCdAndVoyageAsync(string containerNo, string vesselCd, string voyageNo);
        public ValueTask<MstContainer> FetchMstContainerByPortscheduleIdAndOperatorCdAsync(int portscheduleId, string containerNo, string operatorCd);
        public ValueTask<List<MstContainer>> FetchExportContainerByContainerNoAndOperatorCdAsync(List<MstPortschedule> portSchedules, string containerNo, string operatorCd);
        public ValueTask<MstContainer> FetchExportContainerByPortscheduleIdAndOperatorCdAsync(int portScheduleId, string inputContainerNo, string operatorCd);
        public ValueTask<MstContainer> FetchImportContainerByContainerNoAndOperatorCdAsync(string inputContainerNo, string operatorCd);
        public ValueTask<MstContainer> FetchByContainerInfoIdAndDeliveryNoAndOperatorCdAsync(int containerInfoId, string inputDeliveryNo, string operatorCd);
        public ValueTask<MstContainer> FetchExportContainerByContainerNoAndOperatorCdAsync(string inputContainerNo, string operatorCd);
        public ValueTask<MstContainer> FetchByPortscheduleIdAndBookingIdAndConatinerSizeAndContainerTypeAndOperatorCdAsync(MstBooking booking, string containerSize, string containerType, string shippingCd, string operatorCd);
        public ValueTask<string?> FetchLastestDumyContainerNoAsyn();
        public ValueTask<List<MstContainer>> FetchScheduleSummary(int portScheduleId);
        public ValueTask<MstContainer> FetchEmptyContainerInfoAsync(string? inputContainerNo, string operatorCd);
    }
}