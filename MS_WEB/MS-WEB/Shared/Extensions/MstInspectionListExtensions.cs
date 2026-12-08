using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstInspectionListExtensions
    {
        public static List<string?> CreateInspectionContentsDivList(this List<MstInspection> inspectionList)
        {
            return inspectionList
                .Select(inspection => inspection.InspectionContentsDiv.ToString())
                .Distinct()
                .ToList();
        }

        public static List<int> CreateContainerInfoIdList(this List<MstInspection> inspectionList)
        {
            return inspectionList
                .Select(inspection => inspection.ContainerInfoId.GetValueOrDefault())
                .Distinct()
                .ToList();
        }

        public static List<string?> CreateVesselCdList(this List<MstInspection> inspectionList)
        {
            return inspectionList
                .Select(inspection => inspection.VesselCd)
                .Distinct()
                .ToList();
        }

        public static List<int?> CreatePortscheduleIdList(this List<MstInspection> inspectionList)
        {
            return inspectionList
                .Select(inspection => inspection.PortScheduleId)
                .Distinct()
                .ToList();
        }

        public static MstInspection? Find(this List<MstInspection> inspectionList, MstContainer container)
        {
            return inspectionList
                .FirstOrDefault(x =>
                    x.PortScheduleId == container.PortScheduleId
                    && x.ContainerInfoId == container.ContainerInfoId);
        }

        public static MstInspection? FindInspectionCd(this List<MstInspection> inspectionList, int containerInfoId)
        {
            return inspectionList.FirstOrDefault(x => x.ContainerInfoId == containerInfoId);
        }

        public static List<MstInspection> FetchImportInspectionList(this List<MstInspection> inspectionList, MstContainer container)
        {
            return inspectionList
                .Where(x => x.ContainerInfoId == container.ContainerInfoId)
                .ToList();
        }

        public static List<string> FindInspectionNm(this List<MstInspection> inspectionList, List<int> containerInfoIds)
        {
            return inspectionList
                .Where(x => containerInfoIds.Contains(Convert.ToInt32(x.ContainerInfoId)))
                .Select(x => x.InspectionNm)
                .ToList();
        }

        public static List<string> FindInspectionDate(this List<MstInspection> inspectionList, List<int> containerInfoIds)
        {
            return inspectionList
                .Where(x => containerInfoIds.Contains(Convert.ToInt32(x.ContainerInfoId)))
                .Select(x => x.InspectionDate.ToString("MM/dd"))
                .ToList();
        }

        public static string? FindInspectionNm(this List<MstInspection> inspectionList, int containerInfoId)
        {
            return inspectionList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId)?.InspectionNm;
        }

        public static string? FindInspectionDate(this List<MstInspection> inspectionList, int containerInfoId)
        {
            return inspectionList
                .FirstOrDefault(x => x.ContainerInfoId == containerInfoId)?.InspectionDate?.ToString("MM/dd");
        }

        public static MstInspection? FetchInspectionNmAsync(this List<MstInspection> mstInspectionNmList, int containerInfoId)
        {
            return mstInspectionNmList
                .FirstOrDefault(c => c.ContainerInfoId == containerInfoId);
        }
    }
}
