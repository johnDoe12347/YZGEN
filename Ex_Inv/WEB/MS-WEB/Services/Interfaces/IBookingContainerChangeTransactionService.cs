using MS_WEB.Data;
using MS_WEB.Pages.MS024;

namespace MS_WEB.Services.Interfaces
{
    public interface IBookingContainerChangeTransactionService
    {
        public ValueTask UpdateBookingContainerChangeAsync(List<MstContainer> containerInfoList, BookingContainerForView exportContainerBefore, 
            BookingContainerForView exportContainerAfter, string operatorCd, int createCyoAndCya);
    }
}
