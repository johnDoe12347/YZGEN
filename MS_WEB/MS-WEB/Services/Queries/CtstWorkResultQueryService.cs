using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class CtstWorkResultQueryService : ICtstWorkResultQueryService
    {
        private readonly IDbContextFactory<AOMICTSContext> _factory;
        public CtstWorkResultQueryService(IDbContextFactory<AOMICTSContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask<int> FetchByContainerNoAsync(List<string> containerNoList, string vesselCd, string expVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            var operationKindCdList = new List<string> { "EI", "CI" };

            return await context.CtstWorkResults
                .CountAsync(w =>
                    operationKindCdList.Contains(w.OperationkindCd)
                    && containerNoList.Contains(w.ContainerNo)
                    && w.VesselId == vesselCd
                    && w.LdVoyageNo == expVoyage);
        }

        public async ValueTask<List<CtstWorkResult>> FetchBetweenByWorkEndDtAndTerminalOperatorIdAsync(DateTime? WorkEndFromDate, DateTime? WorkEndToDate, string TerminalOperatorId)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.VehicleWorkEndToDt >= WorkEndFromDate &&
                    x.VehicleWorkEndToDt <= WorkEndToDate)
                .Where(x => x.OrgnlContractorCd == TerminalOperatorId)
                .ToListAsync();
        }

        public async ValueTask<List<CtstWorkResult>> FetchBetweenByWorkEndDtAsync(DateTime? WorkEndFromDate, DateTime? WorkEndToDate)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.VehicleWorkEndToDt >= WorkEndFromDate &&
                    x.VehicleWorkEndToDt <= WorkEndToDate)
                .ToListAsync();
        }

        public async ValueTask<CtstWorkResult> FetchExportContainerByContainerNoVesselCdAndExpVoyageNoAsync(string containerNo, string vesselCd, string expVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .FirstOrDefaultAsync(w =>
                    w.ContainerNo == containerNo
                    && w.VesselId == vesselCd
                    && w.LdVoyageNo == expVoyage);
        }

        public async ValueTask<CtstWorkResult> FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAsync(string containerNo, string vesselCd, string impVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .FirstOrDefaultAsync(w =>
                    w.ContainerNo == containerNo
                    && w.VesselId == vesselCd
                    && w.DsVoyageNo == impVoyage);
        }

        public async ValueTask<List<CtstWorkResult>> FetchByContainerNoAsync(string containerNo)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .OrderByDescending(w => w.VehicleWorkEndFromDt)
                .Where(w => w.ContainerNo == containerNo)
                .ToListAsync();
        }

        public async ValueTask<CtstWorkResult> FetchByContainerNoAndSizAndTypeAsync(MstContainer container)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .OrderByDescending(w => w.WorkCreationDt)
                .Where(w =>
                    w.ContainerNo == container.ContainerNo
                    && w.ContainerSize == container.ContainerSize
                    && w.ContainerType == container.ContainerType)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<CtstWorkResult>> FetchOncelandShiftContainerByContainerNoAsync(List<string> containerNoList)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(x => x.OperationkindCd == "SD"
                && containerNoList.Contains(x.ContainerNo))
                .ToListAsync();
        }

        public async ValueTask<List<CtstWorkResult>> FetchOncelandShiftContainerByOperatorAsync(string operatorCode)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(x =>
                    x.OperationkindCd == "SD"
                    && x.TerminalOperatorId == operatorCode)
                .ToListAsync();
        }


        public async ValueTask<CtstWorkResult> FetchByContainerNoAndDsVoyageAndOperationKindCdAsync(MstBl mstBl, string containerNo)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .OrderByDescending(w => w.VehicleWorkEndToDt)
                .FirstOrDefaultAsync(w =>
                    w.ContainerNo == containerNo
                    && w.DsVoyageNo == mstBl.VoyageNo
                    && (w.OperationkindCd == "DS"
                        || w.OperationkindCd == "II"));
        }

        public async ValueTask<List<CtstWorkResult>> FetchByContainerNoContainerSizeAndContainerTypeAsync(MstContainer mstContainer)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .OrderByDescending(w => w.WorkCreationDt)
                .Where(w =>
                    w.ContainerNo == mstContainer.ContainerNo
                    && w.ContainerSize == mstContainer.ContainerSize
                    && w.ContainerType == mstContainer.ContainerType)
                .ToListAsync();
        }

        public async ValueTask<CtstWorkResult> FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAndOperationkindCdAsync(string containerNo, string vesselCd, string impVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .FirstOrDefaultAsync(w =>
                    w.ContainerNo == containerNo
                    && w.VesselId == vesselCd
                    && w.DsVoyageNo == impVoyage
                    && w.OperationkindCd.EndsWith("O"));
        }

        public async ValueTask<List<CtstWorkResult>> FetchImportContainerGateOutResultsAsync(string vesselCd, string impVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(w =>
                    w.VesselId == vesselCd
                    && w.DsVoyageNo == impVoyage
                    && w.OperationkindCd.EndsWith("O"))
                .Select(x => new CtstWorkResult
                {
                    ContainerNo = x.ContainerNo,
                    VehicleWorkEndToDt = x.VehicleWorkEndToDt,
                })
                .ToListAsync();
        }
        public async ValueTask<List<CtstWorkResult>> FetchImportContainerGateOutResultsAsync(List<string> containerNoList, string vesselCd, string impVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(w =>
                    w.VesselId == vesselCd
                    && w.DsVoyageNo == impVoyage
                    && w.OperationkindCd.EndsWith("O")
                    && containerNoList.Any(containerNo => containerNo == w.ContainerNo))
                .Select(x => new CtstWorkResult
                {
                    ContainerNo = x.ContainerNo,
                    VehicleWorkEndToDt = x.VehicleWorkEndToDt,
                })
                .ToListAsync();
        }

        public async ValueTask<CtstWorkResult?> FetchWorkResultExitsAsync(MstContainer container, MstPortschedule portschedule)
        {
            using var context = await _factory.CreateDbContextAsync();

            var query = context.CtstWorkResults
               .AsNoTracking()
               .Where(w =>
                   w.ContainerNo == container.ContainerNo
                   && w.VesselId == portschedule.VesselCd
                   && (w.WorkStatusCd == 8 || w.WorkStatusCd == 9)
                   && w.OperationkindCd.EndsWith("O"));

            if (container.ImpOrExp == 1)
                query.Where(w => w.DsVoyageNo == portschedule.ImpVoyageNo);
            else if (container.ImpOrExp == 2)
                query.Where(w => w.LdVoyageNo == portschedule.ExpVoyageNo);

            return await query.FirstOrDefaultAsync() ?? null;
        }

        public async ValueTask<CtstWorkResult?> FetchEmptyVanWorkResultExitsAsync(MstContainer container)
        {
            using var context = await _factory.CreateDbContextAsync();

            var query = context.CtstWorkResults
               .AsNoTracking()
               .Where(w =>
                   w.ContainerNo == container.ContainerNo
                   && (w.WorkStatusCd == 8 || w.WorkStatusCd == 9)
                   && (w.OperationkindCd != null && w.OperationkindCd.EndsWith("O")));

            return await query.FirstOrDefaultAsync() ?? null;
        }

        public async ValueTask<List<CtstWorkResult>> FetchExportWorkResultListByVesselCdAndLdVoyageNoAsync(string vesselCd, string expVoyage)
        {
            using var context = await _factory.CreateDbContextAsync();

            return await context.CtstWorkResults
                .AsNoTracking()
                .Where(w =>
                    w.VesselId == vesselCd
                    && w.LdVoyageNo == expVoyage)
                .ToListAsync();
        }
    }
}
