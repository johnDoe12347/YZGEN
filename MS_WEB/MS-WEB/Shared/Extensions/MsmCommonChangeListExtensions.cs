using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmCommonChangeListExtensions
    {
        public static MsmCommonChange FindByContainerType(this List<MsmCommonChange> msmCommonChangeList, string containerType)
        {
            var commonDiv = "YMLTYPE";

            return msmCommonChangeList
                .SingleOrDefault(x =>
                    x.CommonDiv == commonDiv
                    && x.CommonCd == containerType);
        }
    }
}
