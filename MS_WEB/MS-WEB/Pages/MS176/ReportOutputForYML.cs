using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS176
{
    public class ReportOutputForYML
    {
        public ReportOutputForYML(List<YotWorkResult> yotWorkResultList, List<MstContainer>? mstContainerList, ContainerSpecificationForMS176 containerSpecification)
        {
            DE_Count = mstContainerList.FindCount("IEDS", containerSpecification);

            var contianerInfoIdsForEC = yotWorkResultList.FindByOperationCdAndWorkEntDtAsync("VO");
            var containerListForEC = mstContainerList.FindByContainerInfoIdList(contianerInfoIdsForEC);
            EC_Count = containerListForEC.FindCount("IEGE", containerSpecification);
            
            DF_Count = mstContainerList.FindCount("IFDS", containerSpecification);

            var contianerInfoIdsForTI = yotWorkResultList.FindByOperationCdAndWorkEntDtAsync("IO");
            var containerListForTI = mstContainerList.FindByContainerInfoIdList(contianerInfoIdsForTI);
            TI_Count = containerListForTI.FindCount("IFGE", containerSpecification);

            RI_Count = mstContainerList.FindCount("IFFI", containerSpecification);
            FC_Count = mstContainerList.FindCount("IFGO", containerSpecification);
            DM_Count = mstContainerList.FindCountByStatusAndRankCd("VPST", "VPSC", "D", containerSpecification);
            EA_Count = mstContainerList.FindCountByStatusAndRankCd("VPST", "VPSC", "S", containerSpecification);
            ES_Count = mstContainerList.FindCount("EEGO", containerSpecification);

            var EFGI_ContainerList = mstContainerList.FindContainerInfoIdListByInventoryStatusAndContainerSpec("EFGI", containerSpecification);
            if (EFGI_ContainerList.Any())
            {
                FL_Count = yotWorkResultList.FindFlCount(EFGI_ContainerList);
                RX_Count = EFGI_ContainerList.Count() - FL_Count;
            }

            var contianerInfoIdsForTX = yotWorkResultList.FindByOperationCdAndWorkEntDtAsync("EO");
            var containerListForTX = mstContainerList.FindByContainerInfoIdList(contianerInfoIdsForTX);
            TX_Count = containerListForTX.FindCount("EFGO", containerSpecification);
        }

        public int DE_Count { get; set; } = 0;
        public int EC_Count { get; set; } = 0;
        public int DF_Count { get; set; } = 0;
        public int TI_Count { get; set; } = 0;
        public int RI_Count { get; set; } = 0;
        public int FC_Count { get; set; } = 0;
        public int DM_Count { get; set; } = 0;
        public int EA_Count { get; set; } = 0;
        public int ES_Count { get; set; } = 0;
        public int FL_Count { get; set; } = 0;
        public int TX_Count { get; set; } = 0;
        public int RX_Count { get; set; } = 0;
    }
}
