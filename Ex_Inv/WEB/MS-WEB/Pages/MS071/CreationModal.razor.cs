using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS071
{
    public partial class CreationModal : ComponentBase
    {
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmDetensionSettingQueryService MsmDetensionSettingQueryService { get; set; } = null!;
        [Inject]
        public IShippingLineSaveTransactionService ShippingLineSaveTransactionService { get; set; } = null!;
        [Inject]
        public IMsmTerminalsQueryService MsmTerminalsQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsCreationModal
        {
            get => _showsCreationModal;
            set
            {
                if (_showsCreationModal == value) return;
                _showsCreationModal = value;
                ShowsCreationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsCreationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private ShippingLineDataForGridView _inputShippingLine = new();
        private MsmDetensionSetting _inputDetensionSetting = new();
        private List<MsmDetensionSetting> _detensionSettingsForGridView = new();
        private HashSet<MsmDetensionSetting> _selectedDetensionSettings = new();
        private List<MsmTerminal> _msmTerminals = new();
        private List<string> _containerSizeCodes = new();
        private List<string> _containerTypeCodes = new();
        private List<string> _errorMessages = new();
        private string _shippingCdBackColor = DefaultColor.BackColor;
        private string _shippingNmEngBackColor = DefaultColor.BackColor;
        private string _naccsCdBackColor = DefaultColor.BackColor;
        private string _adminAddressBackColor = DefaultColor.BackColor;
        private string _nmOfRepresentativeBackColor = DefaultColor.BackColor;
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _freetimeStartPointTypeBackColor = DefaultColor.BackColor;
        private string _numberOfFreetimeDaysBackColor = DefaultColor.BackColor;
        private string _defaultReturnPlaceCdBackColor = DefaultColor.BackColor;
        private string _containerSize = "";
        private string _containerType = "";
        private string _inputContainerSize;
        private string _inputContainerType;
        private int? _inputFreetimeStartPointType;
        private int? _inputNumberOfFreetimeDays;
        private bool _inputIsNotCountedIncludingPublicHolidays = true;
        private bool _inputIsNotCountedIncludingSaturdays = true;
        private bool _inputIsNotCountedIncludingSundays = true;
        private bool _showsCreationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _msmTerminals = await MsmTerminalsQueryService.FetchAllAsync();
                await CreateContainerSizesAsync();
                await CreateContainerTypesAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task OpenConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await ValidateShippingLineAsync();
                OpenConfirmationModal();
            }
            catch (DuplicateDataException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseCreationModal();
                ResetShippingLineInputeErrors();
                ResetDetensionSettingInputeErrors();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CreateShippingLineButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await CreateShippingLineSettingsAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseCreationModal();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task AddDetensionSettingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                bool isUpdate = false;

                await ValidateDetensionSettingAsync(isUpdate);
                AddDetensionSettingFromTable();
                NewDetensionSetting();
            }
            catch (DuplicateDataException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void NewDetensionSetting()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _inputContainerSize = null;
                _inputContainerType = null;
                _inputFreetimeStartPointType = null;
                _inputNumberOfFreetimeDays = null;
                _inputIsNotCountedIncludingPublicHolidays = true;
                _inputIsNotCountedIncludingSaturdays = true;
                _inputIsNotCountedIncludingSundays = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void RemoveDetensionSettingButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (!IsSelectingDetensionSettings())
                    _errorMessages.Add("ディテンションを選択してください。");

                if (_errorMessages.Any())
                    throw new InvalidOperationException();

                RemoveDetensionSettingFromTable();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task UpdateDetensionSettingButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (!IsSelectingDetensionSettings())
                    _errorMessages.Add("ディテンションを選択してください。");

                if (_errorMessages.Any())
                    throw new InvalidOperationException();

                bool isUpdate = true;

                await ValidateDetensionSettingAsync(isUpdate);
                await UpdateDetensionSettingFromTable();
            }
            catch (DuplicateDataException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseCreationModal()
        {
            _inputShippingLine = new();
            _inputDetensionSetting = new();
            NewDetensionSetting();
            _detensionSettingsForGridView.Clear();
            ShowsCreationModal = false;
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask CreateContainerSizesAsync()
        {
            var containerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();

            _containerSizeCodes = containerSizes
                .Select(containerSize => containerSize.CommonCd)
                .ToList();
        }

        private async ValueTask CreateContainerTypesAsync()
        {
            var containerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();

            _containerTypeCodes = containerTypes
                .Select(containerType => containerType.CommonCd)
                .ToList();
        }

        private string SelectFreeTimeStartPointDisplayName(int? type)
        {
            if (type is null) return "";

            var targettFreeTimeStartPoint = FreeTimeStartPointEnum.AllFreetimeStartPoints
                                    .SingleOrDefault(freeTimeStartPoint => freeTimeStartPoint.Type == type);

            if (targettFreeTimeStartPoint is null) return "";

            return targettFreeTimeStartPoint.DisplayName;
        }

        private async ValueTask ValidateShippingLineAsync()
        {
            ResetShippingLineInputeErrors();

            if (!_inputShippingLine.ShippingCd.MatchesShippingCdFormat())
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社コード」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
            }

            if (!_inputShippingLine.ShippingNmEng.MatchesShippingNmEngFormat())
            {
                _shippingNmEngBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社名（英）」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
            }

            if (!_inputShippingLine.NaccsCd.MatchesShippingNaccsCdFormat())
            {
                _naccsCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「NACCSコード」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」で入力してください。");
            }

            if (!_inputShippingLine.AdminAddress.MatchesAdminAddressFormat())
            {
                _adminAddressBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「管理者住所」は200文字以下で入力してください。");
            }

            if (!_inputShippingLine.NmOfRepresentative.MatchesNmOfRepresentativeFormat())
            {
                _nmOfRepresentativeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「氏名又は名称」は50文字以下で入力してください。");
            }

            if (!_inputShippingLine.DefaultReturnPlaceCd.MatchesDefaultReturnPlaceCdFormat())
            {
                _defaultReturnPlaceCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「返却先」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            if (await IsRegisteredShippingLineAsync())
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                throw new DuplicateDataException();
            }
        }

        private async ValueTask<bool> IsRegisteredShippingLineAsync()
        {
            var targetShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_inputShippingLine.ShippingCd);
            if (targetShippingLine is null) return false;

            _errorMessages.Add("既に同じ船社が登録されています。");
            return true;
        }

        private bool IsSelectingDetensionSettings()
        {
            return _selectedDetensionSettings?.Any(x => x is not null) ?? false;
        }

        private async ValueTask ValidateDetensionSettingAsync(bool isUpdate)
        {
            ResetDetensionSettingInputeErrors();

            if (_inputContainerSize is null)
            {
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「サイズ」を選択してください。");
            }

            if (_inputContainerType is null)
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「タイプ」を選択してください。");
            }

            if (_inputFreetimeStartPointType is null)
            {
                _freetimeStartPointTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「DT Free起算日」を選択してください。");
            }

            if (!_inputNumberOfFreetimeDays.MatchesNumberOfFreetimeDaysFormat())
            {
                _numberOfFreetimeDaysBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「DT Free日数」は0以上999以下の整数(半角)で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            if (await IsRegisteredDetensionSettingAsync(isUpdate))
                throw new DuplicateDataException();
        }

        private async ValueTask<bool> IsRegisteredDetensionSettingAsync(bool isUpdate)
        {
            //DB内チェック
            var targetMsmDetensionSetting = await MsmDetensionSettingQueryService.FetchByContainerSizeAndTypeAndShippingCdAsync(_inputContainerSize, _inputContainerType, _inputShippingLine.ShippingCd);

            if (targetMsmDetensionSetting.Any())
            {
                _errorMessages.Add("既に同じディテンションが登録されています。");
                return true;
            }

            if (_selectedDetensionSettings.Any() && isUpdate)
            {
                if (_selectedDetensionSettings.First().ContainerSize == _inputContainerSize &&
                    _selectedDetensionSettings.First().ContainerType == _inputContainerType)
                    return false;
            }

            //画面側リスト内チェック
            var targetDetensionSetting = _detensionSettingsForGridView
                .Where(detensionSetting =>
                    detensionSetting.ContainerSize == _inputContainerSize
                    && detensionSetting.ContainerType == _inputContainerType)
                .ToList();

            if (targetDetensionSetting.Any())
            {
                _errorMessages.Add("既に同じディテンションがリストに追加されています。");
                return true;
            }
            return false;
        }

        private void AddDetensionSettingFromTable()
        {
            _selectedDetensionSettings.Clear();

            _inputDetensionSetting = new();
            _inputDetensionSetting.ContainerSize = _inputContainerSize;
            _inputDetensionSetting.ContainerType = _inputContainerType;
            _inputDetensionSetting.FreetimeStartPointType = _inputFreetimeStartPointType;
            _inputDetensionSetting.NumberOfFreetimeDays = _inputNumberOfFreetimeDays;
            _inputDetensionSetting.IsNotCountedIncludingPublicHolidays = _inputIsNotCountedIncludingPublicHolidays;
            _inputDetensionSetting.IsNotCountedIncludingSaturdays = _inputIsNotCountedIncludingSaturdays;
            _inputDetensionSetting.IsNotCountedIncludingSundays = _inputIsNotCountedIncludingSundays;
            _detensionSettingsForGridView.Add(_inputDetensionSetting);
        }

        private async ValueTask UpdateDetensionSettingFromTable()
        {
            _containerSize = _inputContainerSize;
            _containerType = _inputContainerType;
            foreach (var item in _selectedDetensionSettings)
            {
                item.FreetimeStartPointType = _inputFreetimeStartPointType;
                item.NumberOfFreetimeDays = _inputNumberOfFreetimeDays;
                item.IsNotCountedIncludingPublicHolidays = _inputIsNotCountedIncludingPublicHolidays;
                item.IsNotCountedIncludingSaturdays = _inputIsNotCountedIncludingSaturdays;
                item.IsNotCountedIncludingSundays = _inputIsNotCountedIncludingSundays;
            }

            await InvokeAsync(StateHasChanged);
        }

        private void RemoveDetensionSettingFromTable()
        {
            _detensionSettingsForGridView
               .RemoveAll(detensionSetting => _selectedDetensionSettings.Contains(detensionSetting));

            _selectedDetensionSettings.Clear();
        }

        private async ValueTask CreateShippingLineSettingsAsync()
        {
            var shippingLine = _inputShippingLine.ConvertToMsmShippingLine(User.Name);
            await ShippingLineSaveTransactionService.ExecuteAsync(shippingLine, _detensionSettingsForGridView);
        }

        private void ResetShippingLineInputeErrors()
        {
            _shippingCdBackColor = DefaultColor.BackColor;
            _shippingNmEngBackColor = DefaultColor.BackColor;
            _naccsCdBackColor = DefaultColor.BackColor;
            _adminAddressBackColor = DefaultColor.BackColor;
            _nmOfRepresentativeBackColor = DefaultColor.BackColor;
            _defaultReturnPlaceCdBackColor = DefaultColor.BackColor;
        }

        private void ResetDetensionSettingInputeErrors()
        {
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _freetimeStartPointTypeBackColor = DefaultColor.BackColor;
            _numberOfFreetimeDaysBackColor = DefaultColor.BackColor;
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private async void DetensionSettingsTable_SelectedItemListRowClick(DataGridRowClickEventArgs<MsmDetensionSetting> selectRow)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (_selectedDetensionSettings.Contains(selectRow.Item))
                {
                    _selectedDetensionSettings.Clear();
                    NewDetensionSetting();
                }
                else
                {
                    _selectedDetensionSettings.Clear();
                    _selectedDetensionSettings.Add(selectRow.Item);
                    _containerSize = selectRow.Item.ContainerSize;
                    _containerType = selectRow.Item.ContainerType;
                    _inputContainerSize = _containerSize;
                    _inputContainerType = _containerType;
                    _inputFreetimeStartPointType = selectRow.Item.FreetimeStartPointType;
                    _inputNumberOfFreetimeDays = selectRow.Item.NumberOfFreetimeDays;
                    _inputIsNotCountedIncludingPublicHolidays = selectRow.Item.IsNotCountedIncludingPublicHolidays;
                    _inputIsNotCountedIncludingSaturdays = selectRow.Item.IsNotCountedIncludingSaturdays;
                    _inputIsNotCountedIncludingSundays = selectRow.Item.IsNotCountedIncludingSundays;
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private string GetSelectedRowStyle(MsmDetensionSetting detensionSetting, int rowIndex)
        {
            return _selectedDetensionSettings.Contains(detensionSetting) ? ListStyle.Row.Selected : "";
        }
    }
}
