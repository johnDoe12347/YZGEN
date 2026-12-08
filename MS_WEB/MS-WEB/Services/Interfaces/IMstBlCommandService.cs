using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstBlCommandService
    {
        public ValueTask SaveAsync(MstBl bl);

        public ValueTask DeleteAsync(List<MstBl> blList);

        public ValueTask DeleteAsync(MstBl bl);

        public ValueTask UpdateFreeTimeAsync(List<MstBl> blList);
        public ValueTask UpdateIsPlanedInspectionList(List<MstBl> isPlanedInspectionList);
    }
}
