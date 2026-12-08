using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MudBlazor;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS133
{
    public partial class MS133Import : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS133;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkCreateTransactionService GateOutWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS133Import> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private string _operatorCd;
        private User _user = new();

        private string _inputBlNo = "";
        private string _errorTitle = "";

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _isSearchProcess = false;
        private List<string> _errorMessages = new();

        private MstPortschedule _portSchedule = new();
        private MsmOperator _msmOperator = new();
        private MsmShippingLine _msmShippingLine = new();
        private MsmVessel _msmVessel = new();
        private MstBl _mstBl = new();
        private MstContainer _mstContainer = new();

        private List<ContainerDataForGridView> _containerDataForGridViewsList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();

        private ContainerDataForGridView _selectedContainerRecord = null;
        private MstContainer _selectedContainer = new();
        private MstPermission _selectedPermission = new();
        private string _inputImportBlNoBackColor;
        private string _inputImportCarrierJpBackColor;
        private string _inputImportUserNmBackColor;
        private string _inputImportRemarksBackColor;
        private string _inputImportTransportationDestinationBackColor;

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
            await LoadCurrentMasterDataAsync();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
                _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async ValueTask LoadFlexGridContainer(int blId)
        {
            _containerDataForGridViewsList.Clear();
    
            var mstContainers = _mstBl.Containers.FindByImportInYardCode();
            var mstPermissions = await MstPermissionQueryService.FetchByBlIdAsync(blId);

            foreach (var container in mstContainers)
            {
                ContainerDataForGridView containerDataForView = new ContainerDataForGridView();
                containerDataForView.ContainerInfoId = container.ContainerInfoId;
                containerDataForView.ContainerNo = container.ContainerNo;
                containerDataForView.ContainerSize = container.ContainerSize;
                containerDataForView.ContainerType = container.ContainerType;
                containerDataForView.ContainerHeight = container.ContainerHeight;
                containerDataForView.BlDivision = container.BlDivision.GetValueOrDefault() == 1;

                foreach (var permission in mstPermissions)
                {
                    if (containerDataForView.ContainerInfoId == permission.ContainerInfoId)
                    {
                        containerDataForView.PermitId = permission.PermitId;
                        containerDataForView.GateOutWhetherFlg = permission.GateOutWhetherFlg.GetValueOrDefault() == 1;
                        break;
                    }
                }
                _containerDataForGridViewsList.Add(containerDataForView);
            }
            return;
        }

        public async Task ClearBlButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearBlButton_OnClickAsync));
            try
            {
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
            _inputBlNo = "";
        }

        private void ClearBasicInfoArea()
        {
            _mstBl = new();
            _portSchedule = new();
            _msmOperator = new();
            _msmShippingLine = new();
            _msmVessel = new();

            _containerDataForGridViewsList.Clear();
            _selectedContainerRecord = null;
        }

        private void ClearContainerDetailArea()
        {
            _selectedContainer = new();
            _selectedPermission = new();
        }

        public async Task InquireButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireButton_OnClickAsync));

            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                _inputImportBlNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputBlNo)) return;

                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _mstBl = await MstBlQueryService.FetchByBlNoAndOperatorCdAsync(_inputBlNo, _operatorCd);

                if (_mstBl == null)
                {
                    _errorMessages.Add("データが見つかりません。");
                    _showsErrorMessageModal = true;
                    _mstBl = new();
                    return;
                }

                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(_mstBl.PortScheduleId ?? 0, _operatorCd);
                _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
                _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstBl.ShippingCd);
                _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstBl.VesselCd);

                await LoadFlexGridContainer(_mstBl.BlId);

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

        public async Task SelectContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectContainerButton_OnClickAsync));

            try
            {
                if (_selectedContainerRecord is null)
                {
                    _errorMessages.Add("コンテナ番号が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                ClearContainerDetailArea();

                _selectedContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(_selectedContainerRecord.ContainerInfoId);
                _selectedPermission = await MstPermissionQueryService.FetchByPermitIdAsync(_selectedContainerRecord.PermitId);

                if (_selectedPermission is null)
                    _selectedPermission = new();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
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
                _errorMessages = await GateOutWorkCreateTransactionService.CreateGateOutWorkAsync(_selectedContainer, _userName);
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
                });
                _errorMessages.Clear();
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

            if (!_inputBlNo.MatchesBlNoFormat())
            {
                _inputImportBlNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("データが見つかりません。");
            }

            if (!_selectedContainer.Remarks.MatchesRemarksFormat())
            {
                _inputImportRemarksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「Remarks」は100文字以下で入力してください。");
            }

            //運送業者、条件・50文字以下
            if (!_selectedContainer.CarrierJp.MatchesCarrierJpFormat())
            {
                _inputImportCarrierJpBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「運送業者」は50文字以下で入力してください。");
            }

            //運送先、条件・50文字以下
            if (!_selectedContainer.TransportationDestination.MatchesTransportationDestinationFormat())
            {
                _inputImportTransportationDestinationBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「運送先」は50文字以下で入力してください。");
            }


            //担当者、条件・16文字以下
            if (!_userName.MatchesLastUpdatedByCdFormat())
            {
                _inputImportUserNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「担当者」は16文字以下で入力してください。");
            }
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputImportBlNoBackColor = DefaultColor.BackColor;
                _inputImportCarrierJpBackColor = DefaultColor.BackColor;
                _inputImportUserNmBackColor = DefaultColor.BackColor;
                _inputImportRemarksBackColor = DefaultColor.BackColor;
                _inputImportTransportationDestinationBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }

        private string GetSelectedRowStyle(ContainerDataForGridView selectedContainer, int rowIndex)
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
    }
}