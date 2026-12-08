using Microsoft.AspNetCore.Components;

namespace MS_WEB.Shared.Components.TableComponent
{
    public partial class CustomColumn<TItem>
    {
        [Parameter]
        public CustomColumn<TItem>? Model
        {
            get => _model;
            set
            {
                _model = value;
                if (_model is null)
                    return;

                Name = _model.Name;
                FilterSetting = _model.FilterSetting;
                SortSetting = _model.SortSetting;
                Style = _model.Style;
            }
        }
        [Parameter]
        public string Name { get; set; }
        [Parameter]
        public FilterSetting<TItem> FilterSetting { get; set; }
        [Parameter]
        public SortSetting<TItem> SortSetting { get; set; }
        [Parameter]
        public string Style { get; set; } = "";
        [Parameter]
        public Action? OnSettingChanged { get; set; }

        private CustomColumn<TItem>? _model;
        private readonly string _id = Guid.NewGuid().ToString();

        public CustomColumn() { }

        public CustomColumn(string name, FilterSetting<TItem> filterSetting, SortSetting<TItem> sortSetting, string style = "")
        {
            Name = name;
            FilterSetting = filterSetting;
            SortSetting = sortSetting;
            Style = style;
        }

        private void Column_OnSettingChanged()
        {
            OnSettingChanged?.Invoke();
        }
    }
}
