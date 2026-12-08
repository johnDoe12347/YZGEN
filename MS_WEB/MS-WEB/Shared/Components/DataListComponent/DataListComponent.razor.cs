using Microsoft.AspNetCore.Components;
using MS_WEB.Data;

namespace MS_WEB.Shared.Components.DataListComponent
{
    public partial class DataListComponent<TItem>
    {
        [Parameter]
        public Type T { get; set; }
        [Parameter]
        public string SelectValue { get; set; } = "";
        [Parameter]
        public string Id { get; set; } = "";
        [Parameter]
        public EventCallback<string> SelectValueChanged { get; set; }
        [Parameter]
        public List<TItem> Items { get; set; } = new();
        [Parameter]
        public System.Linq.Expressions.Expression<Func<TItem, string>> Value { get; set; }
        [Parameter]
        public System.Linq.Expressions.Expression<Func<TItem, string>> Text { get; set; }
        [Parameter]
        public Action<ChangeEventArgs>? OnChange { get; set; }
        [Parameter]
        public string Style { get; set; } = "";
        [Parameter]
        public string Class { get; set; } = "";
        [Parameter]
        public int MaxLength { get; set; } = 1;

        private async ValueTask SelectBox_OnInputAsync(ChangeEventArgs e)
        {
            if (e.Value?.ToString() is string value)
            {
                SelectValue = value.Replace(" ", "");
                await SelectValueChanged.InvokeAsync(SelectValue);
            }
        }

        private List<TItem> GetList(string? input)
        {
            if (!string.IsNullOrEmpty(input))
                return Items
                    .Where(item => (Value.Compile().Invoke(item))
                        ?.StartsWith(input, StringComparison.OrdinalIgnoreCase)
                        ?? false)
                    .ToList();
            else
                return Items;
        }

        private async ValueTask SelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            SelectValue = e.Value?.ToString()?.Replace(" ", "") ?? "";
            await SelectValueChanged.InvokeAsync(SelectValue);

            OnChange?.Invoke(e);
        }
    }
}
