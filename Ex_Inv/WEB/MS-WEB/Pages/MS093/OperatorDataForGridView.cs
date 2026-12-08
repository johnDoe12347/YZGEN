using MS_WEB.Data;

namespace MS_WEB.Pages.MS093
{
    public class OperatorDataForGridView
    {
        public OperatorDataForGridView(MsmOperator msmOperator)
        {
            OperatorCd = msmOperator.OperatorCd;
            OperatorNmEng = msmOperator.OperatorNmEng;
            OperatorNmJpn = msmOperator.OperatorNmJpn;
            OperatorRnEng = msmOperator.OperatorRnEng;
            Address = msmOperator.Address;

        }

        public OperatorDataForGridView() { }

        public string OperatorCd { get; set; } = null!;
        public string? OperatorNmEng { get; set; }
        public string? OperatorNmJpn { get; set; }
        public string? OperatorRnEng { get; set; }
        public string? Address { get; set; }

        public OperatorDataForGridView Clone()
        {
            return new OperatorDataForGridView
            {
                OperatorCd = this.OperatorCd,
                OperatorNmEng = this.OperatorNmEng,
                OperatorNmJpn = this.OperatorNmJpn,
                OperatorRnEng = this.OperatorRnEng,
                Address = this.Address,

            };
        }

        public MsmOperator ConvertToMsmOperator()
        {
            return new MsmOperator
            {
                OperatorCd = this.OperatorCd,
                OperatorNmEng = this.OperatorNmEng,
                OperatorNmJpn = this.OperatorNmJpn,
                OperatorRnEng = this.OperatorRnEng,
                Address = this.Address,

            };
        }
    }
}