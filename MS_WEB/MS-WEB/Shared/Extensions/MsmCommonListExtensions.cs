using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmCommonListExtensions
    {
        public static string FindContainerHeight(this List<MsmCommon> msmCommons, string containerType)
        {
            var targetContainer = msmCommons
                .Where(common => common.DeleteFlg == 0)
                .Where(common => common.CommonCd == containerType)
                .SingleOrDefault();

            return targetContainer.Value2;
        }

        public static MsmCommon FindByPackageCd(this List<MsmCommon> msmCommons, string packageCd)
        {
            return msmCommons.Where(msmCommon => msmCommon.CommonCd == packageCd).SingleOrDefault();
        }

        public static string? FindValueByCommonCd(this List<MsmCommon> msmCommonList, string commonCd)
        {
            return msmCommonList
                .SingleOrDefault(msmCommon => msmCommon.CommonCd == commonCd)
                .Value1;
        }

        public static string? FindNaccsTypeNameByNaccsType(this List<MsmCommon> msmCommonList, string naccsType)
        {
            return msmCommonList
                .FirstOrDefault(msmCommon => msmCommon.CommonCd == naccsType)
                .Value1;
        }

        public static MsmCommon? FindByInspectionContentsDiv(this List<MsmCommon> commonList, string inspectionContentsDiv)
        {
            return commonList
                .FirstOrDefault(common => common.CommonCd == inspectionContentsDiv);
        }

        public static string FindInspectionContentsDivNameByInspectionContentsDiv(this List<MsmCommon> msmCommonList, string inspectionContentsDiv)
        {
            return msmCommonList
                .FirstOrDefault(inspection => inspection.CommonCd == inspectionContentsDiv)?.Value1;
        }

        public static string FindInspectionNmByInspectionCd(this List<MsmCommon> msmCommonList, string inspectionCd)
        {
            return msmCommonList
                .FirstOrDefault(inspection => inspection.CommonCd == inspectionCd)?.Value1;
        }

        public static string FindValue5ByCommonCd(this List<MsmCommon> msmCommonList, string commonCd)
        {
            return msmCommonList
                .FirstOrDefault(inspection => inspection.CommonCd == commonCd)?.Value5;
        }

        public static MsmCommon? FindByCommonCd(this List<MsmCommon> msmCommons, string CommonCd)
        {
            return msmCommons.FirstOrDefault(x => x.CommonCd == CommonCd);
        }

        public static string? FindValueOneByCommonCd(this List<MsmCommon> msmCommonList, string commonCd)
        {
            var msmCommon = msmCommonList
                .SingleOrDefault(x => x.CommonCd == commonCd);

            return msmCommon == null ? "" : msmCommon.Value1;
        }

        public static MsmCommon FindByBerthCd(this List<MsmCommon> msmCommons, string berthCd)
        {
            return msmCommons.Where(msmCommon => msmCommon.CommonCd == berthCd).SingleOrDefault();
        }

        public static List<MsmCommon> FindOrderByCommonCd(this List<MsmCommon> commonList)
        {
            return commonList
                .Where(c => !string.IsNullOrWhiteSpace(c.CommonCd))
                .OrderBy(c => c.CommonCd)
                .ToList();
        }

        public static string FindCommonCdOrderByCommonCd(this List<MsmCommon> commonList)
        {
            var msmCommon = commonList
               .OrderBy(c => c.CommonCd)
               .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.CommonCd));

            return msmCommon == null ? "" : msmCommon.CommonCd;
        }
    }
}
