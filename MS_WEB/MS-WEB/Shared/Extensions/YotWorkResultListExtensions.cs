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

        public static YotWorkResult FindByOperationCdAndContainerNoAsync(this List<YotWorkResult> yotWorkResultList, string operationCd, string containerNo)
        {
            return yotWorkResultList
                .Where(x =>
                    x.ContainerNo == containerNo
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

        public static int FindFlCount(this List<YotWorkResult> yotWorkResultList, List<string> containerInfoIds)
        {
            var operationCd = "VO";
            return yotWorkResultList
                .Where(x =>
                    x.OperationCd == operationCd
                    && containerInfoIds.Contains(x.ContainerInfoId.ToString()))
                .DistinctBy(x => x.ContainerInfoId)
                .Count();
        }

        public static List<int?> FindByOperationCdAndWorkEntDtAsync(this List<YotWorkResult> yotWorkResultList, string operationCd)
        {
            var workEndDt = DateTime.Now.Date;
            return yotWorkResultList
                .Where(x =>
                    x.OperationCd == operationCd
                    && x.WorkEndDt.Value.Date == workEndDt)
                .Select(x => x.ContainerInfoId)
                .ToList();
        }
    }
}

