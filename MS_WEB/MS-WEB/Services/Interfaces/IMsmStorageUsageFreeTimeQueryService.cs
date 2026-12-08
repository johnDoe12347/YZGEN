using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmStorageUsageFreeTimeQueryService
    {
        public ValueTask<List<MsmStorageUsageFreeTime>> FetchStorageBillingListAsync(string shippingCode, User user);
    }
}
