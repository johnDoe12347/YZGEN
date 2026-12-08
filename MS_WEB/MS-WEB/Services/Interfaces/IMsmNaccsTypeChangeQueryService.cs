using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmNaccsTypeChangeQueryService
    {
        public ValueTask<MsmNaccsTypeChange> FetchByContainerSizeAndContainerTypeAsync(string containerSize, string containerType);
        public ValueTask<MsmNaccsTypeChange> FetchByContainerSizeContainerTypeAndContainerHeightAsync(string containerSize, string containerType, string containerHeight);
        public ValueTask<MsmNaccsTypeChange> FetchBySizeHeightAndTypeAsync(string naccssize, string naccsheight, string naccstype);
        public ValueTask<bool> FetchBySizeHeightAsync(string naccssize, string naccsheight);
        public ValueTask<bool> FetchByTypeAsync(string naccstype);
        public ValueTask<MsmNaccsTypeChange> FetchByContainerSizeContainerHeightAsync(string containerSize, string containerHeight);
        public ValueTask<MsmNaccsTypeChange> FetchByContainerTypeAsync(string containerType);
    }
}
