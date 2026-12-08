namespace MS_WEB.Services.Interfaces
{
    public interface IDemurrageFreeTimeUpdateTransactionService
    {
        public ValueTask SaveByBlIdAsync(List<int> blId, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int c, string userName);
        public ValueTask SaveByContainerInfoIdAsync(List<int> containerIds, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int c, string userName);
        public ValueTask SaveByPortScheduleIdAsync(int portScheduleId, DateTime freeTimeStatingDate, DateTime freeTimeEndDate, int freeTimeDays, string userName);
    }
}
