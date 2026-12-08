using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPermissionQueryService
    {
        public ValueTask<MstPermission?> FetchImportPermissionAsync(MstBl bl, MstContainer container);
        public ValueTask<MstPermission?> FetchPermissionAsync(MstBl bl, MstContainer container);
        public ValueTask<MstPermission> FetchByPermitIdAsync(int permitId);
        public ValueTask<List<MstPermission>> FetchByBlIdAsync(int blId);
        public ValueTask<MstPermission> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstPermission>> FetchAllAsync();
        public ValueTask<MstPermission> FetchByContainerInfoIdAndPortscheduleIdAsync(int containerInfoId, int portscheduleId);
        public ValueTask<bool> HasSamePermissionAsync(int permissionId, DateTime? updateDt);
        public ValueTask<MstPermission?> FetchByIdAsync(int id);
        public ValueTask<List<MstPermission>> FetchByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<List<MstPermission>> FetchByContainersInfoIdAsync(int containerInfoId);
        public ValueTask<bool> IsUsingSameContainerAsync(int containerInfoId);
        public ValueTask<List<MstPermission>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        public ValueTask<MstPermission> FetchByContainerInfoIdAndImpOrExpAsync(int containerInfoId, int impOrExp);
        public ValueTask<MstPermission?> FetchExportPermissionAsync(MstContainer container);
        public ValueTask<List<MstPermission>> FetchByReexportPeriodAsync(DateTime? reexportPeriodTo);
        public ValueTask<List<MstPermission>> FetchAllMstPermissionAsync();

    }
}