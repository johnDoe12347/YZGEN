using MS_WEB.Data;
using MS_WEB.Pages.MS182;
using MS_WEB.Shared;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstContainerCommandService
    {
        public ValueTask SaveContainerGroupListNoAsync(MstContainer container);
        public ValueTask SaveInventoryStatusAsync(IEnumerable<StatusChangeContainer> containers, InventoryStatus inventoryStatus, User user);
        public ValueTask SaveRankCdAsync(IEnumerable<StatusChangeContainer> statusChangeContainers, User user);
        public ValueTask SaveDamageRankAsync(int containerInfoId, string rankCd, string userName);
        public ValueTask DeleteNoRelationContainersAsync(AomiMsContext context, int portscheduleId, string methodName = "");
        public ValueTask SaveContainerAdminchangeNotificationNoAsync(int containerInfoId, string adminchangeNotificationNo, DateTime outputDate, User user);
        public ValueTask RemarksSaveAsync(MstContainer container);
        public ValueTask GT003UpdateAsync(MstContainer mstContainer);
        public ValueTask SaveExtendedFreeTimeAsync(MstContainer container);
        public ValueTask ContainerSaveForGateAsync(MstContainer container);
        public ValueTask SaveMstContainerAsync(MstContainer container);
        public ValueTask UpdateContainerAsync(List<MstContainer> containerInfoIdList);
        public ValueTask UpdateTerminalEntryDateAsync(List<MstContainer> containerList);
    }
}
