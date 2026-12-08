using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS016
{
    internal class VesselVoyageListItem : MstPortschedule
    {
        private MstPortschedule _portschedule;
        private MsmVessel _vessel;
        private MsmOperator _msmOperator;
        private List<MstContainer>? _containers;
        private int _transhipContainerCount;

        public VesselVoyageListItem()
        {
            _portschedule = new MstPortschedule();
            _vessel = new MsmVessel();
            _msmOperator = new MsmOperator();
        }

        public VesselVoyageListItem(MstPortschedule portschedule, MsmVessel msmVessel, MsmOperator msmOperator, List<MstContainer>? containers)
        {
            _portschedule = portschedule;
            _vessel = msmVessel;
            _msmOperator = msmOperator;
            _containers = containers.FindExportContainerList();
            _transhipContainerCount = containers.TotalTranshipContainer();

            PortScheduleId = portschedule.PortScheduleId;
            VesselCd = portschedule.VesselCd;
            YardBlockId = portschedule.YardBlockId;
            TextColorExp = portschedule.TextColorExp;
            BackColorExp = portschedule.BackColorExp;
            ExpVoyageNo = portschedule.ExpVoyageNo;
            Eta = portschedule.Eta;
            Etd = portschedule.Etd;
            CyCutDate = portschedule.CyCutDate;
            ShippingCd = portschedule.ShippingCd;
        }

        internal string VesselNmJpn => _vessel?.VesselNmJpn ?? "";
        internal string VesselTextColor => _vessel?.TextColor ?? "";
        internal string VesselBackColor => _vessel?.BackColor ?? "";
        internal List<MstContainer> Containers => _containers ?? new();
        internal int Full20 => _containers is null ? 0 : _containers.TotalFull20SizeContainer();
        internal int Empty20 => _containers is null ? 0 : _containers.TotalEmpty20SizeContainer();
        internal int Full40 => _containers is null ? 0 : _containers.TotalFull40SizeContainer();
        internal int Empty40 => _containers is null ? 0 : _containers.TotalEmpty40SizeContainer();
        internal int FullTotal => _containers is null ? 0 : _containers.TotalFullContainer();
        internal int EmptyTotal => _containers is null ? 0 : _containers.TotalEmptyContainer();
        internal int GTotal => _containers is null ? 0 : _containers.Count();
        internal int TSTTL => _transhipContainerCount;
    }
}
