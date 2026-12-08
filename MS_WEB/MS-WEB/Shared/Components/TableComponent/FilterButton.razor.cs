using Microsoft.AspNetCore.Components;

namespace MS_WEB.Shared.Components.TableComponent
{
    public partial class FilterButton<TItem>
    {
        [Parameter]
        public string ButtonClass { get; set; } = string.Empty;
        [Parameter]
        public FilterSetting<TItem>? Setting { get; set; }
        [Parameter]
        public EventCallback<FilterSetting<TItem>> SettingChanged { get; set; }
        [Parameter]
        public Action? OnFilter { get; set; }

        private string _popUpStyle = string.Empty;
        private ElementReference _filterTextBox;
        private string _filterString = string.Empty;
        private string _imageSource
        {
            get
            {
                if (Setting is null)
                    return string.Empty;

                return Setting.Applies switch
                {
                    false => "css/bootstrap/bootstrap-icons-1.10.5/funnel.svg", 
                    true => "css/bootstrap/bootstrap-icons-1.10.5/funnel-fill.svg",
                };
            }
        }

        private async ValueTask ShowTextBoxButton_OnClickAsync()
        {
            if (ShowsPopUp())
                await ClosePopUpAsync();
            else
                OpenPopUp();
        }

        private bool ShowsPopUp()
        {
            return _popUpStyle.Any();
        }

        private async ValueTask ClosePopUpAsync()
        {
            await ChangeStatusAsync();
            _popUpStyle = string.Empty;
            OnFilter?.Invoke();
        }

        private async ValueTask ChangeStatusAsync()
        {
            if (Setting is null)
                return;

            Setting.Applies = !string.IsNullOrWhiteSpace(_filterString);
            Setting.SearchString = _filterString;
            await SettingChanged.InvokeAsync(Setting);
        }

        private void OpenPopUp()
        {
            _popUpStyle = "display: inline;";
        }

        private async ValueTask FocusFilterTextBoxAsync()
        {
            await _filterTextBox.FocusAsync();
        }
    }
}
