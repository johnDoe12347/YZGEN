using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS174;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.User.OperatorCodes;

namespace MS_WEB.Services.Queries
{
    public class MstBlQueryService : IMstBlQueryService
    {
        private IDbContextFactory<AomiMsContext> _factory;
        private readonly AomiMsContext _context;

        public MstBlQueryService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
            _context = factory.CreateDbContext();
        }

        public async ValueTask<List<MstBl>> FetchByOperatorCdAndPortScheduleIdAsync(string operatorCd, int portScheduleId)
        {
            var mstBls = _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl =>
                    mstBl.DeleteFlg == 0
                    && mstBl.PortScheduleId == portScheduleId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(mstBl => mstBl.OperatorCd == operatorCd);

            return await mstBls.ToListAsync();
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
            var mstBls = _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(mstBl => mstBl.DeleteFlg == 0
                && mstBl.PortScheduleId.HasValue && portScheduleIds.Contains(mstBl.PortScheduleId.Value));

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(mstBl => mstBl.OperatorCd == operatorCd);

            return await mstBls.ToListAsync();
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
            var mstBls = _context.MstBls
                        .AsNoTracking()
                        .Include(x => x.Containers)
                        .Where(mstBl =>
                            mstBl.DeleteFlg == 0
                            && mstBl.BlId == blId);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(mstBl => mstBl.OperatorCd == operatorCd);

            return await mstBls.SingleOrDefaultAsync();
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
            var mstBls = _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BlNo == blNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(x => x.OperatorCd == operatorCd);

            return await mstBls.ToListAsync();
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

        public async ValueTask<List<MstBl>> FetchContainerBlsAsync(User user, MstPortschedule portschedule, string containerNumber)
        {
            var containers = _context.MstContainers
                .AsNoTracking()
                .Include(c => c.Bls)
                .Where(c => c.ContainerNo == containerNumber)
                .Where(c => c.DeleteFlg == 0);

            if (user.CannotQueryAcrossOperators())
                containers = containers.Where(c => c.OperatorCd == user.OperatorCode.Value);

            return await containers
                .SelectMany(c => c.Bls)
                .Where(b => b.PortScheduleId == portschedule.PortScheduleId)
                .ToListAsync();
        }

        public async ValueTask<MstBl?> IncludeRelatedBlsAsync(User user, MstBl bl)
        {
            var context = await _factory.CreateDbContextAsync();

            var bls = context.MstBls
                .Include(b => b.Containers)
                .ThenInclude(c => c.Bls)
                .Where(b => b.BlId == bl.BlId)
                .Where(b => b.DeleteFlg == 0);

            if (user.CannotQueryAcrossOperators())
                bls = bls.Where(b => b.OperatorCd == user.OperatorCode.Value);

            return await bls.FirstOrDefaultAsync();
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

        public async ValueTask<List<MstBl>> FetchByOperatorCdAndBlNoAsync(string operatorCd, string blNo)
        {
            var mstBls = _context.MstBls
                .AsNoTracking()
                .Include(x => x.Containers)
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.BlNo == blNo);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(x => x.OperatorCd == operatorCd);

            return await mstBls.ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchMstBlByBlIdListAsync(List<int> blIdList)
        {
            return await _context.MstBls
               .AsNoTracking()
               .Include(x => x.Containers)
               .Where(mstBl =>
                   blIdList.Contains(mstBl.BlId)
                   && mstBl.DeleteFlg == 0)
               .ToListAsync();
        }

        public async ValueTask<List<MstBl>> FetchSplitedBlListByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .Where(x =>
                    x.DeleteFlg == 0
                    && x.PortScheduleId == portScheduleId
                    && x.OriginalBlId != null)
                .ToListAsync();
        }

        public async ValueTask<MstBl?> FetchOriginalBlByBlIdAsync(int blId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 1
                    && x.BlId == blId);
        }

        public async ValueTask<MstBl?> FetchSplitedBlListByPortScheduleIdAndBlNoAndShippingCdAsync(int portScheduleId, string blNo, string shippingCd, string operatorCd)
        {
            var mstBls = _context.MstBls
                .AsNoTracking()
                .OrderByDescending(x => x.BlId)
                .Where(x => x.DeleteFlg == 0
                         && x.PortScheduleId == portScheduleId
                         && x.BlNo == blNo
                         && x.ShippingCd == shippingCd);

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBls = mstBls.Where(b => b.OperatorCd == operatorCd);

            return await mstBls.FirstOrDefaultAsync();
        }

        public async ValueTask<string?> FetchBlByEmptyCodeCdAsync(string blEmptyCode)
        {
            var lastValue = _context.MstBls
            .Where(e => e.BlNo.StartsWith(blEmptyCode))
            .Select(e => e.BlNo)
            .OrderByDescending(e => e)
            .FirstOrDefault();

            return lastValue;
        }

        public async ValueTask<List<MstBl>> FetchByBlIdListAndOperatorCdAsync(List<int> blIdList, string operatorCd)
        {
            var mstBlsList = await _context.MstBls
                        .AsNoTracking()
                        .Include(x => x.Containers)
                        .Where(mstBl =>
                            mstBl.DeleteFlg == 0
                            && blIdList.Contains(mstBl.BlId))
                        .ToListAsync();

            if (User.CannotQueryAcrossOperators(operatorCd))
                mstBlsList = mstBlsList.Where(mstBl => mstBl.OperatorCd == operatorCd).ToList();

            return mstBlsList.ToList();
        }

        public async ValueTask<List<MstBl>> FetchParentBlByPortScheduleIdAsync(int portScheduleId)
        {
            return await _context.MstBls
                .AsNoTracking()
                .OrderBy(x => x.BlId)
                .Where(x => x.PortScheduleId == portScheduleId)
                .ToListAsync();
        }
    }
}

