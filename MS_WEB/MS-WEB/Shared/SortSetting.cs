using MS_WEB.Shared.Components.TableComponent;

namespace MS_WEB.Shared
{
    public class SortSetting<TItem>
    {
        public bool Applies => Order != SortOrder.Default;
        public SortOrder Order { get; set; } = SortOrder.Default;
        public Func<IEnumerable<TItem>, IEnumerable<TItem>> DefaultSortFunc { get; set; }
        public Func<IEnumerable<TItem>, IEnumerable<TItem>> AscendingSortFunc { get; set; }
        public Func<IEnumerable<TItem>, IEnumerable<TItem>> DescendingSortFunc { get; set; }

        public SortSetting(Func<IEnumerable<TItem>, IEnumerable<TItem>> defaultSortFunc
            , Func<IEnumerable<TItem>, IEnumerable<TItem>> ascendingSortFunc
            , Func<IEnumerable<TItem>, IEnumerable<TItem>> descendingSortFunc)
        {
            DefaultSortFunc = defaultSortFunc;
            AscendingSortFunc = ascendingSortFunc;
            DescendingSortFunc = descendingSortFunc;
        }
    }

    public enum SortOrder
    {
        Descending = -1,
        Default,
        Ascending,
    }
}
