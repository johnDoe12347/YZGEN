using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.N4906;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class DccTransactionService : IDccTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public DccTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveDccAsync(List<MstNaccsDcc> naccsDccList, List<ContainerInfoDataGridView> containerInfoList, List<MstContainer> mstContainerList, List<MstBooking> mstBookingList)
        {
            _context = await _factory.CreateDbContextAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var reqId = 0;

                var lastReqId = await _context.MstNaccsDccs
                    .Select(x => (int?)x.ReqId)
                    .MaxAsync() ?? 0;  // if table empty, default to 0

                reqId = lastReqId + 1;

                foreach (var naccsDcc in naccsDccList)
                {
                    naccsDcc.ReqId = reqId;

                    _context.Entry(naccsDcc).State = EntityState.Added;

                    var naccsContainerInfoList = containerInfoList
                        .Where(c => c.ReqGroupId == naccsDcc.ReqGroupId)
                        .ToList();

                    await SaveMstNaccsContainerAsync(naccsDcc, naccsContainerInfoList);
                }
                await _context.SaveChangesAsync();

                var firstnaccsDcc = naccsDccList.First();
                if (reqId != 0)
                {
                    await SaveMstNaccsSendReqAsync(firstnaccsDcc);
                    await UpdateMstContainerInformationAsync(firstnaccsDcc, mstContainerList);
                    await UpdateMstBookingInformationAsync(firstnaccsDcc, mstBookingList);
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstNaccsSendReqAsync(MstNaccsDcc naccsDcc)
        {
            var naccsSendReq = new MstNaccsSendReq();

            naccsSendReq.ReqId = naccsDcc.ReqId;
            naccsSendReq.OperatorCd = naccsDcc.OperatorCd;
            naccsSendReq.NaccsCd = naccsDcc.NaccsCd;
            naccsSendReq.StatFlg = 1;
            naccsSendReq.LastUpdatedByCd = "DCC_UI";
            naccsSendReq.CreateDt = DateTime.Now;
            naccsSendReq.UpdateDt = DateTime.Now;

            _context.Entry(naccsSendReq).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstNaccsContainerAsync(MstNaccsDcc naccsDcc, List<ContainerInfoDataGridView> containerInfoLIst)
        {
            MstNaccsContainer naccsContainer = null;

            foreach (var containerInfo in containerInfoLIst)
            {
                naccsContainer = new MstNaccsContainer();
                naccsContainer.Cno = containerInfo.ContainerNo;
                naccsContainer.Se1 = containerInfo.SealNo;
                naccsContainer.Siz = containerInfo.NaccsContainerSizeCd;
                naccsContainer.Typ = containerInfo.NaccsContainerTypeCd;
                naccsContainer.ReqGroupId = containerInfo.ReqGroupId;
                naccsContainer.ReqId = naccsDcc.ReqId;
                naccsContainer.OperatorCd = naccsDcc.OperatorCd;
                naccsContainer.NaccsCd = naccsDcc.NaccsCd;
                naccsContainer.LastUpdatedByCd = "DCC_UI";
                naccsContainer.CreateDt = DateTime.Now;
                naccsContainer.UpdateDt = DateTime.Now;

                _context.Entry(naccsContainer).State = EntityState.Added;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsDcc naccsDcc, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsDcc.ReqId;
                mstContainer.NaccsCd = naccsDcc.NaccsCd;
                mstContainer.NaccsSendDt = naccsDcc.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstBookingInformationAsync(MstNaccsDcc naccsDcc, List<MstBooking> mstBookingList)
        {
            foreach (var mstBooking in mstBookingList)
            {
                mstBooking.ReqId = naccsDcc.ReqId;
                mstBooking.NaccsCd = naccsDcc.NaccsCd;
                mstBooking.NaccsSendDt = naccsDcc.NaccsSendDt;
                mstBooking.NaccsProcessFlg = 0;
                mstBooking.UpdateDt = DateTime.Now;

                _context.Entry(mstBooking).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
    }
}
