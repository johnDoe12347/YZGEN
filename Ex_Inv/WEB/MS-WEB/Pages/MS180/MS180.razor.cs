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

namespace MS_WEB.Pages.MS180
{
    public partial class MS180 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS180;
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
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS180> Logger { get; set; } = null!;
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
        private SearchSettings _searchSettings = new();
        private string _defaultValue = "選択してください";
        private string _vesselCodeBackColor = DefaultColor.BackColor;
        private string _voyageNoBackColor = DefaultColor.BackColor;
        private string _shippingCodeBackColor = DefaultColor.BackColor;
        private string _inputGroupListNo = "";
        private string _groupListNoBackColor = DefaultColor.BackColor;
        private List<ImportContainer> _importContainers = new();
        private HashSet<ImportContainer> _selectedContainers = new();
        private List<CustomColumn<ImportContainer>> _columns = new();
        private List<YotWorkResult> _selectedYotWorkResults = new();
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

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedContainers.Count}/{_importContainers.Count}";

        private string GetSelectedRowStyle(ImportContainer importContainer, int rowIndex)
        {
            if (_selectedContainers.Contains(importContainer))
                return ListStyle.Row.Selected;
            else
                return "";
        }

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
                await CreateDisplayDataAsync();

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
                    OpenUnGroupingConfirmationModal();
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

                    _inputPermission.DsListNo = _selectedContainers.FirstOrDefault()?.DischargeListPermissionNo;
                    _inputPermission.DsListDate = _selectedContainers.FirstOrDefault()?.DischargeListPermissionDate;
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
                    ConvertImportContainerToYotWorkResult();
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
                    ConvertImportContainerToYotWorkResult();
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

        private void OpenUnGroupingConfirmationModal()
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

        private async ValueTask CreateDisplayDataAsync()
        {
            _portschedules = await MstPortscheduleQueryService.FetchAllAsync();
            _vessels = await MsmVesselQueryService.FetchAllAsync();
            _shippingLines = await MsmShippingLineQueryService.FetchAllAsync();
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
                .Where(portschedule => !string.IsNullOrWhiteSpace(portschedule.ImpVoyageNo))
                .Where(portschedule => string.IsNullOrWhiteSpace(_searchSettings.VesselCode) || portschedule.VesselCd == _searchSettings.VesselCode)
                .Select(portschedule => portschedule.ImpVoyageNo)
                .Distinct()
                .OrderBy(impVoyageNo => impVoyageNo)
                .ToList();
        }

        private async ValueTask SetDisplayDataAsync()
        {
            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(PortScheduleId);
            if (portschedule is null) return;

            _searchSettings.VesselCode = portschedule.VesselCd;
            _searchSettings.VoyageNo = portschedule.ImpVoyageNo;
            _searchSettings.ShippingCode = portschedule.ShippingCd;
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

        private async Task SearchImportContainerAsync()
        {
            var portschedules = await SearchMstPortschedulesAsync();
            var bls = await SearchMstBlsAsync(portschedules);
            var importContainers = await CreateImportContainersAsync(bls);

            _importContainers = new();
            _importContainers = importContainers
              .FilterByContainerStatus(_searchSettings)
              .ToList();

            if (_importContainers.Count == 0)
            {
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                throw new DataNotFoundException();
            }
        }

        private async Task<List<MstPortschedule>> SearchMstPortschedulesAsync()
        {
            return await MstPortscheduleQueryService.FetchByImportVesselInfoAsync(_searchSettings.VesselCode, _searchSettings.VoyageNo);
        }

        private async Task<List<MstBl>> SearchMstBlsAsync(List<MstPortschedule> portschedules)
        {
            List<MstBl> bls = new();

            foreach (var portschedule in portschedules)
            {
                var mstBls = await MstBlQueryService.FetchByPortScheduleIdAsync(portschedule.PortScheduleId);
                bls.AddRange(mstBls);
            }

            return bls;
        }

        private async Task<List<ImportContainer>> CreateImportContainersAsync(List<MstBl> bls)
        {
            List<ImportContainer> importContainers = new();

            foreach (var bl in bls)
            {
                var containers = bl.Containers.FindByshippingCode(_searchSettings.ShippingCode);
                if (!containers.Any()) continue;

                foreach (var container in containers)
                {
                    var permission = await MstPermissionQueryService.FetchImportPermissionAsync(bl, container);
                    var yotWorkResult = await YotWorkResultQueryService.FetchDischargeContainerAsync(container);
                    var importContainer = new ImportContainer(container, bl, permission, yotWorkResult, _user.Name);
                    importContainers.Add(importContainer);
                }
            }

            return importContainers
                //.OrderBy(importContainer => importContainer.GroupListNo)
                .OrderBy(x => x.BlNo).ThenBy(x => x.No)
                .ToList();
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

            _errorMessages.Add("は作業実績がないため、揚完了日の登録または、COARRIの送信ができません。");
            throw new DataNotFoundException();
        }

        private void ConvertImportContainerToYotWorkResult()
        {
            _selectedYotWorkResults = _selectedContainers
                .Select(selectedContainer => selectedContainer.ConvertToYotWorkResult())
                .ToList();
        }

        private void ValidateContainerGroupListNo()
        {
            ResetInputItemBackColor();

            if (!_inputGroupListNo.MatchesContainerGroupListNoFormat())
            {
                _groupListNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ListNo.」は半角英数字(改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)20文字以下で入力してください。");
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


        private void ResetInputItemBackColor()
        {
            _groupListNoBackColor = DefaultColor.BackColor;
        }

        private void ResetSearchSettingsBackColor()
        {
            _vesselCodeBackColor = DefaultColor.BackColor;
            _voyageNoBackColor = DefaultColor.BackColor;
            _shippingCodeBackColor = DefaultColor.BackColor;
        }

        private void ResetDisplayData()
        {
            _importContainers = new();
            _selectedContainers = new();
            _inputGroupListNo = "";
        }


        private async ValueTask ReloadDisplayDataAsync()
        {
            ResetDisplayData();
            ResetInputItemBackColor();
            await SearchImportContainerAsync();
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