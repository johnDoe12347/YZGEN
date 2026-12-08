using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstInspectionCommandService
    {
        public ValueTask DeleteAsync(List<MstInspection> mstInspectionList);
    }
}
