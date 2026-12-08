using MS_WEB.Pages.MS006;
using MS_WEB.Pages.MS195;

namespace MS_WEB.Shared.Extensions
{
    public static class BlDataForViewListExtensions
    {
        public static bool HasSameBlNo(this List<BlSplitForView> blDataForViews, string blNo)
        {
            return blDataForViews
                .Where(splitedBl => splitedBl.BlNo == blNo)
                .Count() > 1;
        }

        public static bool MS195HasSameBlNo(this List<BlSplitDataForView> blSplitDataForViews, string blNo)
        {
            return blSplitDataForViews
                .Where(splitedBl => splitedBl.BlNo == blNo)
                .Count() > 1;
        }
    }
}
