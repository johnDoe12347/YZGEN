namespace MS_WEB.Pages.MS028
{
    public record ProximityAlert
    {
        public double Top { get; set; } = default;
        public decimal Left { get; set; } = default;
        public decimal Length { get; set; } = default;

        public string BuildStyle()
        {
            var style = "display:none;";
            try
            {
                var styles = new string[]
                {
                    $"top: {Top}px;",
                    $"left: {Left}px;",
                    $"width: {Length}px;"
                };

                style = string.Join(" ", styles);
            }
            catch
            {
                style = "display:none;";
            }

            return style;

        }
    }
}
