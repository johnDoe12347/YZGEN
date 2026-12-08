using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS021
{
    public partial class MS021 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS021;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS021> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public MstPortschedule SelectedPortschedule { get; set; } = new();



        private User _user = new();
        private string _operatorCd;
        private string _permitDtTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsExportPermitSettingModal = false;
        private List<MstContainer> _mstContainerList = new();
        private List<PermissionDataForGridView> _editedPermissionDataList = new();
        private List<PermissionDataForGridView> _selectedPermissionDataList = new();
        private List<string> _errorMessageList = new();

        private MstPortschedule? _mstPortschedule = new();
        private MsmVessel _msmVessel = new();
        private PermissionDataForGridView _editedPermissionData = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask LoadDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(LoadDataAsync));
            try
            {
                if (PortScheduleId <= 0)
                    throw new InvalidOperationException();

                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _user.OperatorCode.Value);

                if (_mstPortschedule is null)
                    throw new InvalidOperationException();

                _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstPortschedule.VesselCd);
                await LoadPermissionDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(LoadDataAsync));
        }

        private async ValueTask LoadPermissionDataAsync()
        {
            _mstContainerList = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(PortScheduleId, _user.OperatorCode.Value);
            _mstContainerList = _mstContainerList.FindBookingContainerList();

            var mstBooking = new MstBooking();
            var mstPermission = new MstPermission();

            foreach (var mstContainer in _mstContainerList)
            {
                mstBooking = await MstBookingQueryService.FetchByPortscheduleIdAndOperatorCdAndBookingIdAsync(PortScheduleId, _user.OperatorCode.Value, mstContainer.BookingId ?? 0);

                if (mstBooking != null)
                {
                    mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAndPortscheduleIdAsync(mstContainer.ContainerInfoId, PortScheduleId);

                    _editedPermissionDataList.Add(new PermissionDataForGridView(mstContainer, mstBooking, mstPermission, _user.Name));
                }
            }
        }

        private async Task SetExportPermitButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(SetExportPermitButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (IsSelectingPermissions())
                        _selectedPermissionDataList.ForEach(x => x.IsExportPermit = true);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(SetExportPermitButton_OnClickAsync));
        }

        private async Task UnsetExportPermitButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(UnsetExportPermitButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (IsSelectingPermissions())
                        _selectedPermissionDataList.ForEach(x => x.IsExportPermit = false);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(UnsetExportPermitButton_OnClickAsync));
        }

        private async Task Row_OnClickAsync(List<PermissionDataForGridView> selectedItemListChanged)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(Row_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _selectedPermissionDataList = selectedItemListChanged;

                    if (IsSelectingOnePermission())
                        _editedPermissionData = _selectedPermissionDataList.First().Clone();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(Row_OnClickAsync));
        }

        private async Task SaveVanButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(SaveVanButton_OnClickAsync));
            try
            {
                await ValidateVanAsync();

                if (_errorMessageList.Any())
                    return;

                var permissionDataToUpdate = _editedPermissionDataList
                        .FirstOrDefault(x => x.ContainerNo == _editedPermissionData.ContainerNo);

                if (permissionDataToUpdate != null)
                {
                    permissionDataToUpdate.VanNumber = _editedPermissionData.VanNumber;
                    permissionDataToUpdate.VanWeight = _editedPermissionData.VanWeight;
                    permissionDataToUpdate.VanVolume = _editedPermissionData.VanVolume;
                    permissionDataToUpdate.IsExportPermit = true;
                    permissionDataToUpdate.PermitDt = _editedPermissionData.PermitDt;
                    _editedPermissionData.IsRecordEdited = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(SaveVanButton_OnClickAsync));
        }

        private async Task RemoveVanButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(RemoveVanButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    var permissionDataToUpdate = _editedPermissionDataList
                        .FirstOrDefault(x => x.ContainerNo == _editedPermissionData.ContainerNo);

                    if (permissionDataToUpdate != null)
                    {
                        permissionDataToUpdate.VanNumber = null;
                        permissionDataToUpdate.VanWeight = null;
                        permissionDataToUpdate.VanVolume = null;
                        permissionDataToUpdate.PermitDt = null;
                    }

                    _editedPermissionData.VanNumber = null;
                    _editedPermissionData.VanWeight = null;
                    _editedPermissionData.VanVolume = null;
                    
                    _permitDtTextColor = DefaultColor.DateEmptyTextColor;
                    _editedPermissionData.PermitDt = null;

                    _editedPermissionData.IsRecordEdited = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(RemoveVanButton_OnClickAsync));
        }

        private async Task SaveAclButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(SaveAclButton_OnClickAsync));
            try
            {
                await ValidateAclAsync();

                if (_errorMessageList.Any())
                    return;

                var permissionDataToUpdate = _editedPermissionDataList
                        .FirstOrDefault(x => x.ContainerNo == _editedPermissionData.ContainerNo);

                if (permissionDataToUpdate != null)
                {
                    permissionDataToUpdate.AclNumber = _editedPermissionData.AclNumber;
                    permissionDataToUpdate.AclWeight = _editedPermissionData.AclWeight;
                    permissionDataToUpdate.AclVolume = _editedPermissionData.AclVolume;
                    _editedPermissionData.IsRecordEdited = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(SaveAclButton_OnClickAsync));
        }

        private async Task RemoveAclButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(RemoveAclButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    var permissionDataToUpdate = _editedPermissionDataList
                        .FirstOrDefault(x => x.ContainerNo == _editedPermissionData.ContainerNo);

                    if (permissionDataToUpdate != null)
                    {
                        permissionDataToUpdate.AclNumber = null;
                        permissionDataToUpdate.AclWeight = null;
                        permissionDataToUpdate.AclVolume = null;
                    }

                    _editedPermissionData.AclNumber = null;
                    _editedPermissionData.AclWeight = null;
                    _editedPermissionData.AclVolume = null;
                    _editedPermissionData.IsRecordEdited = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(RemoveAclButton_OnClickAsync));
        }

        private async ValueTask ValidateVanAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ValidateVanAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetVanInputErrors();

                    if (!IsSelectingPermissions())
                        _errorMessageList.Add("コンテナを選択してください。");

                    if (!_editedPermissionData.VanNumber.MatchesVanNumberLength())
                    {
                        _editedPermissionData.VanNumberBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN数量」は0以上999999999以下の整数(半角)で入力してください。");
                    }

                    if (!_editedPermissionData.VanWeight.MatchesVanWeightLength())
                    {
                        _editedPermissionData.VanWeightBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN容積」は0.001以上999999.999以下の数値(半角、小数点以下第3位まで)で入力してください。");
                    }

                    if (!_editedPermissionData.VanWeight.MatchesVanVolumeLength())
                    {
                        _editedPermissionData.VanVolumeBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN重量」は0.001以上999999.999以下の数値(半角、小数点以下第3位まで)で入力してください。");
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ValidateVanAsync));
        }

        private void ResetVanInputErrors()
        {
            _editedPermissionData.VanNumberBackColor = DefaultColor.BackColor;
            _editedPermissionData.VanWeightBackColor = DefaultColor.BackColor;
            _editedPermissionData.VanVolumeBackColor = DefaultColor.BackColor;
        }

        private async ValueTask ValidateAclAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ValidateAclAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetAclInputErrors();

                    if (!IsSelectingPermissions())
                        _errorMessageList.Add("コンテナを選択してください。");

                    if (!_editedPermissionData.AclNumber.MatchesAclNumberLength())
                    {
                        _editedPermissionData.AclNumberBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL数量」は0以上999999999以下の整数(半角)で入力してください。");
                    }

                    if (!_editedPermissionData.AclWeight.MatchesAclWeightLength())
                    {
                        _editedPermissionData.AclWeightBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL容積」は0.001以上999999.999以下の数値(半角、小数点以下第3位まで)で入力してください。");
                    }

                    if (!_editedPermissionData.AclWeight.MatchesAclVolumeLength())
                    {
                        _editedPermissionData.AclVolumeBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL重量」は0.001以上999999.999以下の数値(半角、小数点以下第3位まで)で入力してください。");
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ValidateAclAsync));
        }

        private void ResetAclInputErrors()
        {
            _editedPermissionData.AclNumberBackColor = DefaultColor.BackColor;
            _editedPermissionData.AclWeightBackColor = DefaultColor.BackColor;
            _editedPermissionData.AclVolumeBackColor = DefaultColor.BackColor;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(SaveButton_OnClickAsync));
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
            Logger.WriteMethodFinished(_user.Name, nameof(SaveButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(YesButton_OnClickAsync));
            try
            {
                if (_editedPermissionData.IsRecordEdited == false)
                {
                    _errorMessageList.Add("編集された情報がないため、保存できません。");
                    return;
                }

                var mstPermissionList = _editedPermissionDataList
                    .Select(x => x.ConvertToMstPermission())
                    .ToList();

                await MstPermissionCommandService.SaveAsync(mstPermissionList);

                await ReloadDisplayDataAsync();

                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task CloseSaveModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CloseSaveModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(CloseSaveModalButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();

                if (_editedPermissionData.ContainerNo == null)
                {
                    _errorMessageList.Add("「コンテナNo.」が選択されていません。");
                }

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ValidateAsync));
        }

        private bool IsSelectingPermissions()
        {
            return _selectedPermissionDataList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOnePermission()
        {
            return _selectedPermissionDataList?.Count(x => x is not null) == 1;
        }

        private async ValueTask ReloadDisplayDataAsync()
        {
            _editedPermissionDataList = new();
            _editedPermissionData = new();
            await LoadDataAsync();
            StateHasChanged();
        }

        private async Task PermitDt_OnChangeAsync(ChangeEventArgs e)
        {
            _permitDtTextColor = DefaultColor.DateEmptyTextColor;
            _editedPermissionData.PermitDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedPermissionData.PermitDt = Convert.ToDateTime(e.Value);
            _permitDtTextColor = DefaultColor.TextColor;
        }
    }
}
