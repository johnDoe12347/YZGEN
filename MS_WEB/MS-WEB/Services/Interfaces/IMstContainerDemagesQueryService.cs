using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstContainerDemagesQueryService
    {
        public ValueTask<MstContainerDamage> FetchByContainerNoAsync(string containerNo);
        public ValueTask<bool> HasContainerNoAsync(string containerNo);
        public ValueTask<MstContainerDamage> FetchByContainerNoAndCreatedDateAsync(string containerNo,DateTime createdDate);
        public ValueTask<MstContainerDamage> FetchContainerDemageByContainNoAsync(string containerNo);
    }
}
