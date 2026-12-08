using Microsoft.EntityFrameworkCore;
using MS_WEB.Data.Link;
using MS_WEB.Data;
using Microsoft.EntityFrameworkCore.Storage;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CstostGateInCTransactionService : ICstostGateInCTransactionService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factoryAomiLink;
        private readonly IDbContextFactory<AomiMsContext> _factoryAomiMs;
        private AOMILINKContext _contextAomiLink;
        private AomiMsContext _contextAomiMs;

        public CstostGateInCTransactionService(IDbContextFactory<AOMILINKContext> factoryAomiLink, IDbContextFactory<AomiMsContext> factoryAomiMs)
        {
            _factoryAomiLink = factoryAomiLink;
            _factoryAomiMs = factoryAomiMs;
        }

        public async ValueTask<int?> CstostGateInCTransactionAsync(MstPermission mstPermission, CstostGateinC gateInC)
        {
            int? statusCd = null;
            const int maxRetries = 5;
            var errorCount = 0;
            var gateInCTableName = "CSTOST_GATEIN_C";

            await InitializeAsync();

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();

            try
            {
                var seq = await GetNextSequenceValueAsync();
                gateInC.Seq = seq;

                await SaveCstostFlag(seq, gateInCTableName);
                await SaveCstostGateInCAsync(gateInC);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                string isStatusCdExistInGateInC;

                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);
                var isExistingSeqGateInC = false;

                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateInC = await FindToscstFlag(gateInC.Seq);

                    if (isExistingSeqGateInC)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateInC)
                    return statusCd;

                do
                {
                    isStatusCdExistInGateInC = await FindToscstGateInC(gateInC.Seq);

                    if (string.IsNullOrWhiteSpace(isStatusCdExistInGateInC))
                    {
                        await transaction.CommitAsync();
                        return statusCd;
                    }

                    if (isStatusCdExistInGateInC == "0")
                    {
                        statusCd = 0;
                        mstPermission.GateInReceptDate = null;

                        await UpdatePermissionAsync(mstPermission);
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            statusCd = Convert.ToInt32(isStatusCdExistInGateInC);

                        await UpdateErrorCountOnToscstGateInC(gateInC.Seq, errorCount);
                        errorCount++;
                    }
                } while (isStatusCdExistInGateInC != "0" && errorCount <= maxRetries);

                await transaction.CommitAsync();
                return statusCd;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveCstostGateInCAsync(CstostGateinC gateInC)
        {
            _contextAomiLink.Entry(gateInC).State = EntityState.Added;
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

        private async ValueTask<string> FindToscstGateInC(long seq)
        {
            var statusCd = "";

            var toscstGateInC = await _contextAomiLink
                .ToscstGateinCs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateInC != null)
            {
                statusCd = toscstGateInC.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateInC).State = EntityState.Deleted;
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
            currentPermission.GateInReceptDate = permission.GateInReceptDate;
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

        private async ValueTask UpdateErrorCountOnToscstGateInC(long seq, int errorCount)
        {
            var toscstGateInC = await _contextAomiLink
                .ToscstGateinCs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateInC.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateInC).State = EntityState.Modified;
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
