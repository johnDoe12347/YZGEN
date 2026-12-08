using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstDamageCommandService
    {
        public ValueTask SaveAsync(List<MstDamage> mstDamageList, int RequestContainerInfoId, string userName);
    }
}
