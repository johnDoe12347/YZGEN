using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS008
{
    public partial class MS008 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS008;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS008> Logger { get; set; } = null!;
        [Parameter]
        public int BlId { get; set; } = 0;
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MstBl> _mstBls = new();
        private List<MstContainer> _mstContainers = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstBl _selectedBl = new();
        private MstContainer? _selectedContainer;
        private MsmVessel _msmVessel = new();
        private MstPortschedule _mstPortSchedule = new();
        private MsmShippingLine _msmShippingLine = new();
        private ImporPermission _editImporPermission = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _doIdBackColor = DefaultColor.BackColor;
        private string _icPermissionNoBackColor = DefaultColor.BackColor;
        private string _icPermissionDateBackColor = DefaultColor.BackColor;
        private string _oltPermissionNoBackColor = DefaultColor.BackColor;
        private string _oltPermissionDateBackColor = DefaultColor.BackColor;
        private string _oltPeriodFromBackColor = DefaultColor.BackColor;
        private string _oltPeriodToBackColor = DefaultColor.BackColor;
        private string _oltCombinedPermissionNoBackColor = DefaultColor.BackColor;
        private string _oltCombinedPermissionDateBackColor = DefaultColor.BackColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BlSelectBox_OnChangeAsync));

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlSelectBox_OnChangeAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task BlSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BlSelectBox_OnChangeAsync));

            try
            {
                if (e == null) return;

                _selectedContainer = null;

                BlId = int.TryParse(e.Value?.ToString(), out var blId) ? blId : 0;
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlSelectBox_OnChangeAsync));
        }

        private void ContainerSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerSelectBox_OnChange));

            try
            {
                if (e == null) return;
                _selectedContainer = _mstContainers.SingleOrDefault(mstContainer => mstContainer.ContainerNo == e.Value.ToString());
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContainerSelectBox_OnChange));
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));

            try
            {
                if (_isSearchProcess) return;
                ShowLoadingIcon();
                _isSearchProcess = true;

                if (!HasSelectedContainer())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    throw new InvalidOperationException();
                }

                await SearchImporPermissionAsync();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (DataNotFoundException ex)
            {
                ShowExpectedErrorMessageModal(ex);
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

        public void DoStateRadioButton_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(_userName, nameof(DoStateRadioButton_OnChange));

            try
            {
                _editImporPermission.DoStateFlg = int.Parse((string)args.Value);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(DoStateRadioButton_OnChange));
        }

        public void ImportTypeRadioButton_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(_userName, nameof(ImportTypeRadioButton_OnChange));

            try
            {
                _editImporPermission.IcoltDiv = int.Parse((string)args.Value);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ImportTypeRadioButton_OnChange));
        }

        private void SaveButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClick));

            try
            {
                ValidateImporPermission();
                _showsConfirmationModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClick));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                if (HasSelectedContainer())
                {
                    var permissionToSave = _editImporPermission.ConvertToMstPermission();
                    await RegisterImporPermissionAsync(permissionToSave);
                }
                else
                {
                    //コンテナ未選択の場合、選択中のB/Lに紐づくコンテナ全て登録
                    await RegisterImporPermissionsAsync();
                }

                await ReloadImporPermissionAsync();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (DataNotFoundException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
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
                    _showsSavedMessageModal = false;
                    _showsErrorMessageModal = false;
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

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _showsErrorMessageModal = false;
                    _isSearchProcess = false;
                    _errorMessages.Clear();
                });
                await OnSaved!.InvokeAsync(BlId);
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            if (BlId <= 0)
                return;

            _editImporPermission.DoStateFlg = 2;
            _editImporPermission.IcoltDiv = 0;

            _mstContainers.Clear();
            _selectedBl = await MstBlQueryService.FetchByBlIdAsync(BlId);
            _mstContainers = _selectedBl.Containers;
            _mstBls = await MstBlQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)_selectedBl.PortScheduleId, _operatorCd);
            _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_selectedBl.VesselCd);
            _mstPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)_selectedBl.PortScheduleId, _operatorCd);
            _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_selectedBl.ShippingCd);
        }

        private bool HasSelectedContainer()
        {
            return _selectedContainer != null;
        }

        private async ValueTask SearchImporPermissionAsync()
        {
            var targetPermission = await MstPermissionQueryService.FetchPermissionAsync(_selectedBl, _selectedContainer);
            _editImporPermission = new ImporPermission(_selectedBl, _selectedContainer, targetPermission);

            if (targetPermission is null)
            {
                _editImporPermission.DoStateFlg = 2;
                _editImporPermission.IcoltDiv = 0;
                _errorMessages.Add(ErrorMessage._searchPermissionNotFound);
                throw new DataNotFoundException();
            }
        }

        private async ValueTask ReloadImporPermissionAsync()
        {
            if (_selectedContainer is null) return;
            await SearchImporPermissionAsync();
        }

        private void ValidateImporPermission()
        {
            ResetInputItemBackColor();

            if (_editImporPermission.DoStateFlg is null)
                _errorMessages.Add("「D/O」を選択してください。");

            if (_editImporPermission.IsDoLess() && !_editImporPermission.DoId.MatchesPermissionDoIdFormat())
            {
                _doIdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ID」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)10文字以下で入力してください。");
            }


            if (_editImporPermission.IcoltDiv is null)
                _errorMessages.Add("輸入パターンを「I/C」「輸入OLT」「指定票」より選択してください。");

            //I/C☑の場合
            if (_editImporPermission.IsImportForConsumption())
                ValidateImportForConsumption();

            //輸入OLT☑の場合
            if (_editImporPermission.IsOverLandTransport())
                ValidateOverLandTransport();

            //指定票☑の場合
            if (_editImporPermission.IsInspectionOrder())
                ValidateInspectionOrder();

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void ValidateImportForConsumption()
        {
            if (!_editImporPermission.IcPermissionNo.MatchesIcoltPermissionNoFormat())
            {
                _icPermissionNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("I/C「許可番号」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
            }

            if (_editImporPermission.IcPermissionDate is null)
            {
                _icPermissionDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("I/C「許可日」を選択してください。");
            }
        }

        private void ValidateOverLandTransport()
        {
            if (!_editImporPermission.OltPermissionNo.MatchesIcoltPermissionNoFormat())
            {
                _oltPermissionNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("輸入OLT「承認番号」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
            }

            if (_editImporPermission.OltPermissionDate is null)
            {
                _oltPermissionDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("輸入OLT「承認日」を選択してください。");
            }

            if (_editImporPermission.OltPeriodFrom is null)
            {
                _oltPeriodFromBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("輸入OLT「OLT期間(From)」を選択してください。");
            }

            if (_editImporPermission.OltPeriodTo is null)
            {
                _oltPeriodToBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("輸入OLT「OLT期間(To)」を選択してください。");
            }
        }

        private void ValidateInspectionOrder()
        {
            if (!_editImporPermission.OltCombinedPermissionNo.MatchesOltCombinedPermissionNoFormat())
            {
                _oltCombinedPermissionNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("指定票「申告番号」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
            }

            if (_editImporPermission.OltCombinedPermissionDate is null)
            {
                _oltCombinedPermissionDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("指定票「検査日」を選択してください。");
            }
        }

        private void ResetInputItemBackColor()
        {
            _doIdBackColor = DefaultColor.BackColor;
            _icPermissionNoBackColor = DefaultColor.BackColor;
            _icPermissionDateBackColor = DefaultColor.BackColor;
            _oltPermissionNoBackColor = DefaultColor.BackColor;
            _oltPermissionDateBackColor = DefaultColor.BackColor;
            _oltPeriodFromBackColor = DefaultColor.BackColor;
            _oltPeriodToBackColor = DefaultColor.BackColor;
            _oltCombinedPermissionNoBackColor = DefaultColor.BackColor;
            _oltCombinedPermissionDateBackColor = DefaultColor.BackColor;
        }

        private async ValueTask RegisterImporPermissionsAsync()
        {
            if (!_mstContainers.Any())
            {
                _errorMessages.Add("選択中のB/Lに紐づくコンテナがないため、許可情報が登録できませんでした。");
                throw new DataNotFoundException();
            }

            foreach (var container in _mstContainers)
            {
                var targetPermission = await MstPermissionQueryService.FetchPermissionAsync(_selectedBl, container);
                var imporPermission = new ImporPermission(_selectedBl, container, targetPermission);
                imporPermission.UpdateImporPermission(_editImporPermission);
                var permissionToSave = imporPermission.ConvertToMstPermission();
                await RegisterImporPermissionAsync(permissionToSave);
            }
        }

        private async ValueTask RegisterImporPermissionAsync(MstPermission permission)
        {
            var importNo = 1;
            permission.ImpOrExp = importNo;
            permission.GateOutWhetherFlg = (permission.DoStateFlg != 2) ? 1 : null;
            permission.DoPermitFlg = (permission.DoStateFlg != 2) ? 1 : null;
            permission.IcoltPermitFlg = (permission.IcoltPermissionNo is not null) || (permission.OltCombinedPermissionNo is not null) ? 1 : null;
            permission.LastUpdatedByCd = _userName;

            await MstPermissionCommandService.SaveImporPermissionAsync(permission);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

    }
}
