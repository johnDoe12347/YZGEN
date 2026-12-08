using MS_WEB.Data;
using MS_WEB.Pages.MS001;

namespace MS_WEB.Services.Interfaces
{
    public interface IDcl02TransactionService
    {
        public ValueTask SaveDcl02Async(MstNaccsDcl02 naccsDcl02, MstContainer mstContainer);
    }
}
