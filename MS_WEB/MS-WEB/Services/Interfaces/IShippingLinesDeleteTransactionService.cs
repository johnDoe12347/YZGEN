using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IShippingLinesDeleteTransactionService
    {
        public ValueTask ExecuteAsync(MsmShippingLine shippingLine, string userName);
    }
}
