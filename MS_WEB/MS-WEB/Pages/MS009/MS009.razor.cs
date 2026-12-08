using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS009
{
    public partial class MS009 : ComponentBase, IAppPage
    {

        public AppPageId Id => AppPageId.MS009;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public ILogger<MS009> Logger { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IDemurrageFreeTimeUpdateTransactionService DemurrageFreeTimeUpdateTransactionService { get; set; } = null!;
        [Inject]
        public IMsmDemurrageFreeTimeQueryService MsmDemurrageFreeTime { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public string Ope { get; set; } = null!;
        [Parameter]
        public FreeTimeSetting BlItem { get; set; } = null!;
        [Parameter]
        public int SelectedOption { get; set; }
        [Parameter]
        public bool ShowsFreetimeSettingsModal
        {
            get => _showsFreetimeSettingsModal;
            set
            {
                if (_showsFreetimeSettingsModal == value) return;
                _showsFreetimeSettingsModal = value;
                ShowsFreetimeSettingsModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsFreetimeSettingsModalChanged { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<string> _errorMessageList = new();
        private List<MsmDemurrageFreeTime> _demurrageFreeTimeList = new();

        private FreeTimeSettingForView _inputFreeTimeSetting = new();
        private MstPortschedule _portScheduleItem = new();

        private bool _showsSaveConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsFreetimeSettingsModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsDiscardConfirmationModal = false;
        private bool _firstRender = false;

        private string _startingDateBackColor = DefaultColor.BackColor;
        private string _endDateBackColor = DefaultColor.BackColor;
        private string _startingDateTextColor = DefaultColor.TextColor;
        private string _endDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _freeTimeBackColor = DefaultColor.BackColor;
        private string? _routesCd = null;
        private int _initialFreeTimeDays = new();
        private DateTime? _initialEndDate = new();

        protected override async Task OnParametersSetAsync()
        {
            Logger.WriteMethodStarted(User.Name, nameof(OnParametersSetAsync));

            try
            {
                if (_showsFreetimeSettingsModal && !_firstRender)
                {
                    _inputFreeTimeSetting.Range = SelectedOption == 0 ? FreeTimeSettingRange.SpecifiedContainer : FreeTimeSettingRange.SpecifiedBl;

                    _firstRender = true;

                    await CreateDisplayAsync();
                    _initialFreeTimeDays = _inputFreeTimeSetting.FreeTimeDays;
                    _initialEndDate = _inputFreeTimeSetting.FreeTimeEndDate;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(OnParametersSetAsync));
        }

        private void CalculateFreeTimeSettingButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CalculateFreeTimeSettingButton_OnClick));

            try
            {
                ResetErrors();
                ValidateDemurrageFreeTimeList();
                SelectFreeTimeDays(_demurrageFreeTimeList);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CalculateFreeTimeSettingButton_OnClick));
        }

        private void SaveButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(SaveButton_OnClick));

            try
            {
                ValidateFreeTimeSetting();
                _showsSaveConfirmationModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(SaveButton_OnClick));
        }

        private async Task UpdateFreeTimeButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name, nameof(UpdateFreeTimeButton_OnClickAsync));

            try
            {
                if (_inputFreeTimeSetting.Range.IsSpecifiedBl)
                    await DemurrageFreeTimeUpdateTransactionService.SaveByBlIdAsync
                        (BlItem.BlIds, _inputFreeTimeSetting.FreeTimeStartingDate.Value, _inputFreeTimeSetting.FreeTimeEndDate.Value, _inputFreeTimeSetting.FreeTimeDays, User.Name);
                else if(_inputFreeTimeSetting.Range.IsSpecifiedContainer)
                    await DemurrageFreeTimeUpdateTransactionService.SaveByContainerInfoIdAsync
                        (BlItem.ContainerIds, _inputFreeTimeSetting.FreeTimeStartingDate.Value, _inputFreeTimeSetting.FreeTimeEndDate.Value, _inputFreeTimeSetting.FreeTimeDays, User.Name);
                else if (_inputFreeTimeSetting.Range.IsVesselBulk)
                    await DemurrageFreeTimeUpdateTransactionService.SaveByPortScheduleIdAsync
                        (BlItem.PortScheduleId, _inputFreeTimeSetting.FreeTimeStartingDate.Value, _inputFreeTimeSetting.FreeTimeEndDate.Value, _inputFreeTimeSetting.FreeTimeDays, User.Name);

                CloseSaveConfirmationModal();
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(UpdateFreeTimeButton_OnClickAsync));
        }

        private async Task FreeTimeStartingDate_OnChangeAsync(ChangeEventArgs e)
        {
            _startingDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputFreeTimeSetting.FreeTimeStartingDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputFreeTimeSetting.FreeTimeStartingDate = Convert.ToDateTime(e.Value);
            _startingDateTextColor = DefaultColor.TextColor;
        }

        private async Task FreeTimeEndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputFreeTimeSetting.FreeTimeEndDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputFreeTimeSetting.FreeTimeEndDate = Convert.ToDateTime(e.Value);
            _endDateTextColor = DefaultColor.TextColor;
        }

        private void CloseSaveConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseSaveConfirmationModalButton_OnClick));
            try
            {
                _errorMessageList.Clear();
                CloseSaveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name, nameof(CloseSaveConfirmationModalButton_OnClick));
        }

        private async Task CloseSavedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseSavedMessageModalButton_OnClick));
            try
            {
                _errorMessageList.Clear();
                _showsSavedMessageModal = false;
                CloseSaveConfirmationModal();
                CloseFreeTimeSettingModal();
                await OnSaved!.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name, nameof(CloseSavedMessageModalButton_OnClick));
        }

        public void CloseFreeTimeModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseFreeTimeModalButton_OnClick));

            try
            {
                FreeTimeSettingForView initialFreeTime = new();
                initialFreeTime.FreeTimeDays = _initialFreeTimeDays;
                initialFreeTime.FreeTimeEndDate = _initialEndDate;

                if (_inputFreeTimeSetting != initialFreeTime)
                    _showsDiscardConfirmationModal = true;
                else
                    CloseFreeTimeSettingModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseFreeTimeModalButton_OnClick));
        }

        private void DiscardEntryButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(DiscardEntryButton_OnClick));

            try
            {
                CloseDiscardConfirmationModal();
                CloseFreeTimeSettingModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(DiscardEntryButton_OnClick));
        }

        private void CloseDiscardConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseDiscardConfirmationModalButton_OnClick));

            try
            {
                CloseDiscardConfirmationModal();
                _showsFreetimeSettingsModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseDiscardConfirmationModalButton_OnClick));
        }

        private void CloseSaveConfirmationModal()
        {
            _showsSaveConfirmationModal = false;
        }

        private void CloseFreeTimeSettingModal()
        {
            ResetErrors();
            _inputFreeTimeSetting = new();
            _startingDateTextColor = DefaultColor.TextColor;
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            ShowsFreetimeSettingsModal = false;
            _firstRender = false;
        }

        private void CloseDiscardConfirmationModal()
        {
            _showsDiscardConfirmationModal = false;
        }

        private async ValueTask CreateDisplayAsync()
        {
            _portScheduleItem = new();
            _routesCd = null;
            _demurrageFreeTimeList = new();

            _portScheduleItem = await MstPortScheduleQueryService.FetchByShippingCdAsync(BlItem.ShippingCd, BlItem.PortScheduleId);

            if (_portScheduleItem != null)
            {
                _routesCd = _portScheduleItem.RoutesCd;
                _demurrageFreeTimeList = await CreateDemurrageFreeTimeList(_routesCd);
            }

            if (_demurrageFreeTimeList.Count > 0)
                SelectFreeTimeDays(_demurrageFreeTimeList);
        }

        private async Task<List<MsmDemurrageFreeTime>> CreateDemurrageFreeTimeList(string RoutesCdList)
        {
            var demurrageFreeTimes = await MsmDemurrageFreeTime.FetchByRouteCdAsync(RoutesCdList);

            foreach (var demurrageFreeTimeItem in demurrageFreeTimes)
            {
                _demurrageFreeTimeList.Add(demurrageFreeTimeItem);
            }

            return _demurrageFreeTimeList.OrderBy(x => x.ApplicableLimitCount).ToList();
        }

        private void SelectFreeTimeDays(List<MsmDemurrageFreeTime> demurrageFreeTimeList)
        {
            foreach (var demurrageFreeTimeItem in demurrageFreeTimeList)
            {
                if (BlItem.ContainerTotal <= demurrageFreeTimeItem.ApplicableLimitCount)
                {
                    _inputFreeTimeSetting.FreeTimeDays = demurrageFreeTimeItem.Days;
                    _inputFreeTimeSetting.FreeTimeEndDate = _inputFreeTimeSetting.FreeTimeStartingDate?.AddDays(_inputFreeTimeSetting.FreeTimeDays);

                    break;
                }
            }
        }

        private void ValidateDemurrageFreeTimeList()
        {
            if (_demurrageFreeTimeList.Count == 0)
            {
                _errorMessageList.Add("航路に紐づくフリータイムが設定されていないので計算できません。");
                _errorMessageList.Add("船社マスタ保守画面でフリータイムを新規登録してください。");

                _endDateBackColor = DefaultColor.ErrorColor;
                _freeTimeBackColor = DefaultColor.ErrorColor;
                throw new InvalidOperationException();
            }
        }

        private void ValidateFreeTimeSetting()
        {
            ResetErrors();

            if (_inputFreeTimeSetting.FreeTimeStartingDate == null)
            {
                _startingDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「起算日」を入力してください。");
            }

            if (_inputFreeTimeSetting.FreeTimeEndDate == null)
            {
                _endDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「期限日」を入力してください。");
            }

            if (_inputFreeTimeSetting.FreeTimeEndDate < _inputFreeTimeSetting.FreeTimeStartingDate)
            {
                _startingDateBackColor = DefaultColor.ErrorColor;
                _endDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「期限日」は「起算日」より後の日付を入力してください。");
            }

            if (_errorMessageList.Any())
                throw new InvalidOperationException();
        }

        private void ResetErrors()
        {
            _startingDateBackColor = DefaultColor.BackColor;
            _endDateBackColor = DefaultColor.BackColor;
            _freeTimeBackColor = DefaultColor.BackColor;
        }

        private bool IsButtonDisabled()
        {
            return _inputFreeTimeSetting.Range.IsVesselBulk;
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _errorMessageList.Clear();
                _showsErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

    }
}
