using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CstostGateOutAccETransactionService : ICstostGateOutAccETransactionService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factoryAomiLink;
        private readonly IDbContextFactory<AomiMsContext> _factoryAomiMs;
        private AOMILINKContext _contextAomiLink;
        private AomiMsContext _contextAomiMs;
        private long _seqResult;

        public CstostGateOutAccETransactionService(IDbContextFactory<AOMILINKContext> factoryAomiLink, IDbContextFactory<AomiMsContext> factoryAomiMs)
        {
            _factoryAomiLink = factoryAomiLink;
            _factoryAomiMs = factoryAomiMs;
        }

        public async ValueTask<string> CstostGateOutAccETransactionAsync(MstContainer container, List<MstPermission> permissionList, CstostGateoutAccE gateOutAccE, CstostGateoutAcc gateOutAcc, Func<string, string, string> validationMessage)
        {
            var errorMessage = "";
            var errorCount = 0;
            var gateOutAccETableName = "CSTOST_GATEOUT_ACC_E";
            var gateOutAccTableName = "CSTOST_GATEOUT_ACC";
            const int maxRetries = 5;

            await InitializeAsync();

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();

            try
            {
                _seqResult = await GetNextSequenceValueAsync();

                await SaveCstostGateOutAccEAsync(gateOutAccE);
                await SaveCstostFlag(gateOutAccE.Seq, gateOutAccETableName);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                string isStatusCdExistInGateOutAccE;
                string isStatusCdExistInGateOutAcc;
                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);

                var isExistingSeqGateOutAccE = false;

                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateOutAccE = await FindToscstFlag(gateOutAccE.Seq);

                    if (isExistingSeqGateOutAccE)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateOutAccE)
                {
                    gateOutAcc.RegistrationId = "1";
                    await SaveCstostGateOutAccAsync(gateOutAcc);
                    await transaction.CommitAsync();
                    return validationMessage(gateOutAccE.ContainerNo, "");
                }

                do
                {
                    isStatusCdExistInGateOutAccE = await FindToscstGateOutAccE(gateOutAccE.Seq);

                    if (string.IsNullOrEmpty(isStatusCdExistInGateOutAccE))
                    {
                        gateOutAcc.RegistrationId = "1";
                        await SaveCstostGateOutAccAsync(gateOutAcc);
                        await transaction.CommitAsync();
                        return validationMessage(gateOutAccE.ContainerNo, "");
                    }

                    if (isStatusCdExistInGateOutAccE == "0")
                    {
                        errorCount = 0;
                        _seqResult = await GetNextSequenceValueAsync();

                        await SaveCstostGateOutAccAsync(gateOutAcc);
                        await SaveCstostFlag(gateOutAcc.Seq, gateOutAccTableName);
                        await transaction.CommitAsync();

                        transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                        currentTime = DateTime.Now;
                        waitingTime = currentTime.AddMilliseconds(10000);

                        var isExistingSeqGateOutAcc = false;

                        do
                        {
                            await Task.Delay(100);
                            isExistingSeqGateOutAcc = await FindToscstFlag(gateOutAcc.Seq);

                            if (isExistingSeqGateOutAcc)
                                break;

                            currentTime = DateTime.Now;

                        } while (currentTime <= waitingTime);

                        if (!isExistingSeqGateOutAcc)
                            return "タイムアウトが発生しました。ワークマネージャ画面に作業が表示されたか確認してください。";

                        do
                        {
                            isStatusCdExistInGateOutAcc = await FindToscstGateOutAcc(gateOutAcc.Seq);

                            if (string.IsNullOrEmpty(isStatusCdExistInGateOutAcc))
                            {
                                await transaction.CommitAsync();
                                return validationMessage(gateOutAcc.ContainerNo, "");
                            }

                            if (isStatusCdExistInGateOutAcc == "0")
                            {
                                await UpdateContainerAsync(container);
                                foreach (var mstPermission in permissionList)
                                    await UpdatePermissionAsync(mstPermission);
                            }
                            else
                            {
                                if (errorCount == maxRetries)
                                    errorMessage = validationMessage(gateOutAcc.ContainerNo, isStatusCdExistInGateOutAcc);

                                await UpdateErrorCountOnToscstGateOutAcc(gateOutAcc.Seq, errorCount);
                                errorCount++;
                            }
                        } while (isStatusCdExistInGateOutAcc != "0" && errorCount <= maxRetries);
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            errorMessage = validationMessage(gateOutAcc.ContainerNo, isStatusCdExistInGateOutAccE);

                        await UpdateErrorCountOnToscstGateOutAccE(gateOutAccE.Seq, errorCount);
                        errorCount++;
                    }
                } while (isStatusCdExistInGateOutAccE != "0" && errorCount <= maxRetries);

                await transaction.CommitAsync();
                return errorMessage;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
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

        private async ValueTask<string?> FindToscstGateOutAccE(long seq)
        {
            var statusCd = "";

            var toscstGateOutAccE = await _contextAomiLink
                .ToscstGateoutAccEs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateOutAccE is not null)
            {
                statusCd = toscstGateOutAccE?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateOutAccE).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask SaveCstostGateOutAccEAsync(CstostGateoutAccE gateOutAccE)
        {
            gateOutAccE.Seq = _seqResult;

            _contextAomiLink.Entry(gateOutAccE).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async Task UpdateContainerAsync(MstContainer container)
        {
            var result = await TryGetContainerAsync(container);

            if (result.sameDataExists)
                await UpdateContainerAsync(result.currentContainer, container);
        }

        private async ValueTask UpdateContainerAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.PlacardNo = container.PlacardNo;
            currentContainer.Remarks = container.Remarks;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            currentContainer.UpdateDt = container.UpdateDt;

            if (string.IsNullOrWhiteSpace(currentContainer.OperatorNmJpn))
                currentContainer.OperatorNmJpn = container.OperatorNmJpn;

            _contextAomiMs.Entry(currentContainer).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _contextAomiMs.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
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
            currentPermission.PlacardNo = permission.PlacardNo;

            _contextAomiMs.Entry(currentPermission).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _contextAomiMs.MstPermissions.FindAsync(permission.PermitId);
            return (targetPermission is not null, targetPermission);
        }

        private async ValueTask SaveCstostGateOutAccAsync(CstostGateoutAcc gateOutAcc)
        {
            gateOutAcc.Seq = _seqResult;

            _contextAomiLink.Entry(gateOutAcc).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask<string?> FindToscstGateOutAcc(long seq)
        {
            var statusCd = "";

            var toscstGateOutAcc = await _contextAomiLink
                .ToscstGateoutAccs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateOutAcc is not null)
            {
                statusCd = toscstGateOutAcc?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateOutAcc).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask UpdateErrorCountOnToscstGateOutAccE(long seq, int errorCount)
        {
            var toscstGateOutAccE = await _contextAomiLink
                .ToscstGateoutAccEs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateOutAccE.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateOutAccE).State = EntityState.Modified;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask UpdateErrorCountOnToscstGateOutAcc(long seq, int errorCount)
        {
            var toscstGateOutAcc = await _contextAomiLink
                .ToscstGateoutAccs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateOutAcc.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateOutAcc).State = EntityState.Modified;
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
