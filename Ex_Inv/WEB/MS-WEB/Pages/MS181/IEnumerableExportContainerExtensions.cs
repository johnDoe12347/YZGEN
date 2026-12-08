namespace MS_WEB.Pages.MS181
{
    public static class IEnumerableImportContainerExtensions
    {
        public static IEnumerable<ExportContainer> FilterByContainerStatus(this IEnumerable<ExportContainer> containers, SearchSettings searchSettings)
        {
            var targetContainer = containers.Where(container =>
            (string.IsNullOrWhiteSpace(searchSettings.PortCode) || container.PortCode == searchSettings.PortCode)
            && (searchSettings.FreightformCode == "None" || container.FreightformCode == searchSettings.FreightformCode)
            && (!searchSettings.IsReefer || container.IsReefer == searchSettings.IsReefer)
            && (!searchSettings.IsDanger || container.IsDanger == searchSettings.IsDanger)
            && (!searchSettings.IsDanger || container.IsDanger == searchSettings.IsOverSize)
            && (string.IsNullOrWhiteSpace(searchSettings.GroupListNo) || container.GroupListNo == searchSettings.GroupListNo));

            var bookingNos = searchSettings.BookingNos.Where(bookingNo => !string.IsNullOrWhiteSpace(bookingNo));
            if (!bookingNos.Any()) return targetContainer;

            return targetContainer.Where(container => bookingNos.Contains(container.BookingNo));
        }
    }
}
