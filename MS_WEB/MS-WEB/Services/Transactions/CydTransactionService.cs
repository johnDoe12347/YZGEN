using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CydTransactionService : ICydTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CydTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCydAsync(MstNaccsCyd naccsCyd, List<MstNaccsContainer> naccsContainerList, MstBl mstBl, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateCydInfomationAsync(naccsCyd);
                await CreateNaccsContainerInformationAsync(naccsContainerList, naccsCyd.ReqId);
                await CreateNaccsSendReqInformationAsync(naccsCyd.OperatorCd, naccsCyd.ReqId);
                await UpdateMstBlInformationAsync(naccsCyd, mstBl);
                await UpdateMstContainerInformationAsync(naccsCyd, mstContainerList);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateCydInfomationAsync(MstNaccsCyd naccsCyd)
        {
            _context.MstNaccsCyds.Add(naccsCyd);
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateNaccsContainerInformationAsync(List<MstNaccsContainer> naccsContainerList, int reqId)
        {
            foreach (var naccsContainer in naccsContainerList)
            {
                naccsContainer.ReqId = reqId;
                _context.MstNaccsContainers.Add(naccsContainer);
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(string operatorCd, int reqId)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = reqId,
                OperatorCd = operatorCd,
                NaccsCd = "CYD",
                StatFlg = 1,
                LastUpdatedByCd = "CYD_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstBlInformationAsync(MstNaccsCyd naccsCyd, MstBl mstBl)
        {
            mstBl.ReqId = naccsCyd.ReqId;
            mstBl.NaccsCd = naccsCyd.NaccsCd;
            mstBl.NaccsSendDt = naccsCyd.NaccsSendDt;
            mstBl.NaccsProcessFlg = 0;
            mstBl.UpdateDt = DateTime.Now;

            _context.Entry(mstBl).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCyd naccsCyd, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsCyd.ReqId;
                mstContainer.NaccsCd = naccsCyd.NaccsCd;
                mstContainer.NaccsSendDt = naccsCyd.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
