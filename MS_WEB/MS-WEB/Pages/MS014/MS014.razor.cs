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

namespace MS_WEB.Pages.MS014
{
    public partial class MS014 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS014;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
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
        public ILogger<MS014> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; } = 0;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<ContainerDataForGridView> _containerDataForGridViewList = new();
        private HashSet<ContainerDataForGridView> _selectedContainerDataForGridViewList = new();
        private List<MstPermission> _permissionList = new();
        private List<MstBooking> _bookingList = new();
        private List<MstContainer> _containerList = new();
        private List<string> _errorMessageList = new();

        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MsmVessel _vessel = new();
        private ContainerDataForGridView _selectContainerDataForGridView = new();
        private MstPermission _permission = new();

        private string _userName = "";
        private string _operatorCd;
        private string _vanCountBackColor = DefaultColor.BackColor;
        private string _vanWeightBackColor = DefaultColor.BackColor;
        private string _vanCapacityBackColor = DefaultColor.BackColor;
        private string _aclCountBackColor = DefaultColor.BackColor;
        private string _aclWeightBackColor = DefaultColor.BackColor;
        private string _aclCapacityBackColor = DefaultColor.BackColor;
        private string _permitDateTextColor = DefaultColor.DateEmptyTextColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _isContainerSelected => _selectedContainerDataForGridViewList.Any();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadDisplayDataAsync()
        {
            if (PortScheduleId > 0)
            {
                _containerList = await MstContainerQueryService.FetchExportVesselAsync(PortScheduleId, _operatorCd);

                var containerInfoIds = _containerList.CreateContainerInfoIdList();
                var bookingIds = _containerList.CreateBookingIdList();
                var portscheduleIds = _containerList.DistinctByPortScheduleId();

                _permissionList = await MstPermissionQueryService.FetchExportPermissionListAsync(containerInfoIds, bookingIds, portscheduleIds);
                _bookingList = await MstBookingQueryService.FetchByBookingIdListAsync(bookingIds);

                _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_portSchedule.VesselCd ?? "");

                await LoadContainerDataAsync();
            }
        }

        private async ValueTask LoadContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerDataForGridViewList.Clear();

                foreach (var container in _containerList)
                {
                    var permission = _permissionList.FetchExportPermissionAsync(container);
                    var booking = _bookingList.FindByBookingId(container.BookingId ?? 0);

                    if (booking == null) continue;

                    var item = new ContainerDataForGridView
                    {
                        PermitId = permission != null ? permission.PermitId : 0,
                        ContainerInfoId = container.ContainerInfoId,
                        ContainerNo = container.ContainerNo,
                        BookingId = booking.BookingId,
                        BookingNo = booking.BookingNo,
                        VanCount = permission?.VanCount != null ? permission.VanCount : 0,
                        AclCount = permission?.AclCount != null ? permission.AclCount : 0,
                        ActualWeight = container?.GrossWeight != null ? container.GrossWeight : 0,
                        VanWeight = permission?.VanWeight != null ? permission?.VanWeight : 0,
                        AclWeight = permission?.AclWeight != null ? permission?.AclWeight : 0,
                        VanCapacity = permission?.VanCapacity != null ? permission?.VanCapacity : 0,
                        AclCapacity = permission?.AclCapacity != null ? permission?.AclCapacity : 0,
                        PermitNo = permission?.PermitNo ?? "",
                        PermitDate = permission?.PermitDate,
                        DisplayPermitDate = permission?.PermitDate.ToString("yyyy/MM/dd") ?? "",
                        UpdateDt = permission?.UpdateDt
                    };
                    _containerDataForGridViewList.Add(item);
                }

                _containerDataForGridViewList = _containerDataForGridViewList
                    .OrderBy(b => b.BookingNo)
                    .ThenBy(b => b.ContainerNo)
                    .ToList();

                var selectData = _containerDataForGridViewList.Find(x => x.ContainerInfoId == _permission.ContainerInfoId);

                if (selectData != null)
                {
                    _selectedContainerDataForGridViewList.Add(selectData);

                    _permission = new MstPermission
                    {
                        ContainerInfoId = selectData.ContainerInfoId,
                        ContainerNo = selectData.ContainerNo,
                        PermitNo = selectData.PermitNo,
                        PermitDate = selectData.PermitDate,
                        VanCount = selectData.VanCount,
                        VanWeight = selectData.VanWeight,
                        VanCapacity = selectData.VanCapacity,
                        AclCount = selectData.AclCount,
                        AclWeight = selectData.AclWeight,
                        AclCapacity = selectData.AclCapacity,
                        UpdateDt = selectData.UpdateDt
                    };
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private string GetSelectedContainerRowStyle(ContainerDataForGridView containerData, int rowIndex)
        {
            return _selectedContainerDataForGridViewList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private async void BookingContainerListItem_RowClickAsync(DataGridRowClickEventArgs<ContainerDataForGridView> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ContainerDataForGridView containerDataForGridView = _selectedContainerDataForGridViewList.FirstOrDefault();

                if (containerDataForGridView is not null && selectedRow.Item.Equals(containerDataForGridView))
                {
                    _selectedContainerDataForGridViewList = new();
                    _selectContainerDataForGridView = new();
                    _permission = new();
                }
                else
                {
                    _permitDateTextColor = DefaultColor.DateEmptyTextColor;
                    _selectedContainerDataForGridViewList.Clear();
                    _selectedContainerDataForGridViewList.Add(selectedRow.Item);
                    await SetPermissionData(selectedRow.Item);

                    if (_permission.PermitDate != null)
                        _permitDateTextColor = DefaultColor.TextColor;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetPermissionData(ContainerDataForGridView item)
        {
            _permission.PortScheduleId = PortScheduleId;
            _permission.ImpOrExp = 2;
            _permission.PermitId = item.PermitId;
            _permission.BookingId = item.BookingId;
            _permission.BookingNo = item.BookingNo;
            _permission.ContainerInfoId = item.ContainerInfoId;
            _permission.ContainerNo = item.ContainerNo;
            _permission.ContainerNo = item.ContainerNo;
            _permission.PermitNo = item.PermitNo;
            _permission.PermitDate = item.PermitDate;
            _permission.VanCapacity = item.VanCapacity;
            _permission.VanCount = item.VanCount;
            _permission.VanWeight = item.VanWeight;
            _permission.AclCapacity = item.AclCapacity;
            _permission.AclCount = item.AclCount;
            _permission.AclWeight = item.AclWeight;
            _permission.LastUpdatedByCd = _userName;
            _permission.UpdateDt = item.UpdateDt;
        }

        private async Task PermitDate_OnChangeAsync(ChangeEventArgs e)
        {
            _permitDateTextColor = DefaultColor.DateEmptyTextColor;
            _permission.PermitDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _permission.PermitDate = Convert.ToDateTime(e.Value);
            _permitDateTextColor = DefaultColor.TextColor;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetInputErrors();

                    if (!_permission.VanCount.MatchesVanNumberLength())
                    {
                        _vanCountBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN数量」は0以上999999999以下の整数で入力してください。");
                    }

                    if (_permission.VanWeight != 0 && !_permission.VanWeight.MatchesVanWeightLength())
                    {
                        _vanWeightBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN重量」は0.001以上999999.999以下の数値で入力してください。");
                    }

                    if (_permission.VanCapacity != 0 && !_permission.VanCapacity.MatchesVanVolumeLength())
                    {
                        _vanCapacityBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「VAN容積」は0.001以上999999.999以下の数値で入力してください。");
                    }

                    if (!_permission.AclCount.MatchesAclNumberLength())
                    {
                        _aclCountBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL数量」は0以上999999999以下の整数で入力してください。");
                    }

                    if (_permission.AclWeight != 0 && !_permission.AclWeight.MatchesAclWeightLength())
                    {
                        _aclWeightBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL重量」は0.001以上999999.999以下の数値で入力してください。");
                    }

                    if (_permission.AclCapacity != 0 && !_permission.AclCapacity.MatchesAclVolumeLength())
                    {
                        _aclCapacityBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「ACL容積」は0.001以上999999.999以下の数値で入力してください。");
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputErrors()
        {
            _vanCountBackColor = DefaultColor.BackColor;
            _vanWeightBackColor = DefaultColor.BackColor;
            _vanCapacityBackColor = DefaultColor.BackColor;
            _aclCountBackColor = DefaultColor.BackColor;
            _aclWeightBackColor = DefaultColor.BackColor;
            _aclCapacityBackColor = DefaultColor.BackColor;
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessageList.Clear();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await MstPermissionCommandService.MS014SaveAsync(_permission);

                _showsSavedMessageModal = true;

                await LoadDisplayDataAsync();
            }
            catch (InvalidOperationException ex)
            {
                _showsAnotherUserErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            _showsAnotherUserErrorMessageModal = false;
            _showsSavedMessageModal = false;
            _showsConfirmationModal = false;
            await LoadDisplayDataAsync();
        }
    }
}
