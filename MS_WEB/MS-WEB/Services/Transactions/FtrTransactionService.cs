using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class FtrTransactionService : IFtrTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public FtrTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// NACCS送信情報（FTR）テーブル（MST_NACCS_FTR）
        /// </summary>
        /// <param name="naccsFtr"></param>
        /// <param name="ftrdatalst"></param>
        /// <param name="mstContainerList"></param>
        /// <param name="mstBlList"></param>
        /// <returns></returns>
        public async ValueTask SaveFtrAsync(MstNaccsFtr naccsFtr, List<FtrParamClass> ftrdatalst, List<MstContainer> mstContainerList, List<MstBl> mstBlList)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Entry(naccsFtr).State = EntityState.Added;
                await _context.SaveChangesAsync();

                if (naccsFtr.ReqId != 0)
                {
                    await SaveMstNaccsContainerAsync(naccsFtr, ftrdatalst);
                    await SaveMstNaccsSendReqAsync(naccsFtr);
                    await UpdateMstContainerInformationAsync(naccsFtr, mstContainerList);
                    await UpdateMstBlInformationAsync(naccsFtr, mstBlList);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// NACCS送信コンテナテーブル（MST_NACCS_CONTAINER）
        /// </summary>
        /// <param name="naccsFTR"></param>
        /// <param name="ftrdatalst"></param>
        /// <returns></returns>
        private async ValueTask SaveMstNaccsContainerAsync(MstNaccsFtr naccsFTR, List<FtrParamClass> ftrdatalst)
        {
            MstNaccsContainer naccsContainer = null;

            foreach (var item in ftrdatalst)
            {
                naccsContainer = new MstNaccsContainer();
                naccsContainer.ReqId = naccsFTR.ReqId;//処理要求ID※DB_SEQ
                naccsContainer.ReqGroupId = naccsFTR.ReqGroupId;//要求グループID※'1’（初期値）
                naccsContainer.OperatorCd = naccsFTR.OperatorCd;//港運会社コード※(ログインユーザーの元請コード)：IK,SK,SW,DK,NT
                naccsContainer.NaccsCd = naccsFTR.NaccsCd;//業務コード※'FTR’
                naccsContainer.Cno = item.ContainerNo;//コンテナ番号
                naccsContainer.Ftd = item.FreetimeTo.Replace("/", "");//フリータイム日付
                naccsContainer.LastUpdatedByCd = naccsFTR.LastUpdatedByCd;//最終更新ユーザー※'FTR_UI’
                naccsContainer.CreateDt = naccsFTR.CreateDt;//作成日時※システム日時
                naccsContainer.UpdateDt = naccsFTR.UpdateDt;//更新日時※システム日時

                _context.Entry(naccsContainer).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// NACCS送信要求テーブル（MST_NACCS_SEND_REQ）
        /// </summary>
        /// <param name="naccsFTR"></param>
        /// <returns></returns>
        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsFtr naccsFTR)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = naccsFTR.ReqId;
            naccsSendReq.OperatorCd = naccsFTR.OperatorCd;
            naccsSendReq.NaccsCd = naccsFTR.NaccsCd;
            naccsSendReq.StatFlg = 1;//※1：送信要求（初期値）／2：送信処理中／3：送信済
            naccsSendReq.LastUpdatedByCd = naccsFTR.LastUpdatedByCd;
            naccsSendReq.CreateDt = naccsFTR.CreateDt;
            naccsSendReq.UpdateDt = naccsFTR.UpdateDt;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// B/L情報テーブル（MST_BL）
        /// </summary>
        /// <param name="naccsFTR"></param>
        /// <param name="mstBlList"></param>
        /// <returns></returns>
        private async ValueTask UpdateMstBlInformationAsync(MstNaccsFtr naccsFTR, List<MstBl> mstBlList)
        {
            foreach (var mstBl in mstBlList)
            {
                mstBl.ReqId = naccsFTR.ReqId;
                mstBl.NaccsCd = naccsFTR.NaccsCd;
                mstBl.NaccsSendDt = naccsFTR.NaccsSendDt;
                mstBl.NaccsProcessFlg = 0; //※0：送信処理中 ／1：送信正常完了／2：送信異常終了／3：受信正常終了／4：受信異常終了／5：再処理中
                mstBl.UpdateDt = DateTime.Now;

                _context.Entry(mstBl).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// コンテナ情報テーブル（MST_CONTAINER）
        /// </summary>
        /// <param name="naccsFTR"></param>
        /// <param name="mstContainerList"></param>
        /// <returns></returns>
        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsFtr naccsFTR, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsFTR.ReqId;
                mstContainer.NaccsCd = naccsFTR.NaccsCd;
                mstContainer.NaccsSendDt = naccsFTR.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0; //※0：送信処理中 ／1：送信正常完了／2：送信異常終了／3：受信正常終了／4：受信異常終了／5：再処理中
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
