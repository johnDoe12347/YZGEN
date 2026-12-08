using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class YotWorkResultListExtensions
    {
        public static int FindContainerCountByContainerInfoIdList(this List<YotWorkResult> yotWorkResultList, List<string> containerInfoIdList)
        {
            return yotWorkResultList
                .Where(x => containerInfoIdList.Contains(x.ContainerInfoId.ToString()))
                .Count();
        }

        public static YotWorkResult FindByContainerInfoIdList(this List<YotWorkResult> yotWorkResultList, int containerInfoId)
        {
            return yotWorkResultList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }

        public static YotWorkResult FindByContainerInfoIdListOrderByWorkEndDate(this List<YotWorkResult> yotWorkResultList, int containerInfoId)
        {
            return yotWorkResultList
                .OrderByDescending(x => x.WorkEndDt)
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }

        public static List<int> FindContainerInfoIdList(this List<YotWorkResult> yotWorkResultList)
        {
            return yotWorkResultList
                .Select(x => Convert.ToInt32(x.ContainerInfoId))
                .ToList();
        }

        public static bool IsUsingSameContainer(this List<YotWorkResult> yotWorkResultList, int containerInfoId)
        {
            return yotWorkResultList
                .Any(x => x.ContainerInfoId == containerInfoId);
        }

        public static YotWorkResult FindByOperationCdAndContainerInfoIdAsync(this List<YotWorkResult> yotWorkResultList, string operationCd, int containerInfoId)
        {
            return yotWorkResultList
                .Where(x =>
                    x.ContainerInfoId == containerInfoId
                    && x.OperationCd == operationCd)
                .OrderByDescending(x => x.WorkEndDt)
                .FirstOrDefault();
        }

        public static List<int?> FindByOperationCd(this List<YotWorkResult> yotWorkResultList)
        {
            var operationCd = "VO";
            return yotWorkResultList
                .Where(x => x.OperationCd == operationCd)
                .Select(x => x.ContainerInfoId)
                .ToList();
        }

        public static List<YotWorkResult> FindEiCount(this List<YotWorkResult> yotWorkResultList, List<string> containerInfoIds, string operationCd)
        {
            return yotWorkResultList
                .Where(x =>
                    x.OperationCd == operationCd
                    && containerInfoIds.Contains(x.ContainerInfoId.ToString()))
                .ToList();
        }

        public static int FindFlCount(this List<YotWorkResult> yotWorkResultList)
        {
            return yotWorkResultList
                .Where(x =>
                    (string.IsNullOrWhiteSpace(x.PreviousTerminalCd)))
                .DistinctBy(x => x.ContainerInfoId)
                .Count();
        }

        public static List<YotWorkResult> FindOutOfManageStatus(this List<YotWorkResult> yotWorkResultList)
        {
            var resultList = yotWorkResultList
                .OrderByDescending(x => x.ContainerInfoId)
                .ToList();

            return resultList
                .Where(x => InventoryStatus.IsOutOfManage(x.InventoryStatusTo))
                .OrderByDescending(x => x.WorkEndDt)
                .ToList();
        }

        public static List<YotWorkResult> FindIsManageStatus(this List<YotWorkResult> yotWorkResultList)
        {
            var resultList = yotWorkResultList
                .OrderByDescending(x => x.ContainerInfoId)
                .ToList();

            return resultList
                .Where(x => InventoryStatus.IsManage(x.InventoryStatusTo))
                .OrderByDescending(x => x.WorkEndDt)
                .ToList();
        }
    }
}
