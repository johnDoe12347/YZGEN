using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDetensionSettingQueryService
    {
        public ValueTask<List<MsmDetensionSetting>> FetchByShippingCdAsync(string shippingCd);
        public ValueTask<List<MsmDetensionSetting>> FetchByContainerSizeAndTypeAndShippingCdAsync(string containerSize,string containerType, string shippingCd);
        public ValueTask<List<MsmDetensionSetting>> FetchAllAsync();
    }
}
