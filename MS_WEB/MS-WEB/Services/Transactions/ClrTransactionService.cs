using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ClrTransactionService : IClrTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public ClrTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveClrAsync(MstNaccsClr naccsClr, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateClrInfomationAsync(naccsClr);
                await CreateNaccsSendReqInformationAsync(naccsClr.OperatorCd, naccsClr.ReqId);
                await UpdateMstContainerInfoAsync(naccsClr, mstContainerList);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async ValueTask SaveClrAsync(MstNaccsClr naccsClr, List<MstNaccsContainer> naccsContainerList, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateClrInfomationAsync(naccsClr);
                await CreateNaccsContainerInformationAsync(naccsContainerList, naccsClr.ReqId);
                await CreateNaccsSendReqInformationAsync(naccsClr.OperatorCd, naccsClr.ReqId);
                await UpdateMstContainerInfoAsync(naccsClr, mstContainerList);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateClrInfomationAsync(MstNaccsClr naccsClr)
        {
            _context.MstNaccsClrs.Add(naccsClr);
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
                NaccsCd = "CLR",
                StatFlg = 1,
                LastUpdatedByCd = "CLR_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInfoAsync(MstNaccsClr naccsClr, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsClr.ReqId;
                mstContainer.NaccsCd = naccsClr.NaccsCd;
                mstContainer.NaccsSendDt = naccsClr.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
    }
}
