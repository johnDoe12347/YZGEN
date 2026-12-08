namespace MS_WEB.Services.Interfaces
{
    public interface IBlCombineTransactionService
    {
        public ValueTask SaveAsync(int originalBlId, List<int> blIdListToCombine, string operatorCd);
    }
}
