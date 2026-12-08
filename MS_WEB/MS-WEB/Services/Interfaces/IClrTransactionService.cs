using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IClrTransactionService
    {
        public ValueTask SaveClrAsync(MstNaccsClr naccsClr, List<MstContainer> mstContainerList);
        public ValueTask SaveClrAsync(MstNaccsClr naccsClr, List<MstNaccsContainer> naccsContainerList, List<MstContainer> mstContainerList);
    }
}
