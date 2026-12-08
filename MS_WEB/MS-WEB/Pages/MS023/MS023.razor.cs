using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS023
{
    public partial class MS023 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS023;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IVesselChangeTransactionService VesselChangeTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS023> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestBookingId { get; set; } = 0;
        [Parameter]
        public int RequestPortScheduleId { get; set; }
        [Parameter]
        public string RequestShippingCd { get; set; }

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MstPortschedule> _mstPortScheduleList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<string> _errorMessageList = new();

        private MstPortschedule _mstPortSchedule = new();
        private MstBooking _mstBooking = new();
        private VesselForView _editedVessel = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd;
        private string _portScheduleIdAfterBackgroundColor;
        private int _specifiedShippingLineOrBooking = 1;
        private int _naccsCyoCyaProcess;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestVesselDataAsync();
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
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async Task LoadLatestVesselDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestVesselDataAsync));
            try
            {
                _editedVessel.ShippingCdBefore = RequestShippingCd;
                _editedVessel.BookingId = RequestBookingId;
                _editedVessel.PortScheduleIdBefore = RequestPortScheduleId;

                await LoadMasterDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestVesselDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                _portScheduleIdAfterBackgroundColor = DefaultColor.BackColor;
                _mstBooking = _mstBookingList.FindByBookingId(_editedVessel.BookingId);
                _mstPortSchedule = _mstPortScheduleList.FindByPortScheduleId(_editedVessel.PortScheduleIdBefore);
                _editedVessel.ShippingLineNmJpnBefore = _msmShippingLineList.FindShippingNmJpnByShippingCd(_editedVessel.ShippingCdBefore);

                if (_mstPortSchedule.NaccsProcessFlg != 1 && _mstPortSchedule.NaccsProcessFlg != 2)
                    _naccsCyoCyaProcess = 1;
                else if (_mstPortSchedule.NaccsProcessFlg == 1)
                    _naccsCyoCyaProcess = 2;

                _editedVessel.VesselNmJpnBefore = _msmVesselList.FindVesselNmJpnByVesselCd(_mstPortSchedule.VesselCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async ValueTask LoadMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadMasterDataAsync));
            try
            {
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _mstBookingList = await MstBookingQueryService.FetchAllBookingAsync();
                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                var vesselCdList = _msmVesselList.CreateVesselCdList();
                _mstPortScheduleList = await MstPortscheduleQueryService.FetchExportPortScheduleByVesselCdListAndOperatorCdAsync(vesselCdList, _operatorCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterDataAsync));
        }

        private async Task AfterVesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AfterVesselSelectBox_OnChangeAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (e == null)
                        return;

                    _editedVessel.PortScheduleIdAfter = int.Parse(e.Value.ToString());

                    var portschedule = _mstPortScheduleList.FindByPortScheduleId(_editedVessel.PortScheduleIdAfter);

                    _editedVessel.VesselCdAfter = portschedule.VesselCd;
                    _editedVessel.ExpVoyNoAfter = portschedule.ExpVoyageNo;
                    _editedVessel.VesselNmJpnAfter = _msmVesselList.FindVesselNmJpnByVesselCd(portschedule.VesselCd);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AfterVesselSelectBox_OnChangeAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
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
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    _portScheduleIdAfterBackgroundColor = DefaultColor.BackColor;

                    if (_editedVessel.PortScheduleIdAfter == 0)
                    {
                        _errorMessageList.Add("「本船」が選択されていません。");
                        _portScheduleIdAfterBackgroundColor = DefaultColor.ErrorColor;
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _editedVessel.ShippingCdBefore = _specifiedShippingLineOrBooking == 1 ? _editedVessel.ShippingCdBefore : null;
                _editedVessel.BookingId = _specifiedShippingLineOrBooking == 2 ? _editedVessel.BookingId : 0;

                await VesselChangeTransactionService.SaveChangedVessel(_editedVessel, _operatorCd, _naccsCyoCyaProcess, _mstBooking);

                _showsConfirmationModal = false;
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
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }
    }
}