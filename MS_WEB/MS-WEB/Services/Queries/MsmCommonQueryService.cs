using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.CommonWrappers;

namespace MS_WEB.Services.Queries
{
    public class MsmCommonQueryService : IMsmCommonQueryService
    {
        private readonly AomiMsContext _context;

        private async ValueTask<List<MsmCommon>> FetchByCommonDivAsync(string commonDiv)
            => await _context.MsmCommons.AsNoTracking()
                                        .Where(msmCommon => msmCommon.CommonDiv == commonDiv
                                        && msmCommon.DeleteFlg == 0)
                                        .ToListAsync();

        public MsmCommonQueryService(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmCommon>> FetchBerthCdsAsync()
        {
            var berthCdCommonDiv = "MS0077";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == berthCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchBitNumbersAsync()
        {
            var bitNoCommonDiv = "MS0078";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == bitNoCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchPodBranchNumbersAsync()
        {
            var podBranchNoCommonDiv = "MS0079";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == podBranchNoCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchGcNumbersAsync()
        {
            var gcNoCommonDiv = "MS0081";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == gcNoCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchDsServiceCdsAsync()
        {
            var dsServiceCdCommonDiv = "MS0018";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == dsServiceCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchPackageCdsAsync()
        {
            var packageCdCommonDiv = "MS0075";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == packageCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchTempDsReasonCdsAsync()
        {
            var tempDsReasonCdCommonDiv = "MS0073";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == tempDsReasonCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchTransportCdsAsync()
        {
            var transportCdCommonDiv = "MS0072";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == transportCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchOtherLawCdsAsync()
        {
            var otherLawCdCommonDiv = "MS0074";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == otherLawCdCommonDiv
                && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchContainerSizesAsync()
        {
            var containerSizeCommonDiv = "MS0021";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == containerSizeCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchContainerTypesAsync()
        {
            var containerTypeCommonDiv = "MS0062";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == containerTypeCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.Value5)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchVehiclesAsync()
        {
            var commonDiv = "MS0082";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == commonDiv)
                .Where(msmCommon => msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<MsmCommon> FetchByVentilatorOpeningDivAsync(int ventilatorOpeningDiv)
        {
            var ventilatorOpenCommonDiv = "MS0010";

            return await _context.MsmCommons
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.CommonDiv == ventilatorOpenCommonDiv
                    && x.CommonCd == ventilatorOpeningDiv.ToString());
        }

        public async ValueTask<List<MsmCommon>> FetchVentilationStatusesAsync()
        {
            var gcNoCommonDiv = "MS0010";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == gcNoCommonDiv)
                .Where(msmCommon => msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchPackagesAsync()
        {
            var gcNoCommonDiv = "MS0075";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon => msmCommon.CommonDiv == gcNoCommonDiv)
                .Where(msmCommon => msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.CommonCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchInventoryStatusAsync()
        {
            var inventoryStatusCommonDiv = "MS0017";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == inventoryStatusCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchFeAsync()
        {
            var feCommonDiv = "MS0036";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == feCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchRankCdAsync()
        {
            var rankCommonDiv = "MS0029";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == rankCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchVentilatorOpeningDivAsync()
        {
            var ventilatorOpenCommonDiv = "MS0010";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == ventilatorOpenCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchContainerHeightAsync()
        {
            var containerHeightDiv = "MS0038";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == containerHeightDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchOwnershipCdsAsync()
        {
            var ownershipCdDiv = "MS0063";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == ownershipCdDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchApplicableTreatyCdsAsync()
        {
            var applicableTreatyCdDiv = "MS0064";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == applicableTreatyCdDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchVanningFormsAsync()
        {
            var vanningFormDiv = "MS0065";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == vanningFormDiv
                    && msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.Value5)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchContainerHeightsAsync() => await FetchByCommonDivAsync("MS0062");
        public async ValueTask<List<MsmCommon>> FetchTareAndMaxGrossWeightsAsync() => await FetchByCommonDivAsync("ST");
        public async ValueTask<List<MsmCommon>> FetchContainerGradesAsync() => await FetchByCommonDivAsync("MS0029");
        public async ValueTask<List<MsmCommon>> FetchSpecialRemarkCdsAsync() => await FetchByCommonDivAsync("MS0080");
        public async ValueTask<List<MsmCommon>> FetchVentilationStatusAsync() => await FetchByCommonDivAsync("MS0010");

        public async ValueTask<MsmCommon> FetchWorkContentsAsync(string operationCd)
        {
            var workContentsCommonDiv = "YO0003";

            return await _context.MsmCommons
                .AsNoTracking()
                .FirstOrDefaultAsync(msmCommon =>
                    msmCommon.CommonDiv == workContentsCommonDiv
                    && msmCommon.DeleteFlg == 0
                    && msmCommon.CommonCd == operationCd);
        }

        public async ValueTask<List<MsmCommon>> FetchDamagePointsAsync()
        {
            var damagePointCommonDiv = "MS0067";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == damagePointCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.Value5)
                .ThenBy(msmCommon => msmCommon.CommonCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchNaccsTypeNamesAsync()
        {
            var naccsTypeNameCommonDiv = "MS0085";
            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == naccsTypeNameCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchInspectionTypesAsync()
        {
            var inspectionTypeCommonDiv = "MS0033";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == inspectionTypeCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.Value5)
                .ThenBy(msmCommon => msmCommon.CommonCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchInspectionContentsByInspectionContentsDivListAsync(List<string?> divList)
        {
            var inspectionContentsCommonDiv = "MS0016";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == inspectionContentsCommonDiv
                    && msmCommon.DeleteFlg == 0
                    && divList.Contains(msmCommon.CommonCd))
                .OrderBy(msmCommon => msmCommon.Value5)
                .ThenBy(msmCommon => msmCommon.CommonCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchInspectionMethodsAsync()
        {
            var inspectionMethodCommonDiv = "MS0016";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == inspectionMethodCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .OrderBy(msmCommon => msmCommon.Value5)
                .ThenBy(msmCommon => msmCommon.CommonCd)
                .ToListAsync();
        }

        public async ValueTask<List<MenuFunctionAuthorityKind>> FetchMenuFunctionAuthorityKindsAsync()
        {
            var functionUseAuthorityDiv = "MS0066";
            return (await FetchByCommonDivAsync(functionUseAuthorityDiv))
                .Select(x => new MenuFunctionAuthorityKind(x))
                .ToList();
        }

        public async ValueTask<List<MsmCommon>> FetchMenuAuthorityAsync()
        {
            var menuAuthorityCommonDiv = "MS0068";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == menuAuthorityCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchMenuFunctionAsync()
        {
            var menuFunctionCommonDiv = "MS0069";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == menuFunctionCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MenuFunction>> FetchMenuFunctionsAsync()
        {
            return (await FetchMenuFunctionAsync())
                .Select(x => new MenuFunction(x))
                .ToList();
        }

        public async ValueTask<List<MsmCommon>> FetchUseCdAsync()
        {
            var useCdCommonDiv = "MS0070";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == useCdCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<UserGroup>> FetchUserGroupsAsync()
        {
            return (await FetchUseCdAsync())
                .Select(msmCommon => new UserGroup(msmCommon))
                .ToList();
        }

        public async ValueTask<List<MsmCommon>> FetchSpecifyKindAsync()
        {
            var specifyKindCommonDiv = "MS0071";

            return await _context.MsmCommons
                .AsNoTracking()
                .Where(msmCommon =>
                    msmCommon.CommonDiv == specifyKindCommonDiv
                    && msmCommon.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmCommon>> FetchAllAsync()
        {
            return await _context.MsmCommons
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameCommonAsync(string commonDiv, string commonCd)
        {
            return await _context.MsmCommons
                .AsNoTracking()
                .AnyAsync(x =>
                    x.CommonDiv == commonDiv
                    && x.CommonCd == commonCd
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<MsmCommon> FetchPackageCdsAsync(string commonCd)
        {
            var packageCdCommonDiv = "MS0075";

            return await _context.MsmCommons
                .AsNoTracking()
                .FirstOrDefaultAsync(msmCommon =>
                    msmCommon.DeleteFlg == 0
                    && msmCommon.CommonDiv == packageCdCommonDiv
                    && msmCommon.CommonCd == commonCd);
        }
    }
}
