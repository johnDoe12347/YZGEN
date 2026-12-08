using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CybTransactionService : ICybTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CybTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCybInformationAsync(MstNaccsCyb naccsCyb, List<MstNaccsContainer> naccsContainerList, MstContainer mstContainer, List<MstBl> mstBlList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsCyb).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsCyb.ReqId != 0)
                {
                    await CreateNaccsContainerInformationAsync(naccsContainerList, naccsCyb);
                    await CreateNaccsSendReqInformationAsync(naccsCyb);
                    await UpdateMstContainerInformationAsync(naccsCyb, mstContainer);
                    await UpdateMstBlInformationAsync(naccsCyb, mstBlList);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateNaccsContainerInformationAsync(List<MstNaccsContainer> naccsContainerList, MstNaccsCyb naccsCyb)
        {
            foreach (var naccsContainer in naccsContainerList)
            {
                naccsContainer.ReqId = naccsCyb.ReqId;
                naccsContainer.ReqGroupId = naccsCyb.ReqGroupId;
                naccsContainer.OperatorCd = naccsCyb.OperatorCd;
                naccsContainer.NaccsCd = naccsCyb.NaccsCd;
                _context.MstNaccsContainers.Add(naccsContainer);
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsCyb naccsCyb)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsCyb.ReqId,
                OperatorCd = naccsCyb.OperatorCd,
                NaccsCd = naccsCyb.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = naccsCyb.LastUpdatedByCd,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now,
                DeleteFlg = 0
            };

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstBlInformationAsync(MstNaccsCyb naccsCyb, List<MstBl> mstBlList)
        {
            foreach (var mstBl in mstBlList)
            {
                mstBl.ReqId = naccsCyb.ReqId;
                mstBl.NaccsCd = naccsCyb.NaccsCd;
                mstBl.NaccsSendDt = naccsCyb.NaccsSendDt;
                mstBl.NaccsProcessFlg = 0;
                mstBl.UpdateDt = DateTime.Now;

                _context.Entry(mstBl).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCyb naccsCyb, MstContainer mstContainer)
        {
            mstContainer.ReqId = naccsCyb.ReqId;
            mstContainer.NaccsCd = naccsCyb.NaccsCd;
            mstContainer.NaccsSendDt = naccsCyb.NaccsSendDt;
            mstContainer.NaccsProcessFlg = 0;
            mstContainer.UpdateDt = DateTime.Now;

            _context.Entry(mstContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
