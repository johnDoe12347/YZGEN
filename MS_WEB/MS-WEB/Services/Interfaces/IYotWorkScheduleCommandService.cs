namespace MS_WEB.Services.Interfaces
{
    public interface IYotWorkScheduleCommandService
    {
        public ValueTask<bool> PlanningToWorkAsync(string userName, int workScheduleId);
        public  ValueTask<bool> WaitingForWorkAsync(string userName, int workScheduleId);
        public  ValueTask<bool> WorkingAsync(string userName, int workScheduleId);
    }
}
