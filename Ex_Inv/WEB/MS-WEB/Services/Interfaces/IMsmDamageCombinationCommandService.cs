using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDamageCombinationCommandService
    {
        public ValueTask SaveAsync(List<MsmDamageCombination> damageCombinationList);
        public ValueTask UpdateAsync(List<MsmDamageCombination> selectedDamageCombinationList);
        public ValueTask DeleteAsync(List<MsmDamageCombination> damageList);
    }
}
