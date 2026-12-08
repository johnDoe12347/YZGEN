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

        public static DateTime? FindPickDtByContainerInfoId(this List<MstPermission> permissionList, int containerInfoId)
        {
            return permissionList
                .FirstOrDefault(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId)?.PickDt;
        }

        public static DateTime? FindGateInDateTimeByContainerInfoId(this List<MstPermission> permissionList, int containerInfoId)
        {
            return permissionList
                .FirstOrDefault(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId)?.GateInDate;
        }

        public static int FindByContainerInfoIdList(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && !string.IsNullOrEmpty(c.DsListNo))
                .Count();
        }

        public static int FindContainerByGateInDate(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && c.ImpOrExp == 1
                    && c.GateInDate.HasValue)
                .Count();
        }

        public static int FindContainerByGateInFlg(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && c.ImpOrExp == 1
                    && c.EmptyGateInFlg == 1)
                .Count();
        }

        public static int FindContainerByIcolt(this List<MstPermission> mstPermissionList, List<string> containerInfoIdList)
        {
            return mstPermissionList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && c.ImpOrExp == 1
                    && c.IcoltDiv == 0
                    && !string.IsNullOrEmpty(c.IcoltPermissionNo))
                .Count();
        }

        public static List<int> FindContainerInfoId(this List<MstPermission> mstPermissionList)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null)
                .Select(c => c.ContainerInfoId.GetValueOrDefault())
                .ToList();
        }

        public static MstPermission? FetchExportPermissionAsync(this List<MstPermission> mstPermissionList, MstContainer container)
        {
            return mstPermissionList
                .Where(c =>
                    c.PortScheduleId == container.PortScheduleId
                    && c.BookingId == container.BookingId
                    && c.ContainerInfoId == container.ContainerInfoId)
                .FirstOrDefault();
        }

        public static MstPermission FetchImportPermissionAsync(this List<MstPermission> permissionList, MstBl bl, MstContainer container)
        {
            return permissionList
                .SingleOrDefault(x =>
                     x.BlId == bl.BlId
                    && x.PortScheduleId == container.PortScheduleId
                    && x.ContainerInfoId == container.ContainerInfoId);

        }

        public static MstPermission? Find(this List<MstPermission> permissionList, MstBl bl, MstContainer container)
            => permissionList.SingleOrDefault(x
                => x.DeleteFlg == 0
                && x.BlId == bl.BlId
                && x.ContainerInfoId == container.ContainerInfoId
                && x.PortScheduleId == container.PortScheduleId);

        public static MstPermission FindDoDateByBlId(this List<MstPermission> mstPermissionList, int blId)
        {
            return mstPermissionList
                .Where(c => c.BlId == blId)
                .FirstOrDefault();
        }

        public static List<MstPermission> FetchImportPermissionList(this List<MstPermission> permissionList, MstBl bl, MstContainer container)
        {
            return permissionList
                .Where(x =>
                     x.BlId == bl.BlId
                     && x.PortScheduleId == container.PortScheduleId
                     && x.ContainerInfoId == container.ContainerInfoId)
                .ToList();
        }

        public static int FindGateOutDate(this List<MstPermission> permissionList)
        {
            return permissionList
                .Where(c => c.PickDt != null)
                .Select(c => c.GateOutDate.ToString())
                .Count();
        }

        public static int FindLdListNo(this List<MstPermission> permissionList)
        {
            return permissionList
                .Where(c => !string.IsNullOrWhiteSpace(c.LdListNo))
                .Count();
        }

        public static int FindGateInDateByContainerInfoId(this List<MstPermission> permissionList, List<string> containerInfoIdList)
        {
            return permissionList
                .Where(c =>
                    c.ImpOrExp == 2
                    && c.GateInDate != null)
                .Count();
        }

        public static int FindPermitNoByContainerInfoId(this List<MstPermission> permissionList, List<string> containerInfoIdList)
        {
            return permissionList
                .Where(c =>
                    c.ImpOrExp == 2
                    && !string.IsNullOrWhiteSpace(c.PermitNo))
                .Count();
        }

        public static string? FindDsListNo(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.DsListNo;
        }

        public static string? FindDsListDate(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.DsListDate?.ToString("MM/dd");
        }

        public static string? FindIcoltDiv(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            var icoltDivValue = mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.IcoltDiv;

            return icoltDivValue switch
            {
                0 => "IC",
                1 => "OLT",
                _ => string.Empty
            };
        }

        public static string? FindIcoltPermissionNo(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.IcoltPermissionNo;
        }

        public static string? FindIcoltPermissionDate(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.IcoltPermissionDate?.ToString("MM/dd");
        }

        public static string? FindGateOutReceptDate(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .FirstOrDefault(p => p.ContainerInfoId == containerInfoId)?.GateOutReceptDate?.ToString("MM/dd");
        }

        public static string FindDeliveryDate(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null
                    && c.ContainerInfoId == containerInfoId)
                .Select(x => x.DeliveryDate.ToString("MM/dd"))
                .FirstOrDefault();
        }

        public static string FindLdListNo(this List<MstPermission> mstPermissionList, int bookingId)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null
                    && c.BookingId == bookingId)
                .Select(x => x.LdListNo)
                .FirstOrDefault();
        }

        public static string FindLdListDate(this List<MstPermission> mstPermissionList, int bookingId)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null
                    && c.BookingId == bookingId)
                .Select(x => x.LdListDate.ToString("MM/dd"))
                .FirstOrDefault();
        }

        public static string FindGateOutDateByContainerInfoIds(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null
                    && c.ContainerInfoId == containerInfoId)
                .Select(x => x.GateOutDate.ToString("MM/dd"))
                .FirstOrDefault();
        }

        public static string FindGateInDateByContainerInfoId(this List<MstPermission> mstPermissionList, int containerInfoId)
        {
            return mstPermissionList
                .Where(c => c.ContainerInfoId != null
                    && c.ContainerInfoId == containerInfoId)
                .Select(x => x.GateInDate.ToString("MM/dd"))
                .FirstOrDefault();
        }
    }
}
