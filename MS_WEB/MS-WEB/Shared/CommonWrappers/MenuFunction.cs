using MS_WEB.Data;

namespace MS_WEB.Shared.CommonWrappers
{
    public record MenuFunction
    {
        public MenuFunction(MsmCommon msmCommon)
        {
            Code = int.Parse(msmCommon.CommonCd);
            Name = msmCommon.Value1;
        }

        public int Code { get; init; }
        public string? Name { get; init; }
    }
}
