using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDetensionSettingsQueryService
    {
        public ValueTask<List<MsmDetensionSetting>> FetchAllAsync();
        public ValueTask<MsmDetensionSetting?> FetchByShippingCode(string shippingCode, string containerSize, string containerType);
    }
}
