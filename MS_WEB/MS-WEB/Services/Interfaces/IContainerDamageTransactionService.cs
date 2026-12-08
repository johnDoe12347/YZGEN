using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IContainerDamageTransactionService
    {
        public ValueTask SaveAsync(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList);
        public ValueTask UpdateAsync(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList, MstContainerDamage mstOriginalContainerDamage);
        public ValueTask UpdateForDeletedBookingContainer(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList);
    }
}
