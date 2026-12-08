using Microsoft.AspNetCore.Components;

namespace MS_WEB.Shared.Components.TableComponent
{
    public partial class SortButton<TItem>
    {
        [Parameter]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public string ButtonClass { get; set; } = string.Empty;
        [Parameter]
        public SortSetting<TItem>? Setting { get; set; }
        [Parameter]
        public EventCallback<SortSetting<TItem>> SettingChanged { get; set; }
        [Parameter]
        public Action? OnSort { get; set; }

        private string ImageSource
        {
            get
            {
                if (Setting is null)
                    return string.Empty;

                return Setting.Order switch
                {
                    SortOrder.Default => "css/bootstrap/bootstrap-icons-1.10.5/arrow-down-up.svg",
                    SortOrder.Ascending => "css/bootstrap/bootstrap-icons-1.10.5/sort-down-alt.svg",
                    SortOrder.Descending => "css/bootstrap/bootstrap-icons-1.10.5/sort-up.svg",
                    _ => string.Empty,
                };
            }
        }

        private async ValueTask Button_OnClickAsync()
        {
            await SwitchSortOrderAsync();
            OnSort?.Invoke();
        }

        private async ValueTask SwitchSortOrderAsync()
        {
            if (Setting is null)
                return;

            Setting.Order = Setting.Order switch
            {
                SortOrder.Default => SortOrder.Ascending,
                SortOrder.Ascending => SortOrder.Descending,
                SortOrder.Descending => SortOrder.Default,
                _ => SortOrder.Default,
            };

            await SettingChanged.InvokeAsync(Setting);
        }
    }
}
