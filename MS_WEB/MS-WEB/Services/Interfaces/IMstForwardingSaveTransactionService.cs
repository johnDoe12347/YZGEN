using MS_WEB.Pages.MS036;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstForwardingSaveTransactionService
    {
        public ValueTask SaveAsync(ForwardingForView forwarding, List<ContainerInformation> containerInfoList, string operatorCd);
        public ValueTask UpdateAsync(ForwardingForView forwarding, List<ContainerInformation> containerInfoList, string operatorCd);
    }
}
