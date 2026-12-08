using MS_WEB.Data;

namespace MS_WEB.Pages.MS019
{
    public class ContainerChanges
    {
        public int? bookingId { get; set; }
        public string _operatorCd { get; set; }
        public List<ContainerDetail> _containerDetailsList { get; set; }
        public List<MsmCommon> _containerHeights { get; set; }
        public List<MsmCommon> _containerWeights { get; set; }
        public MsmShippingLine _selectedShippingLine { get; set; }
        public string _selectValueFreightformCd { get; set; }
        public List<MsmTerminal> _msmTerminals { get; set; }
        public MsmOperator _msmOperator { get; set; }
        public MsmVessel _selectedVessel { get; set; }
        public string _editValueVoyageNo { get; set; }
        public MstPortschedule _mstPortschedule { get; set; } = new();
        public MsmHsItem _selectedHsItem { get; set; } = new();
        public string _selectValuePackageCd { get; set; } = "";
        public string _editValueBookingNo { get; set; } = "";
        public int? _selectVentOpenRate { get; set; }
        public decimal? _selectGrossWeight { get; set; }
        public string? _selectAmountOfVentilation { get; set; }
    }
}
