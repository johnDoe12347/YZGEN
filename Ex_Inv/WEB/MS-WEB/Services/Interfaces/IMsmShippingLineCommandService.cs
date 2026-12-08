using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmShippingLineCommandService
    {
        public ValueTask SaveAsync(MsmShippingLine shippingLine);

        public ValueTask DeleteAsync(List<MsmShippingLine> shippingLineList);

        public ValueTask DeleteAsync(MsmShippingLine shippingLine);
    }
}
