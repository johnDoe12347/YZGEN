using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CstostGateOutTransactionService : ICstostGateOutTransactionService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factoryAomiLink;
        private readonly IDbContextFactory<AomiMsContext> _factoryAomiMs;
        private readonly IMsmDamageTypesQueryService _msmDamageTypesQueryService;
        private AOMILINKContext _contextAomiLink;
        private AomiMsContext _contextAomiMs;
        private long _seqResult;

        public CstostGateOutTransactionService(IDbContextFactory<AOMILINKContext> factoryAomiLink, IDbContextFactory<AomiMsContext> factoryAomiMs, IMsmDamageTypesQueryService msmDamageTypesQueryService)
        {
            _factoryAomiLink = factoryAomiLink;
            _factoryAomiMs = factoryAomiMs;
            _msmDamageTypesQueryService = msmDamageTypesQueryService;
        }

        public async ValueTask<string> CstostGateOutTransactionAsync(MstContainer container, List<MstPermission> mstPermissionList, CstostGateout gateOut, MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList, MsmPrinter printer, Func<string, string, string> validationMessage)
        {
            var errorMessage = "";
            var errorCount = 0;
            var gateOutTableName = "CSTOST_GATEOUT";
            const int maxRetries = 5;

            await InitializeAsync();

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();

            try
            {
                _seqResult = await GetNextSequenceValueAsync();

                await SaveCstostGateOutAsync(gateOut);
                await SaveCstostFlag(gateOut.Seq, gateOutTableName);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                string isStatusCdExistInGateOut;
                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);

                var isExistingSeqGateOut = false;
                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateOut = await FindToscstFlag(gateOut.Seq);

                    if (isExistingSeqGateOut)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateOut)
                {
                    return "タイムアウトが発生しました。EIRが印刷されたか確認してください。";
                }

                do
                {
                    isStatusCdExistInGateOut = await FindToscstGateOut(gateOut.Seq);

                    if (string.IsNullOrEmpty(isStatusCdExistInGateOut))
                    {
                        await transaction.CommitAsync();
                        return validationMessage(gateOut.ContainerNo, "");
                    }

                    if (isStatusCdExistInGateOut == "0")
                    {
                        await UpdateContainerAsync(container);

                        foreach (var permission in mstPermissionList)
                            await UpdatePermissionAsync(permission);

                        await SaveMstEir(mstEir);
                        await SaveMstEirDamage(containerDamageDetailsList, mstEir.Id);
                        await SaveMstEirPrintRequest(printer.Id, mstEir.Id);
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            errorMessage = validationMessage(gateOut.ContainerNo, isStatusCdExistInGateOut);

                        await UpdateErrorCountOnToscstGateOut(gateOut.Seq, errorCount);
                        errorCount++;
                    }
                } while (isStatusCdExistInGateOut != "0" && errorCount <= maxRetries);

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

        private async ValueTask SaveMstEir(MstEir mstEir)
        {
            _contextAomiMs.Entry(mstEir).State = EntityState.Added;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask SaveMstEirDamage(List<MstContainerDamageDetail> containerDamageDetailsList, int eirId)
        {
            var damageTypesList = await _msmDamageTypesQueryService.FetchAllAsync();

            MstEirDamage eirDamage = null;

            foreach (var item in containerDamageDetailsList)
            {
                eirDamage = new MstEirDamage();

                var damageType = damageTypesList.FirstOrDefault(d => d.Id == item.DamageTypeId);

                eirDamage.EirId = eirId;
                eirDamage.DamageTypeCode = damageType?.Code;
                eirDamage.DamageLabel = item.Label;
                eirDamage.DamageSurfaceCode = item.DamageSurfaceCode;
                eirDamage.XCoordinate = item.XCoordinate;
                eirDamage.YCoordinate = item.YCoordinate;
                eirDamage.Remarks = item.Remarks;
                eirDamage.IsDeleted = false;
                eirDamage.CreatedUser = item.LastUpdatedByCd;
                eirDamage.CreatedDt = DateTime.Now;

                _contextAomiMs.Entry(eirDamage).State = EntityState.Added;
            }

            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask SaveMstEirPrintRequest(int printerId, int eirId)
        {
            var eirPrintRequest = new MstEirPrintRequest();
            eirPrintRequest.MsmPrinterId = printerId;
            eirPrintRequest.MstEirId = eirId;

            _contextAomiMs.Entry(eirPrintRequest).State = EntityState.Added;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask SaveCstostGateOutAsync(CstostGateout gateOut)
        {
            gateOut.Seq = _seqResult;

            _contextAomiLink.Entry(gateOut).State = EntityState.Added;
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
            currentContainer.Seal1 = container.Seal1;
            currentContainer.Seal2 = container.Seal2;
            currentContainer.Seal3 = container.Seal3;
            currentContainer.Reseal1 = container.Reseal1;
            currentContainer.Reseal2 = container.Reseal2;
            currentContainer.Reseal3 = container.Reseal3;
            currentContainer.Remarks = container.Remarks;
            currentContainer.FreightformCd = container.FreightformCd;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            currentContainer.UpdateDt = container.UpdateDt;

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
            currentPermission.GateOutDate = permission.GateOutDate;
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

        private async ValueTask<string?> FindToscstGateOut(long seq)
        {
            var statusCd = "";

            var toscstGateOut = await _contextAomiLink
                .ToscstGateouts
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateOut is not null)
            {
                statusCd = toscstGateOut?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateOut).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask UpdateErrorCountOnToscstGateOut(long seq, int errorCount)
        {
            var toscstGateOut = await _contextAomiLink
                .ToscstGateouts
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateOut.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateOut).State = EntityState.Modified;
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

        public async ValueTask<string> CstostGateOutTransactionAsync(CstostVanChg cstostVanChg, MstPermission permission, Func<string, string, string> validationMessage)
        {
            await InitializeAsync();

            var errorMessage = "";
            var errorCount = 0;
            var gateOutTableName = "CSTOST_VAN_CHG";
            const int maxRetries = 5;

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();
            try
            {
                _seqResult = await GetNextSequenceValueAsync();

                await CreateCstostVanChg(cstostVanChg);
                await SaveCstostFlag(cstostVanChg.Seq, gateOutTableName);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                string isStatusCdExistInGateOut;
                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);

                var isExistingSeqGateOut = false;
                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateOut = await FindToscstFlag(cstostVanChg.Seq);

                    if (isExistingSeqGateOut)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateOut)
                {
                    return validationMessage(cstostVanChg.ContainerNo, "");
                }

                do
                {
                    isStatusCdExistInGateOut = await FindToscstVanChg(cstostVanChg.Seq);

                    if (string.IsNullOrEmpty(isStatusCdExistInGateOut))
                    {
                        await transaction.CommitAsync();
                        return validationMessage(cstostVanChg.ContainerNo, "");
                    }

                    if (isStatusCdExistInGateOut == "0")
                    {
                        await UpdateMstPermission(permission);
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            errorMessage = validationMessage(cstostVanChg.ContainerNo, isStatusCdExistInGateOut);

                        await UpdateErrorCountOnToscstGateOut(cstostVanChg.Seq, errorCount);
                        errorCount++;
                    }
                } while (isStatusCdExistInGateOut != "0" && errorCount <= maxRetries);

                await transaction.CommitAsync();
                return errorMessage;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask UpdateMstPermission(MstPermission permission)
        {
            var result = await TryGetPermissionAsync(permission);

            if (result.sameDataExists)
            {
                result.currentPermission.GateOutReceptDate = permission.GateOutReceptDate;
                result.currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
                result.currentPermission.UpdateDt = DateTime.Now;

                _contextAomiMs.Entry(result.currentPermission).State = EntityState.Modified;
                await _contextAomiMs.SaveChangesAsync();
            }
        }

        private async ValueTask CreateCstostVanChg(CstostVanChg cstostVanChg)
        {
            cstostVanChg.Seq = _seqResult;

            _contextAomiLink.Entry(cstostVanChg).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask<string?> FindToscstVanChg(long seq)
        {
            var statusCd = "";

            var toscstVanChg = await _contextAomiLink
                .ToscstVanChgs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstVanChg is not null)
            {
                statusCd = toscstVanChg?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstVanChg).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }
    }
}
