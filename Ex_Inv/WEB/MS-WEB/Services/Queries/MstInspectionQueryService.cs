using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS042;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstInspectionQueryService : IMstInspectionQueryService
    {
        private readonly MSWeb01Context _context;

        public MstInspectionQueryService(MSWeb01Context context)
        {
            _context = context;
        }
        public async ValueTask<MstInspection> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .FirstOrDefaultAsync(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<MstInspection>> FetchByOperatorCdAndInspectionDataAsync(string operatorCd, InspectionDataForSearch inspectionData, List<int> containerInfoIdList)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.OperatorCd == operatorCd
                    && ((!inspectionData.ContainerInfoIdList.Any()
                        && (mstInspection.ContainerInfoId != null
                            && containerInfoIdList.Contains(mstInspection.ContainerInfoId.GetValueOrDefault())
                            && mstInspection.ImpOrExp == inspectionData.Trade
                            && (string.IsNullOrWhiteSpace(inspectionData.VesselCd)
                                || mstInspection.VesselCd == inspectionData.VesselCd)
                            && (string.IsNullOrWhiteSpace(inspectionData.VoyageNo)
                                || mstInspection.VoyageNo == inspectionData.VoyageNo)
                            && (inspectionData.InspectionDate == null
                                || (mstInspection.InspectionDate.HasValue
                                    && mstInspection.InspectionDate.Value.Date == inspectionData.InspectionDate))
                            && (string.IsNullOrWhiteSpace(inspectionData.InspectionCd)
                                || mstInspection.InspectionCd == inspectionData.InspectionCd)
                            && (inspectionData.InspectionCompletion == 0
                                || (inspectionData.InspectionCompletion == 1
                                    && mstInspection.InspectionCompletionFlg == 1)
                                || (inspectionData.InspectionCompletion == 2
                                    && mstInspection.InspectionCompletionFlg == 0))))
                        || inspectionData.ContainerInfoIdList.Contains(mstInspection.ContainerInfoId ?? 0)))
                .ToListAsync();
        }

        public async ValueTask<List<MstInspection>> FetchByInspectionListAsync(string operatorCd, List<MstInspection> inspectionList)
        {
            var mstInspectionDbList = await _context.MstInspections
                .Where(inspection =>
                    inspection.DeleteFlg == 0
                    && inspection.OperatorCd == operatorCd)
                .ToListAsync();

            return mstInspectionDbList
                .IntersectBy(inspectionList
                .Select(mstInspection =>
                    new { mstInspection.InspectionId, mstInspection.UpdateDt }),
                    mstInspectionDb => new { mstInspectionDb.InspectionId, mstInspectionDb.UpdateDt })
                .ToList();
        }

        public async ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId, string operatorCd)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.InspectionId == inspectionId
                    && x.OperatorCd == operatorCd);
        }

        public async ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.InspectionId == inspectionId);
        }
    }
}
