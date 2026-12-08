using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICarryOutScheduleRegisterTransactionService
    {
        public ValueTask SaveAsync(List<MstContainer> containerList, MstContainer containerUpdate, int portScheduleId, DateTime? gateOutPlanDate, string userName);
    }
}
