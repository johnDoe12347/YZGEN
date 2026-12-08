using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class SaiTransactionService : ISaiTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public SaiTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveSaiAsync(MstNaccsSai naccsSai, List<MstNaccsContainer> naccsContainerList, MstBl mstBl, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateSaiInfomationAsync(naccsSai);
                await CreateNaccsContainerInformationAsync(naccsContainerList, naccsSai.ReqId);
                await CreateNaccsSendReqInformationAsync(naccsSai);
                await UpdateMstBlInformationAsync(naccsSai, mstBl);
                await UpdateMstContainerInformationAsync(naccsSai, mstContainerList);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateSaiInfomationAsync(MstNaccsSai naccsSai)
        {
            _context.MstNaccsSais.Add(naccsSai);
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

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsSai naccsSai)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsSai.ReqId,
                OperatorCd = naccsSai.OperatorCd,
                NaccsCd = naccsSai.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = naccsSai.LastUpdatedByCd,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstBlInformationAsync(MstNaccsSai naccsSai, MstBl mstBl)
        {
            mstBl.ReqId = naccsSai.ReqId;
            mstBl.NaccsCd = naccsSai.NaccsCd;
            mstBl.NaccsSendDt = naccsSai.NaccsSendDt;
            mstBl.NaccsProcessFlg = 0;
            mstBl.UpdateDt = DateTime.Now;

            _context.Entry(mstBl).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsSai naccsSai, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsSai.ReqId;
                mstContainer.NaccsCd = naccsSai.NaccsCd;
                mstContainer.NaccsSendDt = naccsSai.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
