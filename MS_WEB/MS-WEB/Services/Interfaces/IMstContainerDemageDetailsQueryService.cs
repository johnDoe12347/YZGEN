using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstContainerDemageDetailsQueryService
    {
        public ValueTask<List<MstContainerDamageDetail>> FetchAllContainerListByContainerNoAsync(int containerDemangeId);
        public ValueTask<List<MstContainerDamageDetail>> FetchAllContainerDemageListByContainerNoAsync(int containerDemangeId);
    }
}
