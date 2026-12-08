using MS_WEB.Pages.MS071;

namespace MS_WEB.Shared.Extensions
{
    public static class DemurrageFreeTimeCulculationPointListExtentions
    {
        public static DemurrageFreeTimeCulculationPoint? FindByCalculationPointType(this List<DemurrageFreeTimeCulculationPoint> demurrageFreeTimeCulculationPoints,int calculationPointType) 
        {
            return demurrageFreeTimeCulculationPoints
                 .Where(x => x.Type == calculationPointType)
                 .SingleOrDefault();
        }
    }
}
