using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class PkkTransactionService : IPkkTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public PkkTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SavePkkAsync(MstNaccsPkk pkk, List<BlContainerInfo> blContainerInfoList, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(pkk).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (pkk.ReqId != 0)
                {
                    await SaveMstNaccsContainerAsync(pkk, blContainerInfoList);
                    await SaveMstNaccsSendReqAsync(pkk);
                    await UpdateMstContainerInformationAsync(pkk, mstContainerList);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task SaveMstNaccsSendReqAsync(MstNaccsPkk pkk)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = pkk.ReqId;
            naccsSendReq.OperatorCd = pkk.OperatorCd;
            naccsSendReq.NaccsCd = pkk.NaccsCd;
            naccsSendReq.StatFlg = 1;
            naccsSendReq.LastUpdatedByCd = "PKK_UI";
            naccsSendReq.CreateDt = DateTime.Now;
            naccsSendReq.UpdateDt = DateTime.Now;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async Task SaveMstNaccsContainerAsync(MstNaccsPkk naccsPkk, List<BlContainerInfo> blContainerInfoList)
        {
            MstNaccsContainer naccsContainer = null;

            foreach (var containerInfo in blContainerInfoList)
            {
                if (string.IsNullOrWhiteSpace(containerInfo.ContainerNo) && string.IsNullOrWhiteSpace(containerInfo.BlNo))
                    continue;

                naccsContainer = new MstNaccsContainer();
                naccsContainer.ReqId = naccsPkk.ReqId;
                naccsContainer.ReqGroupId = naccsPkk.ReqGroupId;
                naccsContainer.OperatorCd = naccsPkk.OperatorCd;
                naccsContainer.NaccsCd = naccsPkk.NaccsCd;
                naccsContainer.Cno = containerInfo.ContainerNo;
                naccsContainer.Bln = containerInfo.BlNo;
                naccsContainer.Dch = containerInfo.Dch;
                naccsContainer.Dm1 = containerInfo.DM_1;
                naccsContainer.Dm2 = containerInfo.DM_2;
                naccsContainer.Dm3 = containerInfo.DM_3;
                naccsContainer.Dm4 = containerInfo.DM_4;
                naccsContainer.Dm5 = containerInfo.DM_5;
                naccsContainer.LastUpdatedByCd = "PKK_UI";
                naccsContainer.CreateDt = DateTime.Now;
                naccsContainer.UpdateDt = DateTime.Now;

                _context.Entry(naccsContainer).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsPkk naccsPkk, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsPkk.ReqId;
                mstContainer.NaccsCd = naccsPkk.NaccsCd;
                mstContainer.NaccsSendDt = naccsPkk.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0; //※0：送信処理中 ／1：送信正常完了／2：送信異常終了／3：受信正常終了／4：受信異常終了／5：再処理中
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
