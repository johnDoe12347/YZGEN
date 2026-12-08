using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS008
{
    public class SearchSettings
    {
        private IMsmDemurragePriceQueryService _msmDemurragePriceQueryService;

        public List<MsmVessel> _vessels { get; private set; } = new();
        public MstPortschedule Portschedule { get; private set; } = new();
        public string VesselCode { get; set; } = "";
        public string VesselName { get; private set; } = "";
        public string VoyageNumber { get; set; } = "";
        public DateTime? Eta { get; set; }
        public string? BondedAreaCode { get; private set; }
        public string? OperatorName { get; private set; }
        public string ContainerNumber { get; set; } = "";
        public string BlNumber { get; set; } = "";
        public List<MsmDemurragePrice> DemurragePrices { get; private set; } = new();
        public SearchMode SearchMode { get; private set; } = SearchMode.None;

        public SearchSettings() { }

        public SearchSettings(IMsmDemurragePriceQueryService msmDemurragePriceQueryService, MsmOperator msmOperator, List<MsmVessel> vessels)
        {
            _msmDemurragePriceQueryService = msmDemurragePriceQueryService;
            BondedAreaCode = msmOperator.BondedAreaCd;
            OperatorName = msmOperator.OperatorNmJpn;
            _vessels = vessels;
        }

        public async ValueTask UpdateAsync(MstPortschedule portschedule)
        {
            Portschedule = portschedule;
            VesselCode = portschedule.VesselCd ?? "";
            VoyageNumber = portschedule.ImpVoyageNo ?? "";
            Eta = portschedule.Eta;

            var vessel = _vessels.FindByVesselCd(VesselCode);
            VesselName = vessel.VesselNmEng ?? "";

            DemurragePrices = portschedule.RoutesCd != null ? await _msmDemurragePriceQueryService.FetchByRouteCdAsync(portschedule.RoutesCd) : new();
        }

        public bool IsContainerNumberSearchMode() => SearchMode == SearchMode.ContainerNumber;
        public bool IsBlNumberSearchMode() => SearchMode == SearchMode.BlNumber;
        public bool IsBlNumberPrefixSearchMode() => SearchMode == SearchMode.BlNumberPrefix;
        public bool IsLackingVesselVoyage() => string.IsNullOrWhiteSpace(VesselCode) || string.IsNullOrWhiteSpace(VoyageNumber);
        public bool IsChangedVesselVoyage() => VesselCode != Portschedule.VesselCd || VoyageNumber != Portschedule.ImpVoyageNo;
        public void SetContainerNumberSearchMode() => SearchMode = SearchMode.ContainerNumber;
        public void SetBlNumberSearchMode() => SearchMode = SearchMode.BlNumber;
        public void SetBlNumberPrefixSearchMode() => SearchMode = SearchMode.BlNumberPrefix;
    }

    public enum SearchMode
    {
        None,
        ContainerNumber,
        BlNumber,
        BlNumberPrefix,
    }
}
