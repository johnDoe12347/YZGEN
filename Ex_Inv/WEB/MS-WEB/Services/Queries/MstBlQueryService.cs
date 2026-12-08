using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS174;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstBlQueryService : IMstBlQueryService
    {
        private IDbContextFactory<MSWeb01Context> _factory;
        private readonly MSWeb01Context _context;

        public MstBlQueryService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
            _context = factory.CreateDbContext();
        }

        public async ValueTask<List<MstBl>> FetchByOperatorCdAndPortScheduleIdAsync(string operatorCd, int portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.OperatorCd == operatorCd
                && mstBl.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.PortScheduleId == portScheduleId
                && mstBl.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchByOperatorCdAndPortScheduleIdsAsync(string operatorCd, List<int> portScheduleIds)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.OperatorCd == operatorCd
                && mstBl.PortScheduleId.HasValue && portScheduleIds.Contains(mstBl.PortScheduleId.Value))
                .ToListAsync();
        }

        public async ValueTask<MstBl?> FetchByBlNoAndOperatorCdAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(x => x.DeleteFlg == 0)
                .Where(x => x.BlNo == blNo)
                .Where(x => x.OperatorCd == operatorCd)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<MstBl?> FetchByBlIdAsync(int blId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .SingleOrDefaultAsync(b => b.DeleteFlg == 0 && b.BlId == blId);
        }

        public async ValueTask<List<MstBl>> FetchByPortscheduleIdListAsync(List<int> portscheduleIdList)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.PortScheduleId != null
                    && portscheduleIdList.Contains(mstBl.PortScheduleId ?? 0))
                .ToListAsync();
        }

        public async ValueTask<List<BlShippingForView>> FetchByPortScheduleIdListAsync(List<string> portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && portScheduleId.Contains(mstBl.PortScheduleId.ToString()))
                .Select(mstBl => new BlShippingForView
                {
                    PortScheduleId = mstBl.PortScheduleId,
                    ShippingCd = mstBl.ShippingCd,
                    ShippingNmJpn = mstBl.ShippingNmJpn
                })
                .Distinct()
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameBlAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .AnyAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlNo == blNo
                    && mstBl.OperatorCd == operatorCd);
        }

        public async ValueTask<bool> HasSameBlAsync(int blId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .AnyAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd
                    && mstBl.UpdateDt == updateDt);
        }

        public async ValueTask<MstBl> FetchByBlIdAndOperatorCdAsync(int blId, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .SingleOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstBl>> FetchByBlIdListAsync(IEnumerable<string> blIdList)
        {
            return await _context.MstBls
               .AsNoTracking()
                .Include(x => x.Containers)
               .Where(mstBl =>
                   blIdList.Contains(mstBl.BlId.ToString())
                   && mstBl.DeleteFlg == 0)
               .ToListAsync();
        }

        public async ValueTask<bool> IsNewBlNoAlreadyExistAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .AnyAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlNo == blNo
                    && mstBl.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstBl>> FetchByBlIdAndOperatorCdAndUpdateDtAsync(int blId, string operatorCd, DateTime? updateDt)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd
                    && mstBl.UpdateDt == updateDt)
                .ToListAsync();
        }

        public async ValueTask<MstBl> FetchByBlIdAndOperatorAsync(int blId, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .SingleOrDefaultAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.BlId == blId
                    && mstBl.OperatorCd == operatorCd);
        }

        public async ValueTask<List<MstBl>> FetchByBlIdOrPortScheduleAsync(int blId, int portSheduleId, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && (mstBl.BlId == blId
                    || blId == 0)
                    && (mstBl.PortScheduleId == portSheduleId
                    || portSheduleId == 0)
                    && mstBl.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<bool> IsUsingSameVesselAsync(string vesselCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .AnyAsync(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.VesselCd == vesselCd);
        }

        public async ValueTask<List<MstBl>> FetchMstBlListByBlNoAndOperatorCdAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BlNo == blNo
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchPortScheduleBlsWithTrackingAsync(int portScheduleId)
        {
            var _context = await _factory.CreateDbContextAsync();

            return await _context.MstBls
                .Include(bl => bl.Containers)
                .ThenInclude(container => container.Bls)
                .Where(bl =>
                    bl.DeleteFlg == 0
                    && bl.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchPortScheduleBlsWithoutTrackingAsync(int portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(bl => bl.Containers)
                .Where(bl =>
                    bl.DeleteFlg == 0
                    && bl.PortScheduleId == portScheduleId)
                .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchContainerBlsAsync(int conainerInfoId)
        {
            var container = await _context.MstContainers
                .AsNoTracking()
                .Include(container => container.Bls)
                .SingleOrDefaultAsync(container =>
                    container.DeleteFlg == 0
                    && container.ContainerInfoId == conainerInfoId);

            return container?.Bls ?? new();
        }

        public async ValueTask<List<string>> FetchBlIdListByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd)
        {
            return await _context.MstBls
            .AsNoTracking()
            .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.PortScheduleId == portScheduleId
                && mstBl.OperatorCd == operatorCd
                && !string.IsNullOrEmpty(mstBl.SecondVesselCd))
            .Select(mstBl => mstBl.BlId.ToString())
            .ToListAsync();
        }

        public async ValueTask<List<string>> FetchBlIdListBySecondVesselCdAndSecondVoyageNoAsync(string vesselCd, string voyageNo)
        {
            return await _context.MstBls
            .AsNoTracking()
            .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.SecondVesselCd == vesselCd
                && mstBl.SecondVoyageNo == voyageNo)
            .Select(mstBl => mstBl.BlId.ToString())
            .ToListAsync();
        }

        public async ValueTask<int> FetchBlIdByBlNoAndOperatorCdAsync(string blNo, string operatorCd)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BlNo == blNo
                    && x.OperatorCd == operatorCd)
                .OrderByDescending(x => x.BlId)
                .Select(x => x.BlId)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<List<MstBl>> FetchByOperatorCdAndBlNoAsync(string operatorCd, string blNo)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(x =>
                    x.DeleteFlg == 00
                    && x.OperatorCd == operatorCd
                    && x.BlNo == blNo)
                .ToListAsync();
        }
    }
}

