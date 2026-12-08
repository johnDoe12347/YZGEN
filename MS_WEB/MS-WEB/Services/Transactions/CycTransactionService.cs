using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class CycTransactionService : ICycTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public CycTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveCycImportInformationAsync(MstNaccsCyc naccsCyc, List<MstNaccsContainer> naccsContainerList, List<MstContainer> mstContainerList,
            List<MstBooking> mstBookingList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await CreateCycInfomationAsync(naccsCyc);
                await CreateNaccsContainerInformationAsync(naccsContainerList, naccsCyc.ReqId);
                await CreateNaccsSendReqInformationAsync(naccsCyc.OperatorCd, naccsCyc.ReqId);
                await UpdateMstContainerInformationAsync(naccsCyc, mstContainerList);
                await UpdateMstBookingInformationAsync(naccsCyc, mstBookingList);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask CreateCycInfomationAsync(MstNaccsCyc naccsCyc)
        {
            _context.MstNaccsCycs.Add(naccsCyc);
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
                NaccsCd = "CYC",
                StatFlg = 1,
                LastUpdatedByCd = "CYC_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

            _context.MstNaccsSendReqs.Add(naccsSendReq);
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerInformationAsync(MstNaccsCyc naccsCyc, List<MstContainer> mstContainerList)
        {
            foreach (var mstContainer in mstContainerList)
            {
                mstContainer.ReqId = naccsCyc.ReqId;
                mstContainer.NaccsCd = naccsCyc.NaccsCd;
                mstContainer.NaccsSendDt = naccsCyc.NaccsSendDt;
                mstContainer.NaccsProcessFlg = 0;
                mstContainer.UpdateDt = DateTime.Now;

                _context.Entry(mstContainer).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstBookingInformationAsync(MstNaccsCyc naccsCyc, List<MstBooking> mstBookingList)
        {
            foreach (var mstBooking in mstBookingList)
            {
                mstBooking.ReqId = naccsCyc.ReqId;
                mstBooking.NaccsCd = naccsCyc.NaccsCd;
                mstBooking.NaccsSendDt = naccsCyc.NaccsSendDt;
                mstBooking.NaccsProcessFlg = 0;
                mstBooking.UpdateDt = DateTime.Now;

                _context.Entry(mstBooking).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
