using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmEdiCostCommandService
    {
        public ValueTask DeleteAsync(List<MsmEdicost> deleteEDICostList);
        public ValueTask SaveAsync(MsmEdicost editEDICostData);
    }
}
