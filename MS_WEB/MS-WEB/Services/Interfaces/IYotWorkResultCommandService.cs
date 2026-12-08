using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotWorkResultCommandService
    {
        public ValueTask SaveWorkEndDateAsync(YotWorkResult yotWorkResult);

        public ValueTask SaveRequestingSendingEdifactAsync(YotWorkResult yotWorkResult);
        public ValueTask SaveIsRequestingSendingEdifactAsync(int orderID, bool status, string userName);
        public ValueTask DeleteAsync(YotWorkResult yotWorkResult);
    }
}
