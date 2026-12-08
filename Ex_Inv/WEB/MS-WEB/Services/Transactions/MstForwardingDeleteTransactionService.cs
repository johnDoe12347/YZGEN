using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class MstForwardingDeleteTransactionService : IMstForwardingDeleteTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private DateTime _now;

        public MstForwardingDeleteTransactionService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask DeleteAsync(List<MstForwarding> forwardingList, string operatorCd)
        {
            _context = await _factory.CreateDbContextAsync();

            _now = DateTime.Now;

            await ExecuteDeleteForwardingAsync(forwardingList, operatorCd);
            await ExecuteDeleteContainerAsync(forwardingList, operatorCd);
        }

        private async ValueTask ExecuteDeleteForwardingAsync(List<MstForwarding> forwardingList, string operatorCd)
        {
            foreach (var forwarding in forwardingList)
            {
                var deleteForwarding = await FetchByForwardingIdAndUpdateDtAndOperatorCdAsync(forwarding.ForwardingId, forwarding.UpdateDt, operatorCd);

                if (deleteForwarding == null)
                    throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

                if (await FetchByForwardingNoAsync(deleteForwarding.ForwardingNo))
                    throw new InvalidOperationException("作業予定が存在するため、削除できません。");

                deleteForwarding.DeleteFlg = 1;
                //deleteForwarding.LastUpdatedByCd = forwarding.LastUpdatedByCd;
                deleteForwarding.UpdateDt = _now;

                _context.Entry(deleteForwarding).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask ExecuteDeleteContainerAsync(List<MstForwarding> forwardingList, string operatorCd)
        {
            var forwardingIdList = forwardingList.Select(x => x.ForwardingId.ToString()).ToList();
            var containerList = await FetchByForwardingIdListAndOperatorCdAsync(forwardingIdList, operatorCd);

            foreach (var container in containerList)
            {
                if (!string.IsNullOrWhiteSpace(container.ContainerNo))
                    throw new InvalidOperationException("コンテナNOが設定されているコンテナが存在するため、削除できません。");

                container.ForwardingId = null;
                container.DeleteFlg = 1;
                //container.LastUpdatedByCd = forwardingList.First().LastUpdatedByCd;
                container.UpdateDt = _now;

                _context.Entry(container).State = EntityState.Modified;

                await ExcuteDeletePermissionAsync(container.ContainerInfoId);
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask ExcuteDeletePermissionAsync(int containerInfoId)
        {
            var permission = await FetchByContainerInfoIdAsync(containerInfoId);

            if (permission != null)
            {
                permission.ForwardingId = null;
                permission.ForwardingNo = null;
                permission.DeleteFlg = 1;
                //permission.LastUpdatedByCd = LoginId;
                permission.UpdateDt = _now;

                _context.Entry(permission).State = EntityState.Modified;
            }
        }

        private async ValueTask<MstForwarding> FetchByForwardingIdAndUpdateDtAndOperatorCdAsync(int forwardingId, DateTime? updateDt, string operatorCd)
        {
            return await _context.MstForwardings
                .SingleOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingId == forwardingId
                    && x.UpdateDt == updateDt
                    && x.OperatorCd == operatorCd);
        }

        private async ValueTask<bool> FetchByForwardingNoAsync(string forwardingNo)
        {
            return await _context.YotWorkResults
                .AnyAsync(x =>
                    x.DeleteFlg == 0
                    && x.ForwardingNo == forwardingNo);
        }

        private async ValueTask<List<MstContainer>> FetchByForwardingIdListAndOperatorCdAsync(List<string> forwardingIdlist, string operatorCd)
        {
            return await _context.MstContainers
                .Where(x =>
                    x.DeleteFlg == 0
                    && forwardingIdlist.Contains(x.ForwardingId.ToString())
                    && x.OperatorCd == operatorCd)
                .ToListAsync();
        }

        private async ValueTask<MstPermission> FetchByContainerInfoIdAsync(int containerInfoId)
        {
            return await _context.MstPermissions
                .FirstOrDefaultAsync(x =>
                    x.DeleteFlg == 0
                    && x.ContainerInfoId == containerInfoId);
        }
    }
}
