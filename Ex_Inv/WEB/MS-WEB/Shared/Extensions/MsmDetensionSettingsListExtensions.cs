using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmDetensionSettingsListExtensions
    {
        public static MsmDetensionSetting FindByShippingCdAndContainerSizeAndTypeAsync(this List<MsmDetensionSetting> msmDetensionSettingsList, string shippingCd,string containerSize,string containerType)
        {
            return msmDetensionSettingsList
                .Where(x => 
                    (string.IsNullOrEmpty(shippingCd) ||
                        x.ShippingCd == shippingCd)
                    && x.ContainerSize == containerSize
                    && x.ContainerType == containerType)
                .FirstOrDefault();
        }
    }
}
