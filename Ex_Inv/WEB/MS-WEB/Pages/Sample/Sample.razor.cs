using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data;
using Microsoft.JSInterop;
using MS_WEB.Shared.Components.TableComponent;

namespace MS_WEB.Pages.Sample
{
    public partial class Sample : ComponentBase
    {
        [Inject]
        public IPortSchedulesQueryService PortSchedulesQueryService { get; set; } = null!;
        [Inject]
        public ILogger<Sample> Logger { get; set; } = null!;
        [Inject]
        public IJSRuntime JSRuntime { get; set; } = null!;
        [Parameter]
        public int? PortScheduleId { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private bool _userIsAdministrator = false;
        private string _contents = "nothing";
        private MstContainer _inputContainer = new()
        {
            ContainerSize = "20"
        };
        private bool _showsModal = false;
        private List<MstPortschedule> _portschedules = new List<MstPortschedule>();
        private List<MstPortschedule> _selectedPortschedules = new();
        private DateTime _eta = new(2022, 12, 23, 1, 2, 3);

        protected override async Task OnInitializedAsync()
        {
            var tasks = new List<Task>()
            {
                TaskA(),
                TaskB(),
                TaskC()
            };

            await Task.WhenAll(tasks);

            InitializeTableOptions();
        }

        public async Task TaskA()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
        }
        public async Task TaskB()
        {
            _userIsAdministrator = await authenticationStateTask.ConfirmsUserIsAdministratorAsync();
        }
        public async Task TaskC()
        {
            _portschedules = await PortSchedulesQueryService.FetchByEtaAsync(new DateTime(2017, 2, 20, 0, 0, 0));
        }

        public async Task ExecuteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await ExecuteTestTaskAsync();
            }
            catch (InvalidDataException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _contents = "Data is not found";
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ExecuteTestTaskAsync()
        {
            var id = PortScheduleId.GetValueOrDefault();
            var portSchedule = await PortSchedulesQueryService.FetchByIdAsync(id);
            if (portSchedule is null)
                throw new InvalidDataException();

            _contents = $"VESSEL[{portSchedule?.VesselCd}] / IMP[{portSchedule?.ImpVoyageNo}] / EXP[{portSchedule?.ExpVoyageNo}]";
        }

        public async Task OpenModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            await Task.Run(() => _showsModal = true);
            Logger.WriteMethodFinished(_userName);
        }

        public async Task CloseModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            await Task.Run(() => _showsModal = false);
            Logger.WriteMethodFinished(_userName);
        }

        public async Task OpenNewTabButton_OnClick()
        {
            await JSRuntime.OpenSamplePrint();
        }

        private List<CustomColumn<MstPortschedule>> _columns = new();

        private FilterSetting<MstPortschedule> _vesselCodeFilterSetting = new(FilterByVesselCode);
        private FilterSetting<MstPortschedule> _importVoyageNumberFilterSetting = new(FilterByImportVoyageNumber);
        private FilterSetting<MstPortschedule> _exportVoyageNumberFilterSetting = new(FilterByExportVoyageNumber);
        private FilterSetting<MstPortschedule> _etaFilterSetting = new(FilterByEta);
        private FilterSetting<MstPortschedule> _etbFilterSetting = new(FilterByEtb);
        private FilterSetting<MstPortschedule> _etdFilterSetting = new(FilterByEtd);

        private SortSetting<MstPortschedule> _vesselCodeSortSetting = new(Unsort, SortAscendingByVesselCode, SortDescendingByVesselCode);
        private SortSetting<MstPortschedule> _importVoyageNumberSortSetting = new(Unsort, SortAscendingByImportVoyageNumber, SortDescendingByImportVoyageNumber);
        private SortSetting<MstPortschedule> _exportVoyageNumberSortSetting = new(Unsort, SortAscendingByExportVoyageNumber, SortDescendingByExportVoyageNumber);
        private SortSetting<MstPortschedule> _etaSortSetting = new(Unsort, SortAscendingByEta, SortDescendingByEta);
        private SortSetting<MstPortschedule> _etbSortSetting = new(Unsort, SortAscendingByEtb, SortDescendingByEtb);
        private SortSetting<MstPortschedule> _etdSortSetting = new(Unsort, SortAscendingByEtd, SortDescendingByEtd);

        private void InitializeTableOptions()
        {
            _columns.Add(new("本船Code", _vesselCodeFilterSetting, _vesselCodeSortSetting, "min-width: 200px;"));
            _columns.Add(new("輸入VOY", _importVoyageNumberFilterSetting, _importVoyageNumberSortSetting, "min-width: 200px;"));
            _columns.Add(new("輸出VOY", _exportVoyageNumberFilterSetting, _exportVoyageNumberSortSetting, "min-width: 200px;"));
            _columns.Add(new("E.T.A.", _etaFilterSetting, _etaSortSetting, "min-width: 180px;"));
            _columns.Add(new("E.T.B.", _etbFilterSetting, _etbSortSetting, "min-width: 180px;"));
            _columns.Add(new("E.T.D.", _etdFilterSetting, _etdSortSetting, "min-width: 180px;"));
        }

        private static IEnumerable<MstPortschedule> FilterByVesselCode(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.VesselCd?.Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> FilterByImportVoyageNumber(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.ImpVoyageNo?.Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> FilterByExportVoyageNumber(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.ExpVoyageNo?.Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> FilterByEta(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.Eta?.ToString().Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> FilterByEtb(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.Etb?.ToString().Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> FilterByEtd(IEnumerable<MstPortschedule> portschedules, CustomColumn<MstPortschedule> column)
            => portschedules
            .Where(p => p.Etd?.ToString().Contains(column.FilterSetting.SearchString) ?? false);

        private static IEnumerable<MstPortschedule> Unsort(IEnumerable<MstPortschedule> portschedules)
            => portschedules;

        private static IEnumerable<MstPortschedule> SortAscendingByVesselCode(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.VesselCd)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByVesselCode(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.VesselCd)
                .ToList();

        private static IEnumerable<MstPortschedule> SortAscendingByImportVoyageNumber(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.ImpVoyageNo)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByImportVoyageNumber(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.ImpVoyageNo)
                .ToList();

        private static IEnumerable<MstPortschedule> SortAscendingByExportVoyageNumber(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.ExpVoyageNo)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByExportVoyageNumber(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.ExpVoyageNo)
                .ToList();

        private static IEnumerable<MstPortschedule> SortAscendingByEta(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.Eta)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByEta(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.Eta)
                .ToList();

        private static IEnumerable<MstPortschedule> SortAscendingByEtb(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.Etb)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByEtb(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.Etb)
                .ToList();

        private static IEnumerable<MstPortschedule> SortAscendingByEtd(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderBy(p => p.Etd)
                .ToList();

        private static IEnumerable<MstPortschedule> SortDescendingByEtd(IEnumerable<MstPortschedule> portschedules)
            => portschedules
                .OrderByDescending(p => p.Etd)
                .ToList();
    }

    public enum ContainerSize
    {
        Twenty = 20,
        Forty = 40,
    }
}
