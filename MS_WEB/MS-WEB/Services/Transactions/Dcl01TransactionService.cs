using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class Dcl01TransactionService : IDcl01TransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public Dcl01TransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveDcl01Async(MstNaccsDcl01 naccsDcl01, List<ContainerInfoData> containerInfoList, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsDcl01).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsDcl01.ReqId != 0)
                {
                    await SaveMstNaccsContainerAsync(naccsDcl01, containerInfoList);
                    await SaveMstNaccsSendReqAsync(naccsDcl01);
                    await UpdateMstContainerInformationAsync(naccsDcl01, mstContainerList);
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsDcl01 naccsDcl01)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = naccsDcl01.ReqId;
            naccsSendReq.OperatorCd = naccsDcl01.OperatorCd;
            naccsSendReq.NaccsCd = naccsDcl01.NaccsCd;
            naccsSendReq.StatFlg = 1;
            naccsSendReq.LastUpdatedByCd = "DCL01_UI";
            naccsSendReq.CreateDt = DateTime.Now;
            naccsSendReq.UpdateDt = DateTime.Now;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstNaccsContainerAsync(MstNaccsDcl01 naccsDcl01, List<ContainerInfoData> containerInfoList)
        {
            MstNaccsContainer naccsContainer = null;

            foreach (var containerInfo in containerInfoList)
            {
                naccsContainer = new MstNaccsContainer();

                if (string.IsNullOrWhiteSpace(containerInfo.ContainerNo)) continue;

                naccsContainer.ReqId = naccsDcl01.ReqId;
                naccsContainer.ReqGroupId = naccsDcl01.ReqGroupId;
                naccsContainer.NaccsCd = naccsDcl01.NaccsCd;
                naccsContainer.Cno = containerInfo.ContainerNo;
                naccsContainer.OperatorCd = naccsDcl01.OperatorCd;
                naccsContainer.LastUpdatedByCd = "DCL01_UI";
                naccsContainer.CreateDt = DateTime.Now;
                naccsContainer.UpdateDt = DateTime.Now;

                _context.Entry(naccsContainer).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsDcl01 naccsDcl01, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsDcl01.ReqId;
                mstContainer.NaccsCd = naccsDcl01.NaccsCd;
                mstContainer.NaccsSendDt = naccsDcl01.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
