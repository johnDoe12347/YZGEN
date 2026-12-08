using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS005
{
    public partial class MS005 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS005;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLinesQueryService MsmShippingLinesQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalsQueryService MsmTerminalsQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionsQueryService MstPermissionsQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionsQueryService MstInspectionsQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultsQueryService YotWorkResultsQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS005> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int? PortScheduleId { get; set; }

        private string _userName = "";
        private string _operatorCd;
        private string _blNoBackColor = "";
        private string _blNo;

        private bool _showsLoadingIcon = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        private MsmOperator _msmOperator = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmTerminal> _msmTerminals = new();
        private List<MstPortschedule> _portSchedules = new();
        private List<MstContainer> _containers = new();
        private List<MstBl> _bls = new();
        private List<MstPermission> _permissions = new();
        private List<YotWorkResult> _workResultsIO = new();
        private List<YotWorkResult> _workResultsVI = new();
        private List<YotWorkResult> _yotWorkResults = new();
        private List<MstInspection> _inspections = new();

        private MsmVessel? _selectedVessel = new();
        private MstPortschedule? _selectedPortSchedule = new();

        private List<FGProgressShipping> _progressShippings = new();
        private List<FGProgressShipping> _selectedProgressShippings = new();
        private List<FGProgressBl> _progressBls = new();
        private List<FGProgressBl> _selectedProgressBls = new();
        private List<FGProgressContainer> _progressContainers = new();
        private List<FGProgressContainer> _selectedProgressContainers = new();
        private List<string> _blIdList = new List<string>();

        private bool _isSearchProcess = false;

        private User _user = new();
        private const string COLORCODE_LIGHTGREY = "#D3D3D3";
        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await InitializeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLinesQueryService.FetchAllAsync();
            _msmTerminals = await MsmTerminalsQueryService.FetchAllAsync();
            _portSchedules = await CreatePortSchedulesAsync();

            var portScheduleId = PortScheduleId is null ? 0 : (int)PortScheduleId;
            _selectedPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portScheduleId, _operatorCd);
            if (_selectedPortSchedule == null)
            {
                _selectedPortSchedule = new MstPortschedule();
            }
            if (PortScheduleId.HasValue && PortScheduleId.Value > 0)
            {
                //入港予定選択
                selectPortSchedule(PortScheduleId.Value, _operatorCd);
            }
            else
            {
                _selectedPortSchedule = new MstPortschedule();
            }
        }

        /// <summary>
        /// 本船選択
        /// </summary>
        public async void VesselSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChange));
            try
            {
                if (e == null || e.Value == null) return;
                int portScheduleId;
                if (!int.TryParse(e.Value.ToString(), out portScheduleId)) return;

                //入港予定選択
                selectPortSchedule(portScheduleId, _operatorCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChange));
        }

        private async void selectPortSchedule(int portScheduleId, string operatorCd)
        {
            _selectedPortSchedule = _portSchedules.Find(x => x.PortScheduleId == portScheduleId);
            if (_selectedPortSchedule == null)
            {
                _selectedPortSchedule = new();
                _selectedVessel = new();
                _bls.Clear();
                _containers.Clear();
                return;
            }

            _progressShippings.Clear();
            _progressBls.Clear();
            _progressContainers.Clear();

            _selectedVessel = _msmVessels.FindByVesselCd(_selectedPortSchedule.VesselCd);
            _bls = await MstBlQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portScheduleId, _operatorCd);
            _containers = await MstContainerQueryService.FetchImportContainerAsync(portScheduleId, _operatorCd);
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);

            _blIdList = await MstBlQueryService.FetchBlIdListByPortScheduleIdAndOperatorCdAsync(_selectedPortSchedule.PortScheduleId, _operatorCd);

            //手動で再描画
            this.StateHasChanged();
        }

        /// <summary>
        /// 更新ボタン
        /// </summary>
        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;
                ShowLoadingIcon();
                _isSearchProcess = true;

                if (string.IsNullOrEmpty(_selectedPortSchedule?.VesselCd) && string.IsNullOrWhiteSpace(_blNo))
                {
                    //エラーメッセージ表示
                    ShowErrorMessageBox(ErrorMessage._portScheduleSelectionRequired);
                    return;
                }

                await loadFlexGridProgressShipping();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private async ValueTask loadFlexGridProgressShipping()
        {
            Logger.WriteMethodStarted(_userName, nameof(loadFlexGridProgressShipping));
            try
            {
                if (_selectedPortSchedule == null) return;

                _progressShippings.Clear();
                _progressBls.Clear();
                _progressContainers.Clear();

                _yotWorkResults = await YotWorkResultQueryService.FetchByOperationEqualCdAsync();

                var blId = 0;

                if (!string.IsNullOrWhiteSpace(_blNo))
                {
                    _bls = await MstBlQueryService.FetchMstBlListByBlNoAndOperatorCdAsync(_blNo, _operatorCd);
                    var mstBl = _bls.FindByBlNoAndOperatorCd(_blNo, _operatorCd);
                    blId = mstBl.BlId;
                    _selectedPortSchedule = _portSchedules.Find(x => x.PortScheduleId == mstBl.PortScheduleId);
                    _selectedVessel = _msmVessels.FindByVesselCd(_selectedPortSchedule.VesselCd);
                }
                else if (_selectedPortSchedule.PortScheduleId != 0)
                {
                    _bls = await MstBlQueryService.FetchByPortScheduleIdAndOperatorCdAsync(_selectedPortSchedule.PortScheduleId, _operatorCd);
                }

                if (_bls == null || _bls.Count == 0)
                {
                    //エラーメッセージ表示
                    ShowErrorMessageBox(ErrorMessage._searchBlNotFound);
                    return;
                }

                var shippingCdList = _bls.FindShippingCdList();

                _containers = await MstContainerQueryService.FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(_selectedPortSchedule.PortScheduleId, _operatorCd, blId);
                _permissions = await MstPermissionsQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);
                _inspections = await MstInspectionsQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);
                _workResultsIO = await YotWorkResultsQueryService.FetchByContainerNosAsync(_containers.ConvertAll(c => c.ContainerInfoId.ToString()).ToList(), "IO", "3");
                _workResultsVI = await YotWorkResultsQueryService.FetchByContainerNosAsync(_containers.ConvertAll(c => c.ContainerInfoId.ToString()).ToList(), "VI", "3");

                foreach (var shippingCd in shippingCdList)
                {
                    var fgProgressShipping = new FGProgressShipping(shippingCd, _bls, _containers, _permissions, _workResultsIO, _workResultsVI, _msmTerminals);
                    _progressShippings.Add(fgProgressShipping);
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(loadFlexGridProgressShipping));
        }

        private void FGProgressShipping_RowClick(DataGridRowClickEventArgs<FGProgressShipping> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressShipping_RowClick));
            try
            {
                FGProgressShipping previousItem = _selectedProgressShippings.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressShippings.Clear();
                    _progressBls.Clear();
                    _progressContainers.Clear();
                }
                else
                {
                    _selectedProgressShippings.Clear();
                    _progressBls.Clear();
                    _progressContainers.Clear();
                    _selectedProgressShippings.Add(selectedRow.Item);

                    var blList = _bls.FindBlListByShippingCd(selectedRow.Item.ShippingCd);

                    foreach (var bl in blList)
                    {
                        var fgProgressBl = new FGProgressBl(bl, _containers, _permissions, _workResultsIO, _workResultsVI, _msmTerminals);
                        _progressBls.Add(fgProgressBl);
                    }

                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressShipping_RowClick));
        }

        private void FGProgressBL_RowClick(DataGridRowClickEventArgs<FGProgressBl> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressBL_RowClick));
            try
            {
                FGProgressBl previousItem = _selectedProgressBls.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressBls.Clear();
                    _progressContainers.Clear();
                }
                else
                {
                    _selectedProgressBls.Clear();
                    _progressContainers.Clear();
                    _selectedProgressBls.Add(selectedRow.Item);

                    foreach (var c in selectedRow.Item.Bl.Containers.FindAll(c => c.ShippingCd == selectedRow.Item.ShippingCd))
                    {
                        var per = _permissions.FindAll(p => p.ContainerInfoId == c.ContainerInfoId).ToList();
                        var ins = _inspections.FindAll(p => p.ContainerInfoId == c.ContainerInfoId).ToList();
                        var yot = _yotWorkResults.FindAll(p => p.ContainerInfoId == c.ContainerInfoId).ToList();
                        var p = new FGProgressContainer(c, per, ins, yot);
                        _progressContainers.Add(p);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressBL_RowClick));
        }

        private void FGProgressContainer_RowClick(DataGridRowClickEventArgs<FGProgressContainer> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressContainer_RowClick));
            try
            {
                FGProgressContainer previousItem = _selectedProgressContainers.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressContainers.Clear();
                }
                else
                {
                    _selectedProgressContainers.Clear();
                    _selectedProgressContainers.Add(selectedRow.Item);
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressContainer_RowClick));
        }
        private int Full20()
        {
            return _containers.TotalFull20SizeContainer();
        }
        private int Empty20()
        {
            return _containers.TotalEmpty20SizeContainer();
        }
        private int Full40()
        {
            return _containers.TotalFull40SizeContainer();
        }
        private int Empty40()
        {
            return _containers.TotalEmpty40SizeContainer();
        }
        private int FullTTL()
        {
            return _containers.TotalFullContainer();
        }
        private int EmptyTTL()
        {
            return _containers.TotalEmptyContainer();
        }
        private int GTTL()
        {
            return _containers.Count();
        }

        private int TSTTL()
        {
            return _containers.TotalTranshipContainer();
        }

        private void ShowErrorMessageBox(string message)
        {
            _errorMessages.Clear();
            _errorMessages.Add(message);
            _showsErrorMessageModal = true;

        }

        private void CloseModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages = new();
            _showsErrorMessageModal = false;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string GetSelectedShippingRowStyle(FGProgressShipping shippingData, int rowIndex)
        {
            return _selectedProgressShippings.Contains(shippingData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedBlRowStyle(FGProgressBl blData, int rowIndex)
        {
            return _selectedProgressBls.Contains(blData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerRowStyle(FGProgressContainer containerData, int rowIndex)
        {
            return _selectedProgressContainers.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private Func<FGProgressShipping, string> _disableShippingCellStyleFunc => x =>
        {
            var textColor = DefaultColor.TextColor;
            var backColor = COLORCODE_LIGHTGREY;
            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<FGProgressBl, string> _disableBlCellStyleFunc => x =>
        {
            var textColor = DefaultColor.TextColor;
            var backColor = COLORCODE_LIGHTGREY;
            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<FGProgressContainer, string> _disableContainerCellStyleFunc => x =>
        {
            var textColor = DefaultColor.TextColor;
            var backColor = COLORCODE_LIGHTGREY;
            return $"color: {textColor}; background-color: {backColor};";
        };

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchIncompleteImportAsync(_operatorCd);
            portSchedules = portSchedules.FindByEtaFrontRear3MonthsBetween();

            portSchedules = portSchedules
                .OrderBy(p => p.VesselCd)
                .ThenBy(b => b.ImpVoyageNo)
                .ToList();

            return portSchedules;
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(EnterKey_OnKeyUpAsync));

            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ShowLoadingIcon();

                _blNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_blNo))
                {
                    _blNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._blNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await loadFlexGridProgressShipping();
                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(EnterKey_OnKeyUpAsync));
        }
    }
}
