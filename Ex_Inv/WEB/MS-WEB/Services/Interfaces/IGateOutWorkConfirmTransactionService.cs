using MS_WEB.Pages.MS137;

namespace MS_WEB.Services.Interfaces
{
    public interface IGateOutWorkConfirmTransactionService
    {
        public ValueTask GateOutWorkConfirmImportOutAsync(FgImportContainer importContainer);
        public ValueTask GateOutWorkConfirmEmptyVanOutAsync(FgEmptyVanContainer emptyVanContainer);
        public ValueTask GateOutWorkConfirmChangeEmptyVanOutAsync(FgChangeEmptyVanContainer changeEmptyVan);
        public ValueTask CreateWorkOutInspectionInAsync(FgInspectionContainer inspectionContainer);
        public ValueTask CreateWorkOutForwardingAsync(FgForwardingContainer forwardingContainer);
    }
}
