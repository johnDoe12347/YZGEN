using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Components.TableComponent;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS181
{
    public partial class MS181 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS181;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS181> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }


        private User _user = new();
        private List<MstPortschedule> _portschedules = new();
        private List<MsmVessel> _vessels = new();
        private List<MsmShippingLine> _shippingLines = new();
        private List<MsmPort> _ports = new();
        private SearchSettings _searchSettings = new();
        private string _defaultValue = "選択してください";
        private string _vesselCodeBackColor = DefaultColor.BackColor;
        private string _voyageNoBackColor = DefaultColor.BackColor;
        private string _shippingCodeBackColor = DefaultColor.BackColor;
        private List<ExportContainer> _exportContainers = new();
        private HashSet<ExportContainer> _selectedContainers = new();
        private List<CustomColumn<ExportContainer>> _columns = new();
        private List<YotWorkResult> _selectedYotWorkResults = new();
        private string _inputGroupListNo = "";
        private string _groupListNoBackColor = DefaultColor.BackColor;
        private bool _showsContainerGroupingConfirmationModal = false;
        private bool _showsContainerUnGroupingConfirmationModal = false;
        private bool _showsPermissionRegistrationModal = false;
        private bool _showsContainerWorkEndDateRegistrationModal = false;
        private bool _showsCoarriSendingConfirmationModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();
        private bool _showsLoadingIcon = false;
        private MstPermission _inputPermission = new();
        private DateTime? _inputWorkEndDate = null;

        private string _currentSelectedContainerCountLabel
            => $"選択中：{_selectedContainers.Count}/{_exportContainers.Count}";

        private class FreightFormEnum
        {
            public static FreightForm None => new() { Code = "None", DisplayName = "指定なし" };
            public static FreightForm Full => new() { Code = "F", DisplayName = "F" };
            public static FreightForm Empty => new() { Code = "E", DisplayName = "E" };

            public static IReadOnlyList<FreightForm> AllFreightForms => new List<FreightForm>()
            {
                None,
                Full,
                Empty
            };
        }

        private record FreightForm
        {
            public string Code { get; set; } = "";
            public string DisplayName { get; set; } = "";
        }


        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateSelectItemsAsync();

                if (PortScheduleId > 0)
                    await SetDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void VesselCodeSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                ResetDisplayData();

                _searchSettings.VesselCode = e.Value?.ToString();
                _searchSettings.VoyageNo = _defaultValue;
                _searchSettings.ShippingCode = _defaultValue;

            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                ValidateRequiredItems();
                ShowLoadingIcon();
                await ReloadDisplayDataAsync();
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
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenContainerGroupingConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingMultipleContainer())
                {
                    ValidateContainerGroupListNo();
                    OpenContainerGroupingConfirmationModal();
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenContainerUnGroupingConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingContainer())
                    OpenContainerUnGroupingConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenPermissionNoAndDateRegistrationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingContainer())
                {
                    OpenPermissionNoAndDateRegistrationModal();

                    _inputPermission.LdListNo = _selectedContainers.FirstOrDefault()?.LoadingListPermissionNo;
                    _inputPermission.LdListDate = _selectedContainers.FirstOrDefault()?.LoadingListPermissionDate;
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }

            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenContainerWorkEndDateRegistrationButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingContainer() && WorkResultExists())
                {
                    ConvertExportContainerToYotWorkResult();
                    OpenContainerWorkEndDateRegistrationModal();

                    _inputWorkEndDate = _selectedYotWorkResults.FirstOrDefault()?.WorkEndDt;
                }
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

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenCoarriSendingConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingContainer() && WorkResultExists())
                {
                    ConvertExportContainerToYotWorkResult();
                    OpenCoarriSendingConfirmationModal();
                }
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

            Logger.WriteMethodFinished(_user.Name);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenContainerGroupingConfirmationModal()
        {
            _showsContainerGroupingConfirmationModal = true;
        }

        private void OpenContainerUnGroupingConfirmationModal()
        {
            _showsContainerUnGroupingConfirmationModal = true;
        }

        private void OpenPermissionNoAndDateRegistrationModal()
        {
            _showsPermissionRegistrationModal = true;
        }

        private void OpenContainerWorkEndDateRegistrationModal()
        {
            _showsContainerWorkEndDateRegistrationModal = true;
        }

        private void OpenCoarriSendingConfirmationModal()
        {
            _showsCoarriSendingConfirmationModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async Task CreateSelectItemsAsync()
        {
            _portschedules = await MstPortscheduleQueryService.FetchAllAsync();
            _vessels = await MsmVesselQueryService.FetchAllAsync();
            _shippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _ports = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
        }

        private async ValueTask SetDisplayDataAsync()
        {
            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(PortScheduleId);
            if (portschedule is null) return;

            _searchSettings.VesselCode = portschedule.VesselCd;
            _searchSettings.VoyageNo = portschedule.ExpVoyageNo;
            _searchSettings.ShippingCode = portschedule.ShippingCd;
        }

        private List<string?> SelectVesselCodes(List<MstPortschedule> portschedules)
        {
            return portschedules
                .Where(portschedule => !string.IsNullOrWhiteSpace(portschedule.VesselCd))
                .Select(portschedule => portschedule.VesselCd)
                .Distinct()
                .OrderBy(vesselCode => vesselCode)
                .ToList();
        }

        private List<string?> SelectVoyageNos(List<MstPortschedule> portschedules)
        {
            return portschedules
                .Where(portschedule => !string.IsNullOrWhiteSpace(portschedule.ExpVoyageNo))
                .Where(portschedule => string.IsNullOrWhiteSpace(_searchSettings.VesselCode) || portschedule.VesselCd == _searchSettings.VesselCode)
                .Select(portschedule => portschedule.ExpVoyageNo)
                .Distinct()
                .OrderBy(expVoyageNo => expVoyageNo)
                .ToList();
        }

        private void ValidateRequiredItems()
        {
            ResetSearchSettingsBackColor();

            if (String.IsNullOrWhiteSpace(_searchSettings.VesselCode))
            {
                _vesselCodeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」を入力、もしくは選択してください。");
            }

            if (_searchSettings.VoyageNo is null || _searchSettings.VoyageNo == _defaultValue)
            {
                _voyageNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「輸入VOY」を選択してください。");
            }

            if (_searchSettings.ShippingCode is null || _searchSettings.ShippingCode == _defaultValue)
            {
                _shippingCodeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を選択してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask SearchExportContainerAsync()
        {
            var portschedules = await SearchMstPortschedulesAsync();
            var bookings = await SearchMstBookingsAsync(portschedules);
            var containers = await SearchMstContainersAsync(bookings);
            var exportContainers = await CreateExportContainersAsync(containers);

            _exportContainers = new();
            _exportContainers = exportContainers
              .FilterByContainerStatus(_searchSettings)
              .ToList();

            if (_exportContainers.Count == 0)
            {
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                throw new DataNotFoundException();
            }
        }

        private async Task<List<MstPortschedule>> SearchMstPortschedulesAsync()
        {
            return await MstPortscheduleQueryService.FetchByExportVesselInfoAsync(_searchSettings.VesselCode, _searchSettings.VoyageNo);
        }

        private async Task<List<MstBooking>> SearchMstBookingsAsync(List<MstPortschedule> portschedules)
        {
            List<MstBooking> bookings = new();

            foreach (var portschedule in portschedules)
            {
                var mstBookings = await MstBookingQueryService.FetchByPortScheduleIdAsync(portschedule.PortScheduleId);
                bookings.AddRange(mstBookings);
            }

            return bookings;
        }

        private async Task<List<MstContainer>> SearchMstContainersAsync(List<MstBooking> bookings)
        {
            List<MstContainer> containers = new();

            foreach (var booking in bookings)
            {
                var mstContainers = await MstContainerQueryService.FetchByBookingIdAndShippingCdAndOperatorCdAsync(booking.BookingId, _searchSettings.ShippingCode, _user.OperatorCode.Value);
                containers.AddRange(mstContainers);
            }

            return containers;
        }

        private async Task<List<ExportContainer>> CreateExportContainersAsync(List<MstContainer> containers)
        {
            List<ExportContainer> exportContainers = new();

            foreach (var container in containers)
            {
                var booking = await MstBookingQueryService.FetchOneByIdAsync((int)container.BookingId);
                var permission = await MstPermissionQueryService.FetchExportPermissionAsync(container);
                var yotWorkResult = await YotWorkResultQueryService.FetchLoadingContainerAsync(container);
                var exportContainer = new ExportContainer(container, booking, permission, yotWorkResult, _user.Name);
                exportContainers.Add(exportContainer);
            }

            return exportContainers
                //.OrderBy(exporttContainer => exporttContainer.GroupListNo)
                .OrderBy(x => x.BookingNo).ThenBy(x => x.No)
                .ToList();
        }

        private void ValidateContainerGroupListNo()
        {
            ResetInputItemBackColor();

            if (!_inputGroupListNo.MatchesContainerGroupListNoFormat())
            {
                _groupListNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「List No.」は半角英数字(改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)20文字以下で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private string SetVesselCodeBackColor()
        {
            if (String.IsNullOrWhiteSpace(_searchSettings.VesselCode))
                return $"background-color : {_vesselCodeBackColor}";

            return _vessels.GetSelectedVesselColor(_searchSettings.VesselCode);
        }

        private string SetVoyageNoBackColor()
        {
            if (_searchSettings.VoyageNo is null)
                return $"background-color : {_voyageNoBackColor}";

            if (_searchSettings.VoyageNo == _defaultValue)
                return $"background-color : {_voyageNoBackColor}";

            return $"background-color : {DefaultColor.BackColor}";
        }

        private string SetShippingCodeBackColor()
        {
            if (_searchSettings.ShippingCode is null)
                return $"background-color : {_shippingCodeBackColor}";

            if (_searchSettings.ShippingCode == _defaultValue)
                return $"background-color : {_shippingCodeBackColor}";

            return _shippingLines.CreateBackColorAndTextColorForHtmlStyle(_searchSettings.ShippingCode);

        }

        private void ResetDisplayData()
        {
            _exportContainers = new();
            _selectedContainers = new();
            _inputGroupListNo = "";
        }

        private void ResetSearchSettingsBackColor()
        {
            _vesselCodeBackColor = DefaultColor.BackColor;
            _voyageNoBackColor = DefaultColor.BackColor;
            _shippingCodeBackColor = DefaultColor.BackColor;
        }

        private void ResetInputItemBackColor()
        {
            _groupListNoBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingContainer()
        {
            if (_selectedContainers.Count >= 1)
                return true;

            _errorMessages.Add(ErrorMessage._containerSelectionRequired);
            throw new InvalidOperationException();
        }

        private bool IsSelectingMultipleContainer()
        {
            if (_selectedContainers.Count > 1)
                return true;

            _errorMessages.Add(ErrorMessage._containerSelectionMultipleRequired);
            throw new InvalidOperationException();
        }

        private bool WorkResultExists()
        {
            var targetContainers = _selectedContainers.Where(container => container.OrderId is null).ToList();

            if (!targetContainers.Any())
                return true;

            foreach (var container in targetContainers)
                _errorMessages.Add($"コンテナNo.[{container.No}]");

            _errorMessages.Add("は作業実績がないため、積完了日の登録または、COARRIの送信ができません。");
            throw new DataNotFoundException();
        }

        private void ConvertExportContainerToYotWorkResult()
        {
            _selectedYotWorkResults = _selectedContainers
                .Select(selectedContainer => selectedContainer.ConvertToYotWorkResult())
                .ToList();
        }

        private async ValueTask ReloadDisplayDataAsync()
        {
            ResetDisplayData();
            ResetInputItemBackColor();
            await SearchExportContainerAsync();
            StateHasChanged();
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