using MS_WEB.Shared.Components.TableComponent;

namespace MS_WEB.Shared
{
    public class FilterSetting<TItem>
    {
        public bool Applies { get; set; } = false;
        public string SearchString { get; set; } = string.Empty;
        public Func<IEnumerable<TItem>, CustomColumn<TItem>, IEnumerable<TItem>> FilterFunc { get; set; }

        public FilterSetting(Func<IEnumerable<TItem>, CustomColumn<TItem>, IEnumerable<TItem>> func)
        {
            FilterFunc = func;
        }
    }
}
