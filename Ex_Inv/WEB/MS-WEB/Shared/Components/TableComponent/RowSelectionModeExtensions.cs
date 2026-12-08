namespace MS_WEB.Shared.Components.TableComponent
{
    public static class RowSelectionModeExtensions
    {
        public static bool IsDisabled(this RowSelectionMode mode)
            => mode == RowSelectionMode.Disable;
        public static bool IsSingle(this RowSelectionMode mode)
            => mode == RowSelectionMode.Single;
        public static bool IsMultiple(this RowSelectionMode mode)
            => mode == RowSelectionMode.Multiple;
    }
}
