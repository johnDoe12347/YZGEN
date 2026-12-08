using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmOperatorCommandService
    {
        public ValueTask SaveAsync(MsmOperator msmoperator, string userName);
        public ValueTask DeleteAsync(List<MsmOperator> operatorList);


    }
}
