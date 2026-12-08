using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmImdgUnListExtensions
    {
        public static List<MsmImdgUn> FindImdg(this List<MsmImdgUn> imdgUnList)
        {
            var imdgDiv = 1;
            return imdgUnList
                .Where(d =>
                    !string.IsNullOrWhiteSpace(d.ImdgUnCd)
                    && d.ImdgUnDiv == imdgDiv)
                .OrderBy(d => d.ImdgUnCd)
                .ToList();
        }

        public static List<MsmImdgUn> FindUn(this List<MsmImdgUn> imdgUnList)
        {
            var unDiv = 2;
            return imdgUnList
                .Where(d =>
                    !string.IsNullOrWhiteSpace(d.ImdgUnCd)
                    && d.ImdgUnDiv == unDiv)
                .OrderBy(d => d.ImdgUnCd)
                .ToList();
        }
    }
}
