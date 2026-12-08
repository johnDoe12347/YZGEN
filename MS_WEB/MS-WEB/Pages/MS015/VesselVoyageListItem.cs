using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS015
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
            CyOpenDate = portschedule.CyOpenDate;
            CyCutDate = portschedule.CyCutDate;
            Eta = portschedule.Eta;
            Etd = portschedule.Etd;
            Remarks = portschedule.Remarks;
            FinishedFlg = portschedule.FinishedFlg;
            ShippingCd = portschedule.ShippingCd;
        }

        internal string VesselNmJpn => _vessel?.VesselNmJpn ?? string.Empty;
        internal List<MstContainer> Containers => _containers ?? new();
        internal int Full20 => _containers is null ? 0 : _containers.TotalFull20SizeContainer();
        internal int Empty20 => _containers is null ? 0 : _containers.TotalEmpty20SizeContainer();
        internal int Full40Height86 => _containers is null ? 0 : _containers.TotalFull40Size86HeightContainer();
        internal int Empty40Height86 => _containers is null ? 0 : _containers.TotalEmpty40Size86HeightContainer();
        internal int Full40Height96 => _containers is null ? 0 : _containers.TotalFull40Size96HeightContainer();
        internal int Empty40Height96 => _containers is null ? 0 : _containers.TotalEmpty40Size96HeightContainer();
        internal int FullTotal => _containers is null ? 0 : _containers.TotalFullContainer();
        internal int EmptyTotal => _containers is null ? 0 : _containers.TotalEmptyContainer();
        public int GTotal => _containers is null ? 0 : _containers.Count();
    }
}
