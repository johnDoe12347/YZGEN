using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IShippingLineSaveTransactionService
    {
        public ValueTask ExecuteAsync(MsmShippingLine shippingLine, List<MsmDetensionSetting> detensionSettings);
    }
}
