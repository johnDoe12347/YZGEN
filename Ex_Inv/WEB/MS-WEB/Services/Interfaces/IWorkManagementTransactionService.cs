using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IWorkManagementTransactionService
    {
        public ValueTask<List<string>> RegistDsWork(string userName, int portScheduleId);
        public ValueTask<List<string>> RegistLdWork(string userName, int portScheduleId);
        public ValueTask<List<string>> RegistWorkProgressAsync(string userName, int workScheduleId,
            string cargohandringVehicleCd, string locationFrom, string locationTo, string remarks);
        public ValueTask<List<string>> CompleteToWorkAsync(string userName, int workScheduleId);
        public ValueTask<List<string>> RemoveWorkAsync(string userName, int workScheduleId);
        public ValueTask<bool> CreateWorkResultsAsync(string userName, IEnumerable<MS_WEB.Pages.MS182.StatusChangeContainer> containers, string inventoryStatusCode,
                string inYard, string forwardingPlace, string destination, string returnPreplace, DateTime? workEndDate, decimal? grossWeight);

        public ValueTask UpdateWorkResultsAsync(MstContainer mstContainer, string inventoryStatusCode, string returnPreplace, YotWorkResult yotWorkResult, string userName);
    }
}
