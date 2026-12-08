using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CstostGateInFTransactionService : ICstostGateInFTransactionService
    {
        private readonly IDbContextFactory<AOMILINKContext> _factoryAomiLink;
        private readonly IDbContextFactory<AomiMsContext> _factoryAomiMs;
        private readonly IMsmDamageTypesQueryService _msmDamageTypesQueryService;
        private AOMILINKContext _contextAomiLink;
        private AomiMsContext _contextAomiMs;
        private long _seqResult;

        public CstostGateInFTransactionService(IDbContextFactory<AOMILINKContext> factoryAomiLink, IDbContextFactory<AomiMsContext> factoryAomiMs, IMsmDamageTypesQueryService msmDamageTypesQueryService)
        {
            _factoryAomiLink = factoryAomiLink;
            _factoryAomiMs = factoryAomiMs;
            _msmDamageTypesQueryService = msmDamageTypesQueryService;
        }

        public async ValueTask<string> SaveCstostGateInFTransactionAsync(CstostGateinF cstostGateinF, CstostGateinE cstostGateinE, MstContainer container, MstPermission permission, MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList, MsmPrinter printer, CstostGatein gateIn, Func<string, string, string> validationMessage)
        {
            var errorMessage = "";
            var errorCount = 0;
            const int maxRetries = 5;
            var gateInAccTableName = "CSTOST_GATEIN";

            await InitializeAsync();

            var transaction = await _contextAomiLink.Database.BeginTransactionAsync();

            try
            {
                _seqResult = await GetNextSequenceValueAsync();

                var (seq, containerNo, gateInAccFETableName) = await SaveGateInAsync(container, cstostGateinF, cstostGateinE);

                await SaveCstostFlag(seq, gateInAccFETableName);
                await transaction.CommitAsync();

                transaction = await _contextAomiLink.Database.BeginTransactionAsync();
                string isStatusCdExist = "";

                var currentTime = DateTime.Now;
                var waitingTime = currentTime.AddMilliseconds(10000);
                var isExistingSeqGateInF = false;

                do
                {
                    await Task.Delay(100);
                    isExistingSeqGateInF = await FindToscstFlag(seq);

                    if (isExistingSeqGateInF)
                        break;

                    currentTime = DateTime.Now;

                } while (currentTime <= waitingTime);

                if (!isExistingSeqGateInF)
                {
                    gateIn.RegistrationId = "1";
                    await SaveCstostGateInAccAsync(gateIn);
                    await transaction.CommitAsync();
                    return validationMessage(containerNo, "");
                }

                do
                {
                    if (container.FreightformCd == "F")
                        isStatusCdExist = await FindToscstGateInF(seq);
                    else if (container.FreightformCd == "E")
                        isStatusCdExist = await FindToscstGateInE(seq);

                    if (string.IsNullOrEmpty(isStatusCdExist))
                    {
                        gateIn.RegistrationId = "1";
                        await SaveCstostGateInAccAsync(gateIn);
                        await transaction.CommitAsync();
                        return validationMessage(containerNo, "");
                    }

                    if (isStatusCdExist == "0")
                    {
                        errorCount = 0;
                        _seqResult = await GetNextSequenceValueAsync();

                        await SaveCstostGateInAccAsync(gateIn);
                        await SaveCstostFlag(gateIn.Seq, gateInAccTableName);
                        await transaction.CommitAsync();

                        transaction = await _contextAomiLink.Database.BeginTransactionAsync();

                        currentTime = DateTime.Now;
                        waitingTime = currentTime.AddMilliseconds(10000);

                        var isExistingSeqGateIn = false;

                        do
                        {
                            await Task.Delay(100);
                            isExistingSeqGateIn = await FindToscstFlag(gateIn.Seq);

                            if (isExistingSeqGateIn)
                                break;

                            currentTime = DateTime.Now;

                        } while (currentTime <= waitingTime);

                        if (!isExistingSeqGateIn)
                            return "タイムアウトが発生しました。ワークマネージャ画面に作業が表示されたか確認してください。";

                        do
                        {
                            isStatusCdExist = await FindToscstGateIn(gateIn.Seq);

                            if (string.IsNullOrEmpty(isStatusCdExist))
                            {
                                await transaction.CommitAsync();
                                return validationMessage(gateIn.ContainerNo, "");
                            }

                            if (isStatusCdExist == "0")
                            {
                                await UpdateContainerAsync(container);
                                await UpdateMstPermissionAsync(permission);
                                await SaveMstEir(mstEir);
                                await SaveMstEirDamage(containerDamageDetailsList, mstEir.Id);
                                await SaveMstEirPrintRequest(printer.Id, mstEir.Id);
                            }
                            else
                            {
                                if (errorCount == maxRetries)
                                    errorMessage = validationMessage(gateIn.ContainerNo, isStatusCdExist);

                                await UpdateErrorCountOnToscstGateIn(gateIn.Seq, errorCount);
                                errorCount++;
                            }
                        } while (isStatusCdExist != "0" && errorCount <= maxRetries);
                    }
                    else
                    {
                        if (errorCount == maxRetries)
                            errorMessage = validationMessage(containerNo, isStatusCdExist);

                        if (container.FreightformCd == "F")
                            await UpdateErrorCountOnToscstGateInF(seq, errorCount);
                        else if (container.FreightformCd == "E")
                            await UpdateErrorCountOnToscstGateInE(seq, errorCount);

                        errorCount++;
                    }
                } while (isStatusCdExist != "0" && errorCount <= maxRetries);

                await transaction.CommitAsync();
                return errorMessage;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask<(long, string, string)> SaveGateInAsync(MstContainer container, CstostGateinF cstostGateinF, CstostGateinE cstostGateinE)
        {
            long seq = 0;
            string containerNo = "";
            string gateInAccFETableName = "";

            switch (container.FreightformCd)
            {
                case "F":
                    await SaveCstostGateInFAsync(cstostGateinF);
                    seq = cstostGateinF.Seq;
                    containerNo = cstostGateinF.ContainerNo;
                    gateInAccFETableName = "CSTOST_GATEIN_F";
                    break;

                case "E":
                    await SaveCstostGateInEAsync(cstostGateinE);
                    seq = cstostGateinE.Seq;
                    containerNo = cstostGateinE.ContainerNo;
                    gateInAccFETableName = "CSTOST_GATEIN_E";
                    break;
                default:
                    break;
            }

            return (seq, containerNo, gateInAccFETableName);
        }

        private async ValueTask InitializeAsync()
        {
            _contextAomiLink = await _factoryAomiLink.CreateDbContextAsync();
            _contextAomiMs = await _factoryAomiMs.CreateDbContextAsync();
        }

        private async ValueTask SaveCstostGateInFAsync(CstostGateinF cstostGateinF)
        {
            cstostGateinF.Seq = _seqResult;

            _contextAomiLink.Entry(cstostGateinF).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask SaveCstostGateInEAsync(CstostGateinE cstostGateinE)
        {
            cstostGateinE.Seq = _seqResult;

            _contextAomiLink.Entry(cstostGateinE).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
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

        private async ValueTask<string?> FindToscstGateInF(long seq)
        {
            var statusCd = "";

            var toscstGateInF = await _contextAomiLink
                .ToscstGateinFs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateInF is not null)
            {
                statusCd = toscstGateInF?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateInF).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask<string?> FindToscstGateInE(long seq)
        {
            var statusCd = "";

            var toscstGateInE = await _contextAomiLink
                .ToscstGateinEs
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateInE is not null)
            {
                statusCd = toscstGateInE?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateInE).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask UpdateContainerAsync(MstContainer container)
        {
            var result = await TryGetContainerAsync(container);

            if (result.sameDataExists)
                await UpdateContainerAsync(result.currentContainer, container);
        }

        private async ValueTask UpdateContainerAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.Pod = container.Pod;
            currentContainer.FinalDestinationCd = container.FinalDestinationCd;
            currentContainer.GrossWeight = container.GrossWeight;
            currentContainer.Seal1 = container.Seal1;
            currentContainer.Seal2 = container.Seal2;
            currentContainer.Seal3 = container.Seal3;
            currentContainer.Reseal1 = container.Reseal1;
            currentContainer.Reseal2 = container.Reseal2;
            currentContainer.Reseal3 = container.Reseal3;
            currentContainer.RefFlg = container.RefFlg;
            currentContainer.SetReeferTemp = container.SetReeferTemp;
            currentContainer.SetReeferUnit = container.SetReeferUnit;
            currentContainer.VentilatorOpeningDiv = container.VentilatorOpeningDiv;
            currentContainer.VentOpenRate = container.VentOpenRate;
            currentContainer.AmountOfVentilation = container.AmountOfVentilation;
            currentContainer.DangerFlg = container.DangerFlg;
            currentContainer.DangerImdg1 = container.DangerImdg1;
            currentContainer.DangerImdg2 = container.DangerImdg2;
            currentContainer.DangerImdg3 = container.DangerImdg3;
            currentContainer.DangerImdg4 = container.DangerImdg4;
            currentContainer.DangerImdg5 = container.DangerImdg5;
            currentContainer.DangerImdg6 = container.DangerImdg6;
            currentContainer.DangerImdg7 = container.DangerImdg7;
            currentContainer.DangerImdg8 = container.DangerImdg8;
            currentContainer.DangerImdg9 = container.DangerImdg9;
            currentContainer.DangerImdg10 = container.DangerImdg10;
            currentContainer.DangerUn1 = container.DangerUn1;
            currentContainer.DangerUn2 = container.DangerUn2;
            currentContainer.DangerUn3 = container.DangerUn3;
            currentContainer.DangerUn4 = container.DangerUn4;
            currentContainer.DangerUn5 = container.DangerUn5;
            currentContainer.DangerUn6 = container.DangerUn6;
            currentContainer.DangerUn7 = container.DangerUn7;
            currentContainer.DangerUn8 = container.DangerUn8;
            currentContainer.DangerUn9 = container.DangerUn9;
            currentContainer.DangerUn10 = container.DangerUn10;
            currentContainer.OverSizeFlg = container.OverSizeFlg;
            currentContainer.OverTop = container.OverTop;
            currentContainer.OverWideLeft = container.OverWideLeft;
            currentContainer.OverWideRight = container.OverWideRight;
            currentContainer.OverLengthFront = container.OverLengthFront;
            currentContainer.OverLengthAfter = container.OverLengthAfter;
            currentContainer.YardLocation = container.YardLocation;
            currentContainer.PlacardNo = container.PlacardNo;
            currentContainer.Remarks = container.Remarks;
            currentContainer.OperatorCd = container.OperatorCd;
            currentContainer.OperatorNmJpn = container.OperatorNmJpn;
            currentContainer.AsDryFlg = container.AsDryFlg;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;
            currentContainer.UpdateDt = container.UpdateDt;
            currentContainer.OperatorCd = container.OperatorCd;
            currentContainer.OperatorNmJpn = container.OperatorNmJpn;

            _contextAomiMs.Entry(currentContainer).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstContainer? currentContainer)> TryGetContainerAsync(MstContainer container)
        {
            var targetContainer = await _contextAomiMs.MstContainers.FindAsync(container.ContainerInfoId);
            return (targetContainer is not null, targetContainer);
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

        private async ValueTask UpdateErrorCountOnToscstGateIn(long seq, int errorCount)
        {
            var toscstGateIn = await _contextAomiLink
                .ToscstGateins
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateIn.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateIn).State = EntityState.Modified;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask UpdateErrorCountOnToscstGateInF(long seq, int errorCount)
        {
            var toscstGateInF = await _contextAomiLink
                .ToscstGateinFs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateInF.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateInF).State = EntityState.Modified;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask UpdateErrorCountOnToscstGateInE(long seq, int errorCount)
        {
            var toscstGateInE = await _contextAomiLink
                .ToscstGateinEs
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            toscstGateInE.ErrorCnt = errorCount;

            _contextAomiLink.Entry(toscstGateInE).State = EntityState.Modified;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask SaveCstostGateInAccAsync(CstostGatein gateInAcc)
        {
            gateInAcc.Seq = _seqResult;

            _contextAomiLink.Entry(gateInAcc).State = EntityState.Added;
            await _contextAomiLink.SaveChangesAsync();
        }

        private async ValueTask<string?> FindToscstGateIn(long seq)
        {
            var statusCd = "";

            var toscstGateIn = await _contextAomiLink
                .ToscstGateins
                .AsNoTracking()
                .Where(x => x.Seq == seq)
                .FirstOrDefaultAsync();

            if (toscstGateIn is not null)
            {
                statusCd = toscstGateIn?.StatusCd;

                if (statusCd == "0")
                {
                    _contextAomiLink.Entry(toscstGateIn).State = EntityState.Deleted;
                    await _contextAomiLink.SaveChangesAsync();
                }
            }

            return statusCd;
        }

        private async ValueTask UpdateMstPermissionAsync(MstPermission permission)
        {
            var result = await TryGetPermissionAsync(permission);

            if (result.sameDataExists)
                await UpdatePermissionAsync(result.currentPermission, permission);
            else
                await AddPermissionAsync(result.currentPermission, permission);
        }

        private async ValueTask UpdatePermissionAsync(MstPermission? currentPermission, MstPermission permission)
        {
            currentPermission.ContainerNo = permission.ContainerNo;
            currentPermission.GateInReceptDate = DateTime.Now;
            currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _contextAomiMs.Entry(currentPermission).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask AddPermissionAsync(MstPermission? currentPermission, MstPermission permission)
        {
            currentPermission = new MstPermission();

            currentPermission.PortScheduleId = permission.PortScheduleId;
            currentPermission.ContainerInfoId = permission.ContainerInfoId;
            currentPermission.ContainerNo = permission.ContainerNo;
            currentPermission.BookingId = permission.BookingId;
            currentPermission.BookingNo = permission.BookingNo;
            currentPermission.ImpOrExp = permission.ImpOrExp;
            currentPermission.EpPermitFlg = 0;
            currentPermission.DeleteFlg = 0;
            currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
            currentPermission.CreateDt = DateTime.Now;
            currentPermission.UpdateDt = DateTime.Now;
            currentPermission.GateInReceptDate = DateTime.Now;

            _contextAomiMs.Entry(currentPermission).State = EntityState.Added;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPermission? currentPermission)> TryGetPermissionAsync(MstPermission permission)
        {
            var targetPermission = await _contextAomiMs.MstPermissions.FindAsync(permission?.PermitId);
            return (targetPermission is not null, targetPermission);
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

        public async ValueTask UpdateMstContainerAndMstPermissionAsync(MstContainer container, MstPermission permission)
        {
            await InitializeAsync();
            await UpdateContainerDataAsync(container);
            await UpdatePermissionDataAsync(permission);
        }

        private async ValueTask UpdateContainerDataAsync(MstContainer container)
        {
            var result = await TryGetContainerAsync(container);

            if (result.sameDataExists)
                await UpdateContainerDataAsync(result.currentContainer, container);
        }

        private async ValueTask UpdateContainerDataAsync(MstContainer? currentContainer, MstContainer container)
        {
            currentContainer.ContainerNo = null;
            currentContainer.BookingId = container.BookingId;
            currentContainer.UpdateDt = DateTime.Now;
            currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;

            _contextAomiMs.Entry(currentContainer).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }

        private async ValueTask UpdatePermissionDataAsync(MstPermission permission)
        {
            var result = await TryGetPermissionAsync(permission);

            if (result.sameDataExists)
                await UpdatePermissionDataAsync(result.currentPermission, permission);
        }

        private async ValueTask UpdatePermissionDataAsync(MstPermission? currentPermission, MstPermission permission)
        {
            currentPermission.GateInDate = null;
            currentPermission.PickDt = null;
            currentPermission.LastUpdatedByCd = permission.LastUpdatedByCd;
            currentPermission.UpdateDt = DateTime.Now;

            _contextAomiMs.Entry(currentPermission).State = EntityState.Modified;
            await _contextAomiMs.SaveChangesAsync();
        }
    }
}
