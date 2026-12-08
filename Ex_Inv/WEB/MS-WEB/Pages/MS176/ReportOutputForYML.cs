using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS176
{
    public class ReportOutputForYML
    {
        public ReportOutputForYML(List<YotWorkResult> yotWorkResultList, List<MstContainer>? mstContainerList, List<MstContainer>? mstContainerListForIFGO, List<MstContainer>? mstContainerListForEEGO, ContainerSpecificationForMS176 containerSpecification)
        {
            DE_Count = mstContainerList.FindCountByRankCdNotLike("IEDS", "D", containerSpecification);
            DF_Count = mstContainerList.FindCount("IFDS", containerSpecification);
            RI_Count = mstContainerList.FindCount("IFFI", containerSpecification);
            FC_Count = mstContainerListForIFGO.FindCount("IFGO", containerSpecification);
            DM_Count = mstContainerList.FindCountByStatusAndRankCd("VPST", "VPSC", "VPGI","IEDS", "D", containerSpecification);

            var containerListForEA = mstContainerList.FindContainerInfoIdListForEAAndRE("VPSC", "S");
            EA_Count = containerListForEA.FindCountForEAAndRE(containerSpecification);

            var containerListForRE = mstContainerList.FindContainerInfoIdListForEAAndRE("VPST", "S");
            RE_Count = containerListForRE.FindCountForEAAndRE(containerSpecification);

            ES_Count = mstContainerListForEEGO.FindCount("EEGO", containerSpecification);

            var EFGI_ContainerList = mstContainerList.FindContainerInfoIdListByInventoryStatusAndContainerSpec("EFGI", containerSpecification);
            if (EFGI_ContainerList.Any())
            {
                var EiList = yotWorkResultList.FindEiCount(EFGI_ContainerList, "EI");
                FL_Count = EiList.FindFlCount();
                RX_Count = EiList.Count - FL_Count;
            }
        }

        public int DE_Count { get; set; } = 0;
        public int DF_Count { get; set; } = 0;
        public int RI_Count { get; set; } = 0;
        public int FC_Count { get; set; } = 0;
        public int DM_Count { get; set; } = 0;
        public int EA_Count { get; set; } = 0;
        public int RE_Count { get; set; } = 0;
        public int ES_Count { get; set; } = 0;
        public int FL_Count { get; set; } = 0;
        public int RX_Count { get; set; } = 0;
    }
}
