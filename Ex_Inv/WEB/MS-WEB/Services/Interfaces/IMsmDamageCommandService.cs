using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDamageCommandService
    {
        public ValueTask SaveDamagePartsContentsAsync(MsmDamage damage);
        public ValueTask DeleteDamagePartsContentsAsync(List<MsmDamage> damageList);
    }
}
