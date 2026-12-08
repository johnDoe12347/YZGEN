using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS133
{
    public partial class MS133Forwarding : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS133;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkCreateTransactionService GateOutWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS133Forwarding> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ForwardingContainerInfo> _forwardingContainerInfoList = new();
        private List<string> _errorMessageList = new();

        private ForwardingContainerInfo _selectedforwardingContainer = null;
        private ForwardingDataForGridView _forwardingContainer = new();
        private User _user = new();

        private string _userName = "";
        private string _inputForwardingNo = "";
        private string _inputForwardingNoBackColor;
        private string _carrierJpBackColor;
        private string _userNmBackColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isSearchProcess = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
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
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async Task ClearForwardingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearForwardingButton_OnClickAsync));
            try
            {
                ClearSearchArea();
                ClearContainerDetailArea();
                ClearBasicInfoArea();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearForwardingButton_OnClickAsync));
        }

        private void ClearSearchArea()
        {
            _inputForwardingNo = "";
        }

        private void ClearContainerDetailArea()
        {
            _forwardingContainerInfoList = new();
        }

        private void ClearBasicInfoArea()
        {
            _forwardingContainer = new();
            _selectedforwardingContainer = null;
        }

        private async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ClearContainerDetailArea();
                ClearBasicInfoArea();

                _inputForwardingNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputForwardingNo))
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    _inputForwardingNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                await InquireForwardingContainerAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
        }

        private async ValueTask InquireForwardingContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingContainerAsync));
            try
            {
                var mstForwarding = await MstForwardingQueryService.FetchOneByForwardingNoAsync(_inputForwardingNo);

                if (mstForwarding == null)
                {
                    _errorMessageList.Add("データが見つかりません。(回送番号)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
                    return;
                }

                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstForwarding.ShippingCd);
                var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstForwarding.VesselCd);

                if (msmShippingLine == null)
                    msmShippingLine = new MsmShippingLine();

                if (msmVessel == null)
                    msmVessel = new MsmVessel();

                _forwardingContainer = new ForwardingDataForGridView(mstForwarding, msmShippingLine, msmVessel);

                await CreateForwardingContainerList();
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearContainerDetailArea();
                ClearBasicInfoArea();
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
        }

        private async ValueTask CreateForwardingContainerList()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateForwardingContainerList));
            try
            {
                var _mstContainerList = await MstContainerQueryService.FetchByForwardingIdAndInventoryStatusAndVanFlgAsync(Convert.ToInt32(_forwardingContainer.ForwardingId));

                if (!_mstContainerList.Any())
                {
                    _errorMessageList.Add("データを取得できませんでした。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(CreateForwardingContainerList));
                    return;
                }

                foreach (var mstContaienr in _mstContainerList)
                {
                    var forwardingContainer = new ForwardingContainerInfo(mstContaienr, _forwardingContainer.ForwardingNo);
                    _forwardingContainerInfoList.Add(forwardingContainer);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateForwardingContainerList));
        }

        private async Task SelectContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectContainerButton_OnClickAsync));
            try
            {
                if (!IsSelectingContainer())
                {
                    _errorMessageList.Add("行が選択、または特定されていません。");
                    Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                    return;
                }

                var mstContainer = await MstContainerQueryService.FetchInManagementByContainerInfoIdAsync(_selectedforwardingContainer.ContainerInfoId);

                if (mstContainer == null)
                {
                    _errorMessageList.Add("データが見つかりません。");
                    Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
                    return;
                }

                var yotWorkSchedule = await YotWorkScheduleQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkSchedule?.EirNo);

                _forwardingContainer.ContainerInfoId = mstContainer.ContainerInfoId;
                _forwardingContainer.ContainerNo = mstContainer.ContainerNo;
                _forwardingContainer.ContainerSize = mstContainer.ContainerSize;
                _forwardingContainer.ContainerType = mstContainer.ContainerType;
                _forwardingContainer.ContainerHeight = mstContainer.ContainerHeight;
                _forwardingContainer.GateOutWhetherFlg = mstPermission?.GateOutWhetherFlg;
                _forwardingContainer.WorkIssuedDt = yotWorkSchedule?.WorkIssuedDt?.ToString("yyyy/MM/dd HH:mm") ?? "";
                _forwardingContainer.PlacardNo = yotWorkSchedule?.PlacardNo;
                _forwardingContainer.ContainerRemarks = mstContainer.Remarks;
                _forwardingContainer.CarrierJp = mstContainer.CarrierJp;
                _forwardingContainer.OverTop = mstContainer.OverTop;
                _forwardingContainer.OverWideLeft = mstContainer.OverWideLeft;
                _forwardingContainer.OverWideRight = mstContainer.OverWideRight;
                _forwardingContainer.OverLengthFront = mstContainer.OverLengthFront;
                _forwardingContainer.OverLengthAfter = mstContainer.OverLengthAfter;
                _forwardingContainer.UserNm = yotEir?.UserNm;
                _forwardingContainer.LastUpdatedByCd = _userName;
                _forwardingContainer.LocationTo = yotWorkSchedule?.LocationTo;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
        }

        private bool IsSelectingContainer()
        {
            return _selectedforwardingContainer != null;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                if(_forwardingContainer.ContainerInfoId == 0)
                    _errorMessageList.Add("行が選択、または特定されていません。");

                if (!_forwardingContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _carrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!_forwardingContainer.LastUpdatedByCd.MatchesCommonAlphanumericSpaceFormat(30, true))
                {
                    _userNmBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「担当者」は30文字以下で入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var mstContainer = _forwardingContainer.ConvertToMstContainer();
                mstContainer.LastUpdatedByCd = _userName;

                await GateOutWorkCreateTransactionService.CreateForwardingWorkAsync(mstContainer);

                ClearSearchArea();
                ClearContainerDetailArea();
                ClearBasicInfoArea();

                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsConfirmationModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _isSearchProcess = false;
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private void ResetInputError()
        {
            _inputForwardingNoBackColor = DefaultColor.BackColor;
            _carrierJpBackColor = DefaultColor.BackColor;
            _userNmBackColor = DefaultColor.BackColor;
        }

        private string GetSelectedRowStyle(ForwardingContainerInfo selectedContainer, int rowIndex)
        {
            return _selectedforwardingContainer == selectedContainer ? ListStyle.Row.Selected : "";
        }

        private void ContainerInfo_RowClick(DataGridRowClickEventArgs<ForwardingContainerInfo> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfo_RowClick));
            try
            {
                if (selectRow.Item != null && _selectedforwardingContainer == selectRow.Item)
                    _selectedforwardingContainer = null;
                else
                    _selectedforwardingContainer = selectRow.Item;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfo_RowClick));
        }
    }
}
