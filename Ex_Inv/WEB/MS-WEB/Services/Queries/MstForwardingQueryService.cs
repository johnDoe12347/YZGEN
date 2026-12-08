using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MstForwardingQueryService : IMstForwardingQueryService
    {
        private readonly MSWeb01Context _context;

        public MstForwardingQueryService(MSWeb01Context context)
        {
            _context = context;
        }
        
        public async ValueTask<MstForwarding> FetchByForwardingIdAsync(int forwardingId)
        {
            return await _context.MstForwardings
                .AsNoTracking()
                .SingleOrDefaultAsync(mstForwarding => 
                    mstForwarding.DeleteFlg == 0
                    && mstForwarding.ForwardingId == forwardingId);
        }

        public async ValueTask<List<MstForwarding>> FetchByShippingCdForwardingDivForwardingDateAndOperatorCdAsync(string shippingCd, int forwardingDiv, DateTime forwardingDate, string operatorCd)
        {
            return await _context.MstForwardings
               .AsNoTracking()
               .Where(x =>
                   x.DeleteFlg == 0
                   && (string.IsNullOrWhiteSpace(shippingCd)
                       || x.ShippingCd == shippingCd)
                   && (forwardingDiv == 0
                       || x.ForwardingDiv == forwardingDiv)
                   && (forwardingDate == null
                       || x.ForwardingDate == forwardingDate)
                   && x.OperatorCd == operatorCd)
               .ToListAsync();
        }

        public async ValueTask<List<MstForwarding>> FetchByForwardingIdListAndOperatorCdAsync(List<string> forwardingIdList, string operatorCd)
        {
            return await _context.MstForwardings
               .AsNoTracking()
               .Where(x =>
                   x.DeleteFlg == 0
                   && x.OperatorCd == operatorCd
                   && forwardingIdList.Contains(x.ForwardingId.ToString()))
               .ToListAsync();
        }
        

        public async ValueTask<MstForwarding?> FetchByForwardingIdAndOperatorCdAsync(int forwardingId, string operatorCd)
        {
            return await _context.MstForwardings
               .AsNoTracking()
               .SingleOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.OperatorCd == operatorCd
                   && x.ForwardingId == forwardingId);
        }

        public async ValueTask<List<MstForwarding>> FetchByForwardingNoAsync(string inputForwardingNo)
        {
           return await _context.MstForwardings
                .AsNoTracking()
                .Where(mstForwarding =>
                    mstForwarding.DeleteFlg == 0
                    && (!string.IsNullOrEmpty(inputForwardingNo) 
                    && mstForwarding.ForwardingNo ==  inputForwardingNo))
                .ToListAsync();
        }
        
        public async ValueTask<MstForwarding?> FetchOneByForwardingNoAsync(string forwardingNo)
        {
            return await _context.MstForwardings
               .AsNoTracking()
               .SingleOrDefaultAsync(x =>
                   x.DeleteFlg == 0
                   && x.ForwardingNo == forwardingNo);
        }
        
    }
}
