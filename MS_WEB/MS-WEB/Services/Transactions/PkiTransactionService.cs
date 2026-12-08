using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class PkiTransactionService : IPkiTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public PkiTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SavePkiInformationAsync(MstNaccsPki naccsPki, List<BlContainerInfo> blContainerInfoList, List<MstContainer> mstContainerList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreatePkiInfomationAsync(naccsPki);

                if (naccsPki.ReqId != 0)
                {
                    await CreateMstNaccsContainerAsync(naccsPki, blContainerInfoList);
                    await CreateNaccsSendReqInformationAsync(naccsPki);
                    await UpdateMstContainerInformationAsync(naccsPki, mstContainerList);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreatePkiInfomationAsync(MstNaccsPki naccsPki)
        {
            _context.MstNaccsPkis.Add(naccsPki);
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateNaccsSendReqInformationAsync(MstNaccsPki naccsPki)
        {
            var naccsSendReq = new MstNaccsSendReq()
            {
                ReqId = naccsPki.ReqId,
                OperatorCd = naccsPki.OperatorCd,
                NaccsCd = naccsPki.NaccsCd,
                StatFlg = 1,
                LastUpdatedByCd = "PKI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateMstNaccsContainerAsync(MstNaccsPki naccsPki, List<BlContainerInfo> blContainerInfoList)
        {
            MstNaccsContainer naccsContainer = null;

            foreach (var containerInfo in blContainerInfoList)
            {
                if (string.IsNullOrWhiteSpace(containerInfo.ContainerNo) && string.IsNullOrWhiteSpace(containerInfo.BlNo))
                    continue;

                naccsContainer = new MstNaccsContainer();
                naccsContainer.ReqId = naccsPki.ReqId;
                naccsContainer.ReqGroupId = naccsPki.ReqGroupId;
                naccsContainer.OperatorCd = naccsPki.OperatorCd;
                naccsContainer.NaccsCd = naccsPki.NaccsCd;
                naccsContainer.Cno = containerInfo.ContainerNo;
                naccsContainer.Bln = containerInfo.BlNo;
                naccsContainer.Dch = containerInfo.Dch;
                naccsContainer.Dm1 = containerInfo.DM_1;
                naccsContainer.Dm2 = containerInfo.DM_2;
                naccsContainer.Dm3 = containerInfo.DM_3;
                naccsContainer.Dm4 = containerInfo.DM_4;
                naccsContainer.Dm5 = containerInfo.DM_5;
                naccsContainer.LastUpdatedByCd = "PKI_UI";
                naccsContainer.CreateDt = DateTime.Now;
                naccsContainer.UpdateDt = DateTime.Now;

                _context.Entry(naccsContainer).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsPki naccsPki, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsPki.ReqId;
                mstContainer.NaccsCd = naccsPki.NaccsCd;
                mstContainer.NaccsSendDt = naccsPki.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0; //※0：送信処理中 ／1：送信正常完了／2：送信異常終了／3：受信正常終了／4：受信異常終了／5：再処理中
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
