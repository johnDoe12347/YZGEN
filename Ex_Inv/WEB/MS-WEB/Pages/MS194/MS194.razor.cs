using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS194
{
    public partial class MS194 : ComponentBase
    {
        [Inject]
        public ILogger<MS194> Logger { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleCommandService MstPortScheduleCommandService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;

        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public MstPortschedule MasterPortSchedule { get; set; } = new();
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<MsmShippingLine> _shippingLines = new();
        private List<MstPortschedule> _portSchedules = new();
        private List<MstPortschedule> _portSchedulesToDelete = new();
        private HashSet<MstPortschedule> _selectPortSchedule = new();
        private List<string> _errorMessages = new();

        private CooperativeShipOperationSettings _settings = new();

        private string _shippingCodeBackColor = DefaultColor.BackColor;

        private bool _showsConfirmationModal = false;
        private bool _showsRemoveConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        //イベント処理
        private void AddButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidateRequiredItems();
                CheckShippingCodeDuplicate();
                AddToPortSchedules();
                ClearDisplayData();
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

        private void EditButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (!IsSelectingPortSchedule())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    throw new InvalidOperationException();
                }

                EditSelectionPortSchedule();
                ClearDisplayData();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void OpenRemoveConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (!IsSelectingPortSchedule())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    throw new InvalidOperationException();
                }

                OpenRemoveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void RemoveButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                RemoveSelectionPortSchedule();
                ClearDisplayData();
                CloseRemoveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void PortScheduleLine_RowClick(DataGridRowClickEventArgs<MstPortschedule> portSchedule)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (!_selectPortSchedule.Contains(portSchedule.Item))
                {
                    _selectPortSchedule.Add(portSchedule.Item);
                    SetSettings(portSchedule.Item);
                }
                else
                {
                    ClearDisplayData();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void OpenSaveConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                OpenSaveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseSaveConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSaveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseRemoveConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseRemoveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task RegistrationButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await RegisterPortSchedulesAsync();
                await DeletePortSchedulesAsync();
                CloseSaveConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                await OnAfterSaved.InvokeAsync();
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


        //内部処理
        private async ValueTask CreateDisplayDataAsync()
        {
            await LoadingPortScheduleAsync();
            await LoadingMsmShippingLineAsync();
        }

        private async ValueTask LoadingPortScheduleAsync()
        {
            //親子情報は親入港予定.PortScheduleId = 子入港予定.MasterCooperationPortScheduleIdで取得する
            _portSchedules = await MstPortScheduleQueryService.FetchByMasterCooperationPortScheduleIdAsync(MasterPortSchedule.PortScheduleId);
            _portSchedules = _portSchedules.OrderBy(p => p.ShippingCd).ToList();
        }

        private async ValueTask LoadingMsmShippingLineAsync()
        {
            _shippingLines = await MsmShippingLineQueryService.FetchAllAsync();
        }

        private bool IsSelectingPortSchedule()
        {
            if (_selectPortSchedule.Any())
                return true;

            return false;
        }

        private string SetShippingCodeSelectBoxColor()
        {
            var shippingBackColor = $"background-color: {_shippingCodeBackColor};";

            if (_settings.ShippingCode is not null)
                shippingBackColor = _shippingLines.CreateBackColorAndTextColorForHtmlStyle(_settings.ShippingCode);

            return shippingBackColor;
        }

        private void SetSettings(MstPortschedule portSchedule)
        {
            _settings.ShippingCode = portSchedule.ShippingCd;
            _settings.LocalImpVoyageNo = portSchedule.LocalImpVoyageNo;
            _settings.LocalExpVoyageNo = portSchedule.LocalExpVoyageNo;
        }

        private void ValidateRequiredItems()
        {
            ResetInputItemBackColor();

            if (_settings.ShippingCode is null)
            {
                _shippingCodeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を選択してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void CheckShippingCodeDuplicate()
        {
            ResetInputItemBackColor();

            var duplicateData = _portSchedules.Where(p => p.ShippingCd == _settings.ShippingCode);

            if (duplicateData.Any())
            {
                _shippingCodeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("既に同じ「船社」が登録されています。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void ResetInputItemBackColor()
        {
            _shippingCodeBackColor = DefaultColor.BackColor;
        }

        private void AddToPortSchedules()
        {
            MstPortschedule newPortSchedule = new();
            newPortSchedule.ShippingCd = _settings.ShippingCode;
            newPortSchedule.LocalImpVoyageNo = _settings.LocalImpVoyageNo;
            newPortSchedule.LocalExpVoyageNo = _settings.LocalExpVoyageNo;
            _portSchedules.Add(newPortSchedule);

            _portSchedules = _portSchedules
                .OrderBy(p => p.ShippingCd)
                .ThenBy(p => p.ImpVoyageNo)
                .ToList();
        }

        private void EditSelectionPortSchedule()
        {
            var editPortSchedule = _selectPortSchedule.First();

            editPortSchedule.ShippingCd = _settings.ShippingCode;
            editPortSchedule.LocalImpVoyageNo = _settings.LocalImpVoyageNo;
            editPortSchedule.LocalExpVoyageNo = _settings.LocalExpVoyageNo;
        }

        private void RemoveSelectionPortSchedule()
        {
            var selectPortSchedule = _selectPortSchedule.Single();

            if (selectPortSchedule.PortScheduleId != 0)
                _portSchedulesToDelete.Add(selectPortSchedule);

            _portSchedules.RemoveAll(p => p.ShippingCd == selectPortSchedule.ShippingCd);
        }

        private async ValueTask DeletePortSchedulesAsync()
        {
            if (!_portSchedulesToDelete.Any()) return;

            await MstPortScheduleCommandService.DeleteCooperativeShipOperationsAsync(_portSchedulesToDelete, User.Name);
            _portSchedulesToDelete.Clear();
        }

        private async ValueTask RegisterPortSchedulesAsync()
        {
            GetMasterCooperationPortScheduleId();
            await MstPortScheduleCommandService.SaveCooperativeShipOperationsAsync(_portSchedules, User.Name);
        }

        private void GetMasterCooperationPortScheduleId()
        {
            foreach (var portSchedule in _portSchedules)
                portSchedule.MasterCooperationPortScheduleId = MasterPortSchedule.PortScheduleId;
        }

        private void ClearDisplayData()
        {
            _selectPortSchedule.Clear();
            _settings = new();
        }

        private void OpenSaveConfirmationModal() => _showsConfirmationModal = true;

        private void OpenRemoveConfirmationModal() => _showsRemoveConfirmationModal = true;

        private void OpenSavedMessageModal() => _showsSavedMessageModal = true;

        private void CloseSaveConfirmationModal() => _showsConfirmationModal = false;

        private void CloseRemoveConfirmationModal() => _showsRemoveConfirmationModal = false;

        private void CloseSavedMessageModal() => _showsSavedMessageModal = false;

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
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

        private string GetSelectedRowStyle(MstPortschedule portSchedule, int rowIndex)
        {
            return _selectPortSchedule.Contains(portSchedule) ? ListStyle.Row.Selected : "";
        }
    }
}
