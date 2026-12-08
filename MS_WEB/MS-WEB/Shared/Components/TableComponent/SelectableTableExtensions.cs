namespace MS_WEB.Shared.Components.TableComponent
{
    public static class SelectableTableExtensions
    {
        public static IEnumerable<TItem> Filter<TItem>(this IEnumerable<TItem> source, IEnumerable<CustomColumn<TItem>> columns)
        {
            foreach (var column in columns)
            {
                if (!column.FilterSetting.Applies)
                    continue;

                source = column.FilterSetting.FilterFunc(source, column);
            }

            return source;
        }
        public static IEnumerable<TItem> Sort<TItem>(this IEnumerable<TItem> source, IEnumerable<CustomColumn<TItem>> columns)
        {
            foreach (var column in columns)
            {
                if (!column.SortSetting.Applies)
                    continue;

                source = column.SortSetting.Order switch
                {
                    SortOrder.Default => column.SortSetting.DefaultSortFunc(source),
                    SortOrder.Ascending => column.SortSetting.AscendingSortFunc(source),
                    SortOrder.Descending => column.SortSetting.DescendingSortFunc(source),
                    _ => column.SortSetting.DefaultSortFunc(source),
                };
            }

            return source;
        }
    }
}
