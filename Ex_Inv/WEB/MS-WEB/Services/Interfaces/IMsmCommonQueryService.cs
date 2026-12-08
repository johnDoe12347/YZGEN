using MS_WEB.Data;
using MS_WEB.Shared.CommonWrappers;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmCommonQueryService
    {
        public ValueTask<List<MsmCommon>> FetchBerthCdsAsync();
        public ValueTask<List<MsmCommon>> FetchBitNumbersAsync();
        public ValueTask<List<MsmCommon>> FetchPodBranchNumbersAsync();
        public ValueTask<List<MsmCommon>> FetchGcNumbersAsync();
        public ValueTask<List<MsmCommon>> FetchDsServiceCdsAsync();
        public ValueTask<List<MsmCommon>> FetchPackageCdsAsync();
        public ValueTask<List<MsmCommon>> FetchTempDsReasonCdsAsync();
        public ValueTask<List<MsmCommon>> FetchTransportCdsAsync();
        public ValueTask<List<MsmCommon>> FetchOtherLawCdsAsync();
        public ValueTask<List<MsmCommon>> FetchContainerSizesAsync();
        public ValueTask<List<MsmCommon>> FetchContainerTypesAsync();
        public ValueTask<List<MsmCommon>> FetchVehiclesAsync();
        public ValueTask<MsmCommon> FetchByVentilatorOpeningDivAsync(string ventilatorOpeningDiv);
        public ValueTask<List<MsmCommon>> FetchVentilationStatusesAsync();
        public ValueTask<List<MsmCommon>> FetchPackagesAsync();
        /// <summary>
        /// CommonCd : Container Type Code,
        /// Value1 : Container Height Code
        /// </summary>
        /// <returns></returns>
        public ValueTask<List<MsmCommon>> FetchContainerHeightsAsync();
        /// <summary>
        /// Value1 : Container Size Code,
        /// Value2 : Container Type Code,
        /// Value3 : Container Height Code,
        /// Value4 : Tare Weight,
        /// Value5 : Max Gross Weight
        /// </summary>
        /// <returns></returns>
        public ValueTask<List<MsmCommon>> FetchTareAndMaxGrossWeightsAsync();
        public ValueTask<List<MsmCommon>> FetchContainerGradesAsync();
        public ValueTask<List<MsmCommon>> FetchSpecialRemarkCdsAsync();
        public ValueTask<List<MsmCommon>> FetchVentilationStatusAsync();
        public ValueTask<List<MsmCommon>> FetchFeAsync();
        public ValueTask<List<MsmCommon>> FetchRankCdAsync();
        public ValueTask<List<MsmCommon>> FetchVentilatorOpeningDivAsync();
        public ValueTask<List<MsmCommon>> FetchContainerHeightAsync();
        public ValueTask<List<MsmCommon>> FetchOwnershipCdsAsync();
        public ValueTask<List<MsmCommon>> FetchApplicableTreatyCdsAsync();
        public ValueTask<List<MsmCommon>> FetchVanningFormsAsync();
        public ValueTask<MsmCommon> FetchWorkContentsAsync(string operationCd);
        public ValueTask<List<MsmCommon>> FetchDamagePointsAsync();
        public ValueTask<List<MsmCommon>> FetchNaccsTypeNamesAsync();
        public ValueTask<List<MsmCommon>> FetchInspectionTypesAsync();
        public ValueTask<List<MsmCommon>> FetchInspectionContentsByInspectionContentsDivListAsync(List<string?> divList);
        public ValueTask<List<MsmCommon>> FetchInspectionMethodsAsync();
        public ValueTask<List<MsmCommon>> FetchBondedAreaKindsAsync();
        public ValueTask<List<MsmCommon>> FetchOwnershipFlgsAsync();
        public ValueTask<List<MenuFunctionAuthorityKind>> FetchMenuFunctionAuthorityKindsAsync();
        public ValueTask<List<MsmCommon>> FetchMenuAuthorityAsync();
        public ValueTask<List<MsmCommon>> FetchMenuFunctionAsync();
        public ValueTask<List<MenuFunction>> FetchMenuFunctionsAsync();
        public ValueTask<List<MsmCommon>> FetchUseCdAsync();
        public ValueTask<List<UserGroup>> FetchUserGroupsAsync();
        public ValueTask<List<MsmCommon>> FetchSpecifyKindAsync();
        public ValueTask<List<MsmCommon>> FetchAllAsync();
        public ValueTask<bool> HasSameCommonAsync(string commonDiv, string commonCd);
        public ValueTask<MsmCommon> FetchPackageCdsAsync(string commonCd);
    }
}
