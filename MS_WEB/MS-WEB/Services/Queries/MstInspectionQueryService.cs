using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstInspectionQueryService : IMstInspectionQueryService
    {
        private readonly AomiMsContext _context;

        public MstInspectionQueryService(AomiMsContext context)
        {
            _context = context;
        }
        public async ValueTask<MstInspection> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .OrderByDescending(mstInspection => mstInspection.InspectionId)
                .FirstOrDefaultAsync(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ContainerInfoId == containerInfoId);
        }

        public async ValueTask<List<MstInspection>> FetchByOperatorCdAndInspectionDataAsync(string operatorCd, DateTime inspectionDate)
        {
            var mstInspectionList = _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && (inspectionDate == null
                        || mstInspection.InspectionDate.Value.Date == inspectionDate));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstInspectionList = mstInspectionList.Where(mstInspection => mstInspection.OperatorCd == operatorCd);

            return await mstInspectionList.ToListAsync();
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
            var mstInspection = _context.MstInspections
                 .AsNoTracking()
                 .Where(x =>
                     x.DeleteFlg == 0
                     && x.InspectionId == inspectionId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstInspection = mstInspection.Where(x => x.OperatorCd == operatorCd);

            return await mstInspection.SingleOrDefaultAsync();
        }

        public async ValueTask<MstInspection> FetchByInspectionIdAsync(int inspectionId)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.InspectionId == inspectionId);
        }

        public async ValueTask<List<MstInspection>> FetchImportInspectionListAsync(List<int> containerInfoIds, List<int?> portscheduleIds)
        {
            var importNo = 1;

            return await _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ImpOrExp == importNo
                    && portscheduleIds.Contains(mstInspection.PortScheduleId)
                    && containerInfoIds.Contains(mstInspection.ContainerInfoId.GetValueOrDefault()))
                .ToListAsync();
        }

        public async ValueTask<MstInspection> FetchByContainerInfoIdAndCreateDtAsync(int containerInfoId, DateTime todayDt)
        {
            return await _context.MstInspections
                .AsNoTracking()
                .OrderByDescending(mstInspection => mstInspection.InspectionId)
                .FirstOrDefaultAsync(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ContainerInfoId == containerInfoId
                    && mstInspection.CreateDt.Value.Date == todayDt.Date);
        }

        public async ValueTask<List<MstInspection>> FetchByPortScheduleIdAsync(int portscheduleId)
        {
            var importNo = 1;
            var inspectionCd = "04";

            return await _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ImpOrExp == importNo
                    && mstInspection.PortScheduleId == portscheduleId
                    && mstInspection.InspectionCd == inspectionCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstInspection>> FetchByImportPortScheduleIdAsync(int portScheduleId)
        {
            var importNo = 1;

            return await _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ImpOrExp == importNo
                    && mstInspection.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstInspection>> FetchExportInspectionListAsync(int portScheduleId)
        {
            var importNo = 2;

            return await _context.MstInspections
                .AsNoTracking()
                .Where(mstInspection =>
                    mstInspection.DeleteFlg == 0
                    && mstInspection.ImpOrExp == importNo
                    && mstInspection.PortScheduleId == portScheduleId)
                .ToListAsync();
        }
    }
}
