using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmCommonChangeQueryService
    {
        public ValueTask<MsmCommonChange> FetchByContainerSizeAndTypeAndHeightAsync(MsmContainer mstContainer);
        public ValueTask<MsmCommonChange> FetchByContainerSizeAndTypeAndHeightAsync(MstContainer mstContainer);
        public ValueTask<List<MsmCommonChange>> FetchAllAsync();
        public ValueTask<bool> HasSameCommonChangesAsync(string commonDiv, string commonCd);
    }
}
