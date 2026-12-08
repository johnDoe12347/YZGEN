using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmHsItemListExtensions
    {
        public static MsmHsItem? FindByHsCd(this List<MsmHsItem> msmHsItems, string hsCd)
        {
            return msmHsItems.Where(msmHsItem => msmHsItem.HsCd == hsCd).SingleOrDefault();
        }

        public static List<MsmHsItem> FindOrderByHsCd(this List<MsmHsItem> hsItemList)
        {
            return hsItemList
                .Where(c => !string.IsNullOrWhiteSpace(c.HsCd))
                .OrderBy(c => c.HsCd)
                .ToList();
        }
    }
}
