using MS_WEB.Data;
using MS_WEB.Pages.MS183;
using MS_WEB.Pages.MS192;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPermissionCommandService
    {
        public ValueTask SaveAsync(MstPermission permission);
        public ValueTask SaveAsync(IEnumerable<MstPermission> permissions);
        public ValueTask DeleteAsync(MstPermission permission);
        public ValueTask MS010SaveAsync(List<MstBl> mstBlList, DateTime? reckoningDate, DateTime? endDate, int freetimePeriod);
        public ValueTask SaveDischargeListPermissionNoAndDateAsync(Pages.MS180.ImportContainer importContainer);
        public ValueTask SaveLoadingListPermissionNoAndDateAsync(Pages.MS181.ExportContainer exportContainer);
        public ValueTask MS183UpdateAsync(List<ReexportPeriodDataForGridView> reexportContainerList, string userName);
        public ValueTask SaveImportGateOutPermissionAsync(MstPermission permission);
        public ValueTask MS192UpdateAsync(ContainerList container, string userName);
        public ValueTask MS014SaveAsync(MstPermission permission);
        public ValueTask SaveExtendedFreeTimeAsync(MstPermission permission);
        public ValueTask UpdateFreeTimeBlAsync(List<MstPermission> permissionList);
        public ValueTask UpdateFreeTimeContainerAsync(List<MstPermission> containerToUpdate);
    }
}
