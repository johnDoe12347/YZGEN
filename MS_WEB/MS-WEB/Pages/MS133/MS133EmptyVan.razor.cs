using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MudBlazor;

namespace MS_WEB.Pages.MS133
{
    public partial class MS133EmptyVan : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS133;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS133EmptyVan> Logger { get; set; } = null!;

        [Inject]
        public IGateOutWorkCreateTransactionService GateOutWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private string _operatorCd;
        private string _inputBookingNoBackColor;
        private string _inputRemarksBackColor;
        private string _inputCarrierJpForeColor;
        private string _inputUserNameBackColor;
        private string _outputCommodityNmJpn;
        private string _outputPackageCd;

        private User _user = new();

        private string _inputBookingNo = "";

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _isSearchProcess = false;
        private List<string> _errorMessages = new();

        private MstPortschedule _portSchedule = new();
        private MsmShippingLine _msmShippingLine = new();
        private MsmVessel _msmVessel = new();
        private MstBooking _mstBooking = new();
        private MsmCommon _msmCommon = new();
        private MstContainer _selectedContainer = new();
        private ContainerDataForGridView _selectedContainerRecord = null;
        private ContainerYardDataForGridView _selectedContainerYardRecord = null;

        private List<ContainerDataForGridView> _containerDataForGridViewsList = new();
        private List<ContainerYardDataForGridView> _containerYardDataForGridViewsList = new();

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask PrepareContainerDataForGridView(List<MstContainer> containers)
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareContainerDataForGridView));
            try
            {
                var terminals = await MsmTerminalQueryService.FetchAllAsync();

                foreach (var container in containers.FindAll(x => (InventoryStatus.IsEmptyInYard(x.InventoryStatus) || x.InventoryStatus == InventoryStatus.ExportSchedule.Code || x.InventoryStatus == InventoryStatus.ExportEmptyGateOut.Code)))
                {
                    ContainerDataForGridView containerDataForView = new ContainerDataForGridView();
                    containerDataForView.ContainerInfoId = container.ContainerInfoId;
                    containerDataForView.ContainerNo = container.ContainerNo;
                    containerDataForView.ContainerSize = container.ContainerSize;
                    containerDataForView.ContainerType = container.ContainerType;
                    containerDataForView.ContainerHeight = container.ContainerHeight;
                    containerDataForView.AsDryFlg = container.AsDryFlg.GetValueOrDefault() == 1;
                    containerDataForView.Precool = container.Precool.GetValueOrDefault() == 1;
                    containerDataForView.DangerFlg = container.DangerFlg.GetValueOrDefault() == 1;
                    containerDataForView.OverSizeFlg = container.OverSizeFlg.GetValueOrDefault() == 1;
                    //containerDataForView.VanFlg = container.VanFlg;
                    containerDataForView.CountContainer = "";
                    containerDataForView.CountContainerRemaining = "";
                    containerDataForView.TransportationDestination = container.TransportationDestination;
                    containerDataForView.Remarks = container.Remarks;

                    foreach (var terminal in terminals)
                    {
                        if (terminal.TerminalCd == container.ReturnPlaceCd)
                        {
                            containerDataForView.LdCy = terminal.TerminalNmJpn;
                            break;
                        }
                    }
                    _containerDataForGridViewsList.Add(containerDataForView);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareContainerDataForGridView));
        }

        public async Task ClearBlButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearBlButton_OnClickAsync));
            try
            {
                ResetInputError();
                ClearSearchArea();
                ClearBasicInfoArea();
                ClearContainerDetailArea();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearBlButton_OnClickAsync));
        }

        private void ClearSearchArea()
        {
            _inputBookingNo = "";
        }

        private void ClearBasicInfoArea()
        {
            _mstBooking = new();
            _portSchedule = new();
            _msmShippingLine = new();
            _msmVessel = new();

            _containerDataForGridViewsList.Clear();
            _selectedContainerRecord = new();

            _containerYardDataForGridViewsList.Clear();
            _selectedContainerYardRecord = new();
        }

        private void ClearContainerDetailArea()
        {
            _selectedContainer = new();
            _outputCommodityNmJpn = "";
            _outputPackageCd = "";
        }

        public async Task InquireButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireButton_OnClickAsync));

            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ResetInputError();

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    _inputBookingNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _mstBooking = await MstBookingQueryService.FetchByBookingNoAndOperatorCdAsync(_inputBookingNo, _operatorCd);

                if (_mstBooking == null)
                {
                    _errorMessages.Add("データが見つかりません。");
                    _showsErrorMessageModal = true;
                    _mstBooking = new();
                    return;
                }

                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(_mstBooking.PortScheduleId ?? 0, _operatorCd);
                _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstBooking.ShippingCd);
                _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstBooking.VesselCd);

                await LoadFlexGridContainer(_mstBooking.BookingId);

                if (_errorMessages.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireButton_OnClickAsync));
        }

        private async Task LoadFlexGridContainer(int bookingId)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridContainer));
            try
            {
                _containerDataForGridViewsList.Clear();
                var containers = await MstContainerQueryService.FetchByBookingIdAsync(bookingId);

                await PrepareContainerDataForGridView(containers);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridContainer));
        }

        public async Task SelectContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectContainerButton_OnClickAsync));
            try
            {
                _containerYardDataForGridViewsList.Clear();
                _selectedContainerYardRecord = new();
                ClearContainerDetailArea();

                if (!IsSelectingContainer())
                {
                    _errorMessages.Add("コンテナ番号が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                    return;
                }

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(_selectedContainerRecord.ContainerInfoId);

                if(mstContainer is null)
                {
                    _errorMessages.Add("データを取得できませんでした。");
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                    return;
                }

                if (!string.IsNullOrWhiteSpace(mstContainer.ContainerNo) &&
                    (mstContainer.InventoryStatus == InventoryStatus.ExportSchedule.Code || mstContainer.InventoryStatus == InventoryStatus.ExportEmptyGateOut.Code))
                {
                    var yotYard = await YotYardQueryService.FetchByContainerNoAndStackStatusAsync(mstContainer.ContainerNo);

                    if (yotYard == null)
                    {
                        _errorMessages.Add("データを取得できませんでした。");
                        _showsErrorMessageModal = true;
                        Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                        return;
                    }

                    _containerYardDataForGridViewsList.Add(new ContainerYardDataForGridView(mstContainer, yotYard));
                }
                else
                {
                    var containers = await MstContainerQueryService.FetchByContainerListSizeAndTypeAndInventoryStatusAsync(mstContainer.ContainerSize, mstContainer.ContainerType);

                    foreach (var container in containers)
                    {
                        var yotYard = await YotYardQueryService.FetchByContainerInfoIdAndStackStatusAsync(container.ContainerInfoId);

                        if (yotYard == null)
                        {
                            continue;
                        }

                        _containerYardDataForGridViewsList.Add(new ContainerYardDataForGridView(container, yotYard));
                    }

                    if (_containerYardDataForGridViewsList.Count == 0)
                    {
                        _errorMessages.Add("データを取得できませんでした。");
                        _showsErrorMessageModal = true;
                        Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                        return;
                    }
                }

                _msmCommon = await MsmCommonQueryService.FetchPackageCdsAsync(_mstBooking.PackageCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
        }

        public async Task SelectContainerYardButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectContainerYardButton_OnClickAsync));
            try
            {
                if (!IsSelectingContainerYard())
                {
                    _errorMessages.Add("コンテナ番号が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(SelectContainerYardButton_OnClickAsync));
                    return;
                }

                _selectedContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(_selectedContainerYardRecord.ContainerInfoId);
                
                _outputCommodityNmJpn = _mstBooking.CommodityNmJpn;
                _outputPackageCd = _msmCommon != null ? _msmCommon.Value1 : "";
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectContainerYardButton_OnClickAsync));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));

            try
            {
                _errorMessages.Clear();
                await ValidateAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(_selectedContainerRecord.ContainerInfoId);
                _errorMessages = await GateOutWorkCreateTransactionService.CreateEmptyVanWorkAsync(mstContainer, _selectedContainer, _mstBooking, _userName);
                _showsConfirmationModal = false;

                if (_errorMessages.Any())
                {
                    // 失敗メッセージを表示
                    _showsErrorMessageModal = true;
                }
                else
                {
                    //入力内容をクリアする
                    ClearSearchArea();
                    ClearBasicInfoArea();
                    ClearContainerDetailArea();

                    _showsSavedMessageModal = true;
                }

            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                    _isSearchProcess = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessages.Clear();
            ResetInputError();

            if (!_selectedContainer.Remarks.MatchesRemarksFormat())
            {
                _inputRemarksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「Remarks」は100文字以下で入力してください。");
            }

            //運送業者、条件・50文字以下
            if (!_selectedContainer.CarrierJp.MatchesCarrierJpFormat())
            {
                _inputCarrierJpForeColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「運送業者」は50文字以下で入力してください。");
            }

            //担当者、条件・16文字以下
            if (!_userName.MatchesLastUpdatedByCdFormat())
            {
                _inputUserNameBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「担当者」は16文字以下で入力してください。");
            }
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputBookingNoBackColor = DefaultColor.BackColor;
                _inputRemarksBackColor = DefaultColor.BackColor;
                _inputCarrierJpForeColor = DefaultColor.BackColor;
                _inputUserNameBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }

        private bool IsSelectingContainer()
        {
            return _selectedContainerRecord != null;
        }

        private bool IsSelectingContainerYard()
        {
            return _selectedContainerYardRecord != null;
        }

        private string GetSelectedContainerInfoRowStyle(ContainerDataForGridView selectedContainer, int rowIndex)
        {
            return _selectedContainerRecord == selectedContainer ? ListStyle.Row.Selected : "";
        }

        private void ContainerInfo_RowClick(DataGridRowClickEventArgs<ContainerDataForGridView> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfo_RowClick));
            try
            {
                if (selectRow.Item != null && _selectedContainerRecord == selectRow.Item)
                    _selectedContainerRecord = null;
                else
                    _selectedContainerRecord = selectRow.Item;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfo_RowClick));
        }

        private string GetSelectedContainerYardRowStyle(ContainerYardDataForGridView selectedContainer, int rowIndex)
        {
            return _selectedContainerYardRecord == selectedContainer ? ListStyle.Row.Selected : "";
        }

        private void ContainerYardRowOnClick(DataGridRowClickEventArgs<ContainerYardDataForGridView> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerYardRowOnClick));
            try
            {
                if (selectRow.Item != null && _selectedContainerYardRecord == selectRow.Item)
                    _selectedContainerYardRecord = null;
                else
                    _selectedContainerYardRecord = selectRow.Item;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerYardRowOnClick));
        }
    }
}