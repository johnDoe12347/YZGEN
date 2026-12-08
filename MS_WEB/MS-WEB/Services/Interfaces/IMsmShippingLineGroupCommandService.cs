using MS_WEB.Data;


namespace MS_WEB.Services.Interfaces
{
    public interface IMsmShippingLineGroupCommandService
    {
        public ValueTask SaveAsync(MsmShippingLineGroup shippingLineGroup, string userName);
        public ValueTask DeleteAsync(List<MsmShippingLineGroup> shippingLineGroup, string userName);
    }
}