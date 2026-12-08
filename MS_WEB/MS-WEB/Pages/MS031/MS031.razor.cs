using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS031
{
    public partial class MS031 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS031;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS031> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public string RequestContainerNo { get; set; }

        private List<MsmContainer> _msmContainerList = new();
        private List<ContainerInfoForGridView> _containerInfoList = new();
        private List<ContainerInfoForGridView> _selectedContainerInfoList = new();
        private List<string> _errorMessageList = new();

        private ContainerInfoForSearch _containerInfoForSearch = new();
        private MstContainer _mstContainer = new();
        private MsmVessel _msmVessel = new();
        private MstPortschedule _mstPortSchedule = new();
        private MsmShippingLine _msmShippingLine = new();
        private User _user = new();

        private bool _isSearchBtnDisabled = false;
        private string _userName = "";
        private string _operatorCd;
        private string _containerNoBackColor = DefaultColor.BackColor;
        private bool _showsLoadingIcon = false;
        private bool _showsReprintModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                ShowLoadingIcon();
                _isSearchBtnDisabled = true;

                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadContainerListDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask LoadContainerListDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadContainerListDataAsync));
            try
            {
                _msmContainerList = await MsmContainerQueryService.FetchAllContainerAsync();

                await LoadCurrentMasterDataAsync();
                await DisplayContainerInfoForGridViewData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadContainerListDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                MsmContainer msmContainer = new();
                CtstWorkResult ctstWorkResult = new();
                _containerNoBackColor = DefaultColor.BackColor;
                RequestContainerNo = RequestContainerNo.ToUpper();

                msmContainer = _msmContainerList.FindByContainerNo(RequestContainerNo);
                _mstContainer = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAsync(RequestContainerNo, _operatorCd);

                if (_mstContainer is not null)
                {
                    _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstContainer.VesselCd);
                    _mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(_mstContainer.PortScheduleId));
                    _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstContainer.ShippingCd);
                    ctstWorkResult = await CtstWorkResultQueryService.FetchByContainerNoAndSizAndTypeAsync(_mstContainer);
                    var containerLocation = await ToscsvYardmapQueryService.FindByContainerNo(_mstContainer.ContainerNo.Trim());

                    switch (_mstContainer.ContainerSize)
                    {
                        case "20":
                            _containerNoBackColor = DefaultColor.ContainerSize20BackColor;
                            break;

                        case "40":
                            _containerNoBackColor = DefaultColor.ContainerSize40BackColor;
                            break;

                        default:
                            _containerNoBackColor = DefaultColor.BackColor;
                            break;
                    }

                    if (_msmVessel == null)
                        _msmVessel = new MsmVessel();

                    if (_mstPortSchedule == null)
                        _mstPortSchedule = new MstPortschedule();

                    if (_msmShippingLine == null)
                        _msmShippingLine = new MsmShippingLine();

                    _containerInfoForSearch = new ContainerInfoForSearch(_mstContainer, msmContainer, _msmVessel, _mstPortSchedule, _msmShippingLine, ctstWorkResult, containerLocation);
                }
                else
                {
                    _msmVessel = new MsmVessel();
                    _mstPortSchedule = new MstPortschedule();
                    _msmShippingLine = new MsmShippingLine();
                    ctstWorkResult = new CtstWorkResult();

                    _containerInfoForSearch = new ContainerInfoForSearch();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        public async Task ContainerNo_OnblurAsync(FocusEventArgs args)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await LoadCurrentMasterDataAsync();
                _containerInfoList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerInfoForGridViewData()
        {
            Logger.WriteMethodStarted(_userName, nameof(DisplayContainerInfoForGridViewData));
            try
            {
                List<CtstWorkResult> _ctstWorkResults = new();
                _ctstWorkResults = await CtstWorkResultQueryService.FetchByContainerNoAsync(_mstContainer.ContainerNo);

                if (!_ctstWorkResults.Any())
                {
                    _errorMessageList.Add(ErrorMessage._searchContainerInfoHistNotFound);
                    return;
                }

                foreach (var ctstWorkResult in _ctstWorkResults)
                {
                    MstContainer? mstContainer = new();
                    MsmVessel msmVessel = new();
                    MstPortschedule mstPortSchedule = new();
                    MsmShippingLine msmShippingline = new();
                    MstBl mstBl = new();
                    MstBooking mstBooking = new();
                    MstForwarding mstForwarding = new();
                    MsmCommon msmCommon = new();
                    MsmOperator msmOperator = new();

                    var voyageNo = string.IsNullOrWhiteSpace(ctstWorkResult.DsVoyageNo) ? ctstWorkResult.LdVoyageNo : ctstWorkResult.DsVoyageNo;

                    if (!string.IsNullOrWhiteSpace(ctstWorkResult.DsVoyageNo))
                    {
                        mstContainer = await MstContainerQueryService.FetctBlContainerByContainerNoAndVesselCdAndVoyageAsync(ctstWorkResult.ContainerNo, ctstWorkResult.VesselId, voyageNo);
                        mstBl = mstContainer?.Bls.FirstOrDefault() ?? new();
                    }
                    else if (!string.IsNullOrWhiteSpace(ctstWorkResult.LdVoyageNo))
                    {
                        if (ctstWorkResult.AlterBookingId is int bookingId)
                        {
                            var containers = await MstContainerQueryService.FetchByBookingIdAsync(bookingId);
                            mstContainer = containers
                                .FirstOrDefault();
                        }
                        else
                        {
                            mstContainer = await MstContainerQueryService.FetctBlContainerByContainerNoAndVesselCdAndVoyageAsync(ctstWorkResult.ContainerNo, ctstWorkResult.VesselId, voyageNo);
                        }

                        mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(mstContainer?.BookingId ?? 0);
                    }
                    else
                    {
                        mstContainer = await MstContainerQueryService.FetctBlContainerByContainerNoAndVesselCdAndVoyageAsync(ctstWorkResult.ContainerNo, ctstWorkResult.VesselId, voyageNo);
                        mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAsync(mstContainer?.ForwardingId ?? 0);
                    }

                    msmCommon = await MsmCommonQueryService.FetchWorkContentsAsync(ctstWorkResult.OperationkindCd);
                    msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(mstContainer?.OperatorCd);
                    msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(ctstWorkResult.VesselId ?? "");
                    mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer?.PortScheduleId));
                    msmShippingline = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer?.ShippingCd);

                    if (mstBl == null)
                        mstBl = new MstBl();

                    if (mstBooking == null)
                        mstBooking = new MstBooking();

                    if (mstForwarding == null)
                        mstForwarding = new MstForwarding();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    if (mstPortSchedule == null)
                        mstPortSchedule = new MstPortschedule();

                    if (msmShippingline == null)
                        msmShippingline = new MsmShippingLine();

                    if (msmOperator == null)
                        msmOperator = new MsmOperator();

                    _containerInfoList.Add(new ContainerInfoForGridView(mstContainer, ctstWorkResult, mstBl, mstBooking, mstForwarding, msmVessel,
                        msmCommon, mstPortSchedule, msmShippingline, msmOperator));
                }

                if (_errorMessageList.Any()) return;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(DisplayContainerInfoForGridViewData));
        }

        private async Task ContainerInfoForGridViewButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfoForGridViewButton_OnClickAsync));
            try
            {
                if (_isSearchBtnDisabled) return;

                ValidateContainerNo();
                if (_errorMessageList.Any()) return;

                ShowLoadingIcon();
                _isSearchBtnDisabled = true;
                _containerInfoList.Clear();

                await DisplayContainerInfoForGridViewData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfoForGridViewButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _isSearchBtnDisabled = false;
                });

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                _isSearchBtnDisabled = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private string GetSelectedContainerInfoForGridViewRowStyle(ContainerInfoForGridView containerInfoForGrid, int rowIndex)
        {
            if (_selectedContainerInfoList.Contains(containerInfoForGrid))
            {
                containerInfoForGrid.BackColorShippingLine = ListStyle.Row.Selected;
                containerInfoForGrid.BackColor = ListStyle.Row.Selected;
                containerInfoForGrid.BackColorImp = ListStyle.Row.Selected;
                containerInfoForGrid.BackColorExp = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                containerInfoForGrid.BackColorShippingLine = _msmShippingLine.BackColor;
                containerInfoForGrid.BackColor = _msmVessel.BackColor;
                containerInfoForGrid.BackColorImp = _mstPortSchedule.BackColorImp;
                containerInfoForGrid.BackColorExp = _mstPortSchedule.BackColorExp;

                return "";
            }
        }

        private void ContainerInfoForGridView_RowClick(DataGridRowClickEventArgs<ContainerInfoForGridView> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfoForGridView_RowClick));
            try
            {
                ContainerInfoForGridView previousItem = _selectedContainerInfoList.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedContainerInfoList = new();
                }
                else
                {
                    _selectedContainerInfoList.Clear();
                    _selectedContainerInfoList.Add(selectedRow.Item);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfoForGridView_RowClick));
        }

        private Func<ContainerInfoForGridView, string> _shippingCdColorCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShippingLine) ? DefaultColor.TextColor : x.TextColorShippingLine;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShippingLine) ? DefaultColor.BackColor : x.BackColorShippingLine;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<ContainerInfoForGridView, string> _vesselCdColorCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<ContainerInfoForGridView, string> _dsVoyageNoColorCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorImp) ? DefaultColor.TextColor : x.TextColorImp;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorImp) ? DefaultColor.BackColor : x.BackColorImp;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<ContainerInfoForGridView, string> _ldVoyageNoColorCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorExp) ? DefaultColor.TextColor : x.TextColorExp;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorExp) ? DefaultColor.BackColor : x.BackColorExp;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private void ValidateContainerNo()
        {
            _containerNoBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(RequestContainerNo))
            {
                _containerNoBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「コンテナNo.」を入力してください。");
                return;
            }

            if (_mstContainer is null)
                _errorMessageList.Add(ErrorMessage._searchContainerNotFound);
        }

        private async Task EirRePrintBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsReprintModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                RequestContainerNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
