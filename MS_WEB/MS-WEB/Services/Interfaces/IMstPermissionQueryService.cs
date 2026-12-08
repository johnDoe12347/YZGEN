using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPermissionQueryService
    {
        public ValueTask<MstPermission?> FetchImportPermissionAsync(MstBl bl, MstContainer container);
        public ValueTask<MstPermission?> FetchPermissionAsync(MstBl bl, MstContainer container);
        public ValueTask<MstPermission> FetchByPermitIdAsync(int permitId);
        public ValueTask<List<MstPermission>> FetchByBlIdAsync(int blId);
        public ValueTask<List<MstPermission>> FetchByBookingIdAsync(int bookingId);
        public ValueTask<MstPermission> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstPermission>> FetchAllAsync();
        public ValueTask<MstPermission> FetchByContainerInfoIdAndPortscheduleIdAsync(int containerInfoId, int portscheduleId);
        public ValueTask<bool> HasSamePermissionAsync(int permissionId, DateTime? updateDt);
        public ValueTask<MstPermission?> FetchByIdAsync(int id);
        public ValueTask<List<MstPermission>> FetchByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<List<MstPermission>> FetchByContainersInfoIdAsync(int containerInfoId);
        public ValueTask<bool> IsUsingSameContainerAsync(int containerInfoId);
        public ValueTask<List<MstPermission>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        public ValueTask<List<MstPermission>> FetchByContainerInfoIdAndDsListAsync(List<int> containerInfoIdList);
        public ValueTask<MstPermission> FetchByContainerInfoIdAndImpOrExpAsync(int containerInfoId, int impOrExp);
        public ValueTask<MstPermission?> FetchExportPermissionAsync(MstContainer container);
        public ValueTask<List<MstPermission>> FetchByReexportPeriodAsync(DateTime? reexportPeriodTo);
        public ValueTask<List<MstPermission>> FetchAllMstPermissionAsync();
        public ValueTask<List<MstPermission>> FetchExportPermissionListAsync(List<int> containerInfoIds, List<int?> bookingIds, List<int?> portscheduleIds);
        public ValueTask<List<MstPermission>> FetchImportPermissionListAsync(List<int> containerInfoIds, List<int?> portscheduleIds, List<int> blIds);
        public ValueTask<MstPermission> FetchByGateOutReceptDateAndPlacardNoAsync(string placardNo);
        public ValueTask<MstPermission> FetchByContainerNoAndGateInReceptDateAsync(string containerNo, DateTime GateInDate);
        public ValueTask<MstPermission> FetchByContainerNoAndGateOutDateAsync(string containerNo, DateTime GateOutDate);
        public ValueTask<MstPermission> FetchBlIdAsync(int blId);
        public ValueTask<List<MstPermission>> FetchBilledContainerPermissionsAsync(IEnumerable<MstPortschedule> mstPortschedules);
        public ValueTask<List<MstPermission>> FetchByPortScheduleIdAndLdListNoAsync(int portScheduleId, string ldListNo);
    }
}