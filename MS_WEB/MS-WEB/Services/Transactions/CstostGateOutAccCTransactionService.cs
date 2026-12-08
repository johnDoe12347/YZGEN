using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CstostGateOutAccCTransactionService : ICstostGateOutAccCTransactionService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factoryAomiLink;
        private readonly IDbContextFactory<AomiMsContext> _factoryAomiMs;
        private AOMILINKContext _contextAomiLink;
        private AomiMsContext _contextAomiMs;

        public CstostGateOutAccCTransactionService(IDbContextFactory<AOMILINKContext> factoryAomiLink, IDbContextFactory<AomiMsContext> factoryAomiMs)
        {
            _factoryAomiLink = factoryAomiLink;
            _factoryAomiMs = factoryAomiMs;
        }

        public async ValueTask<int?> CstostGateOutAccCTransactionAsync(List<MstPermission> mstPermissionList, CstostGateoutAccC gateOutAccC)
        {
            int? statusCd = null;
            const int maxRetries = 5;
            var errorCount = 0;
            var gateOutAccCTableName = "CSTOST_GATEOUT_ACC_C";

            await InitializeAsync();

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();

            try
            {
                long seq = await GetNextSequenceValueAsync();
                gateOutAccC.Seq = seq;

                await SaveCstostFlag(seq, gateOutAccCTableName);
                await SaveCstostGateOutAccCAsync(gateOutAccC);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                string isStatusCdExistInGateOutAccC;
                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);

                var isExistingSeqGateOutAccC = false;

                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateOutAccC = await FindToscstFlag(gateOutAccC.Seq);

                    if (isExistingSeqGateOutAccC)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateOutAccC)
                    return statusCd;

                do
                {
                    isStatusCdExistInGateOutAccC = await FindToscstGateOutAccC(gateOutAccC.Seq);

                    if (string.IsNullOrEmpty(isStatusCdExistInGateOutAccC))
                    {
                        await transaction.CommitAsync();
                        return statusCd;
                    }

                    if (isStatusCdExistInGateOutAccC == "0")
                    {
                        statusCd = 0;
                        foreach (var mstPermission in mstPermissionList)
                        {
                            mstPermission.GateOutReceptDate = null;
                            await UpdatePermissionAsync(mstPermission);
                        }
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            statusCd = Convert.ToInt32(isStatusCdExistInGateOutAccC);

                        await UpdateErrorCountOnToscstGateOutAccC(gateOutAccC.Seq, errorCount);
                        errorCount++;
                    }
                } while (isStatusCdExistInGateOutAccC != "0" && errorCount <= maxRetries);

                await transaction.CommitAsync();
                return statusCd;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveCstostGateOutAccCAsync(CstostGateoutAccC gateOutAccC)
        {
            _contextAomiLink.Entry(gateOutAccC).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask InitializeAsync()
        {
            _contextAomiLink = await _factoryAomiLink.CreateDbContextAsync();
            _contextAomiMs = await _factoryAomiMs.CreateDbContextAsync();
        }

        private async ValueTask SaveCstostFlag(long seq, string tableName)
        {
            var cstostFlg = new CstostFlag();

            cstostFlg.TableName = tableName;
            cstostFlg.Flag = 1;
            cstostFlg.Seq = seq;
            cstostFlg.UpdateDt = DateTime.Now;

            _contextAomiLink.Entry(cstostFlg).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async Task<long> GetNextSequenceValueAsync()
        {
            var connection = _contextAomiLink.Database.GetDbConnection();
            long seq = 0;
            try
            {
                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync();

                var transaction = _contextAomiLink.Database.CurrentTransaction?.GetDbTransaction();

                using var command = connection.CreateCommand();
                command.CommandText = $"SELECT NEXT VALUE FOR LINKDB_SEQ AS SEQ";
                command.CommandType = System.Data.CommandType.Text;

                if (transaction != null)
                    command.Transaction = transaction;

                var result = await command.ExecuteScalarAsync();

                if (result != null)
                    seq = Convert.ToInt64(result);
            }
            catch (Exception ex)
            {
                throw;
            }
            return seq;
        }

        private async ValueTask<string> FindToscstGateOutAccC(long seq)
        {
            var statusCd = "";

            var toscstGateOutAccC = await _contextAomiLink
                .ToscstGateoutAccCs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateOutAccC != null)
            {
                statusCd = toscstGateOutAccC.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateOutAccC).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask UpdatePermissionAsync(MstPermission permission)
        {
            var result = await TryGetPermissionAsync(permission);

            if (result.sameDataExists)
                await UpdatePermissionAsync(result.currentPermission, permission);
        }

        private async ValueTask UpdatePermissionAsync(MstPermission? currentPermission, MstPermission permission)
        {
            currentPermission.GateOutReceptDate = permission.GateOutReceptDate;
            currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
            currentPermission.UpdateDt = permission.UpdateDt;

            _contextAomiMs.Entry(currentPermission).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _contextAomiMs.MstPermissions.FindAsync(permission.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask UpdateErrorCountOnToscstGateOutAccC(long seq, int errorCount)
        {
            var toscstGateOutAccC = await _contextAomiLink
                .ToscstGateoutAccCs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateOutAccC.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateOutAccC).State = EntityState.Modified;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask<bool> FindToscstFlag(long seq)
        {

            var toscstFlag = await _contextAomiLink
                 .ToscstFlags
                 .FirstOrDefaultAsync(x => x.Seq == seq);

            if (toscstFlag != null)
            {
                _contextAomiLink.Entry(toscstFlag).State = EntityState.Deleted;
                await _contextAomiLink.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
