using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Pages.MS028
{
    public partial class MS028 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS028;
        public FunctionCode FunctionCode => FunctionCode.Ms;
        [Inject]
        public IJSRuntime JSRuntime { get; set; } = null!;
        [Inject]
        public IMsmBerthsQueryService BerthsQueryService { get; set; } = null!;
        [Inject]
        public IMsmBitsQueryService BitsQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService VesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService OperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmGantryCraneQueryService GantryCranesQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;

        private List<MsmBerth> _berths = new();
        private List<MsmBit> _bits = new();
        private List<MsmGantryCrane> _gantryCranes = new();
        private List<MsmOperator> _operators = new();
        private int _displayDays = 7;
        private DateTime _searchDate = DateTime.Today;
        private DateTime _searchedDate = DateTime.Today;
        private List<PortSchedule> _portSchedules = new();

        private PortSchedule? _selectedPortSchedule;

        private bool _showsEditModal = false;
        private int _selectedPortScheduleId = 0;

        protected override async Task OnInitializedAsync()
        {
            await InitializeAsync();
        }

        private async ValueTask InitializeAsync()
        {
            await LoadMasterDataAsync();
            await LoadPortSchedulesAsync();
        }

        private async ValueTask LoadMasterDataAsync()
        {
            _berths = await BerthsQueryService.FetchAllAsync();
            _bits = await BitsQueryService.FetchAllAsync();
            _operators = await OperatorQueryService.FetchAllAsync();

            var gantryCranes = await GantryCranesQueryService.FetchAllAsync();
            _gantryCranes = gantryCranes
                .OrderBy(x => x.DisplayOrder)
                .ToList();
        }

        private async Task LoadPortSchedulesAsync()
        {
            var portschedules = await MstPortscheduleQueryService.GetPortschedulesAsync(null, _searchedDate, "OPE");
            portschedules = portschedules
                 .Where(x => _searchedDate.AddDays(-3) <= x.Eta && x.Eta <= _searchedDate.AddDays(7))
                 .OrderBy(x => x.Eta)
                 .ToList();
            var vessels = await VesselQueryService.FetchAllAsync();

            _portSchedules = portschedules
                .Select(portschedule =>
                {
                    var scheduleVessel = vessels.SingleOrDefault(vessel => vessel.VesselCd == portschedule.VesselCd);
                    var scheduleOperator = _operators.SingleOrDefault(ope => ope.OperatorCd == portschedule.OperatorCd);
                    return new PortSchedule(portschedule, scheduleVessel, scheduleOperator);
                })
                .ToList();
        }

        private async Task SearchButton_OnClickAsync()
        {
            _searchedDate = _searchDate;
            await LoadPortSchedulesAsync();
        }

        private void Plus1WeekButton_OnClick()
        {
            _searchDate = _searchDate.AddDays(7);
        }

        private void Minus1WeekButton_OnClick()
        {
            _searchDate = _searchDate.AddDays(-7);
        }

        private async Task PrintButton_OnClickAsync()
        {
            await JSRuntime.InvokeVoidAsync("openPrintPreview");
        }

        private async Task OnAfterAdjustedAsync()
        {
            await LoadPortSchedulesAsync();
        }

        private Task OnPortScheduleSelectedAsync(PortSchedule schedule)
        {
            _selectedPortSchedule = schedule;
            return Task.CompletedTask;
        }

        private Task ShowEditPortschedule(PortSchedule schedule)
        {
            _selectedPortScheduleId = schedule != null ? schedule.Id : 0;
            _showsEditModal = true;
            return Task.CompletedTask;
        }

        private async ValueTask CloseCreateModal()
        {
            _showsEditModal = false;
            await LoadPortSchedulesAsync();
        }
    }
}
