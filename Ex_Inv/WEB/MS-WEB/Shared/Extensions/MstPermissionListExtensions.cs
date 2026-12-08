using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstPermissionListExtensions
    {
        public static MstPermission FindByContainerInfoId(this List<MstPermission> permissionList, int containerInfoId)
        {
            return permissionList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }
        
        public static int FindByContainerInfoIdList(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && !string.IsNullOrEmpty(c.DsListNo))
                .Count();
        }

        public static int FindCountEpPlanCountByContainerInfoIdList(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString()))
                .Count();
        }

        public static int FindCountEpResultCountByContainerInfoIdList(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && c.EpPermitFlg == 1)
                .Count();
        }

        public static List<int> FindContainerInfoId(this List<MstPermission> mstPermissionList)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null)
                .Select(c => c.ContainerInfoId.GetValueOrDefault())
                .ToList();
        }
    }
}
