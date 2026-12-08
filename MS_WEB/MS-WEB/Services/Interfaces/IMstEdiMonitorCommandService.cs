using MS_WEB.Data;
using MS_WEB.Pages.MS173;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstEdiMonitorCommandService
    {
        public ValueTask DeleteAsync(List<NaccsEdiDataForGridView> editedNaccsList);
        public ValueTask SaveAsync(MstEdiMonitor ediMonitor);
    }
}
