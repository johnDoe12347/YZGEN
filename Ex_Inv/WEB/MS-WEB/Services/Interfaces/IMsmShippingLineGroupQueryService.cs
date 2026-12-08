using MS_WEB.Data;


namespace MS_WEB.Services.Interfaces
{
    public interface IMsmShippingLineGroupQueryService
    {
        public ValueTask<List<MsmShippingLineGroup>> FetchAllAsync();

        public ValueTask<bool> HasSameShippingLineGroupAsync(MsmShippingLineGroup shippingLineGroup);
    }
}