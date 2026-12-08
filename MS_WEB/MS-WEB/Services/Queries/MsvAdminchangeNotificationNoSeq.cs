using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsvAdminchangeNotificationNoSeq : IMsvAdminchangeNotificationNoSeq
    {
        private readonly AomiMsContext _context;

        public MsvAdminchangeNotificationNoSeq(AomiMsContext context)
        {
            _context = context;
        }

        public async ValueTask<long> GetSequenceAsync()
        {
            //var ret = await _context.MsvAdminchangeNotificationNoSeqs.FirstOrDefaultAsync();
            return 0;
        }

    }
}
