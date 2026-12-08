namespace MS_WEB.Pages.MS180
{
    public static class IEnumerableImportContainerExtensions
    {
        public static IEnumerable<ImportContainer> FilterByContainerStatus(this IEnumerable<ImportContainer> containers, SearchSettings searchSettings)
        {
            var targetContainer = containers.Where(container =>
            (searchSettings.FreightformCode == "None" || container.FreightformCode == searchSettings.FreightformCode)
            && (!searchSettings.IsReefer || container.IsReefer == searchSettings.IsReefer)
            && (!searchSettings.IsDanger || container.IsDanger == searchSettings.IsDanger)
            && (!searchSettings.IsDanger || container.IsDanger == searchSettings.IsOverSize)
            && (string.IsNullOrWhiteSpace(searchSettings.GroupListNo) || container.GroupListNo == searchSettings.GroupListNo));

            var blNos = searchSettings.BlNos.Where(blNo => !string.IsNullOrWhiteSpace(blNo));
            if (!blNos.Any()) return targetContainer;

            return targetContainer.Where(container => blNos.Contains(container.BlNo));
        }
    }
}

