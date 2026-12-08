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

        public static List<int?> CreateContainerInfoIdList(this List<MstInspection> inspectionList)
        {
            return inspectionList
                .Select(inspection => inspection.ContainerInfoId)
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
    }
}
