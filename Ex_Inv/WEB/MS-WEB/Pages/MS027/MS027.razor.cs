using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS027
{
    public partial class MS027 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS027;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleCommandService MstPortScheduleCommandService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS027> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int? PortScheduleId { get; set; }
        [Parameter]
        public EventCallback OnSaved { get; set; }

        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmCommon> _berthCds = new();
        private List<MsmCommon> _bitNumbers = new();
        private List<MsmCommon> _gcNumbers = new();
        private List<MsmCommon> _podBranchNumbers = new();
        private List<string> _errorMessages = new();
        private List<string> _yardBlockIds = new();

        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MsmOperator _msmOperator = new();
        private MsmVessel? _selectedVessel = new();
        private MsmShippingLine? _selectedShippingLine = new();
        private MsmPort? _selectedPortOfCall = new();
        private MsmRoute? _selectedRoute = new();
        private MsmPort? _selectedPriorPort = new();
        private MsmPort? _selectedNextPort = new();

        private string _userName = "";
        private string _operatorImpVoyageNoBackColor = "";
        private string _operatorExpVoyageNoBackColor = "";
        private string _operatorCd;
        private string _vesselCdBackColor;
        private string _shippingCdBackColor;
        private string _impVoyageNoBackColor;
        private string _expVoyageNoBackColor;
        private string _portOfCallCdBackColor = DefaultColor.BackColor;
        private string _priorPortCdBackColor = DefaultColor.BackColor;
        private string _nextPortCdBackColor = DefaultColor.BackColor;


        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
            await InitializeAsync();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        public void VesselSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.VesselCd = e.Value.ToString();
                _selectedVessel = _msmVessels.FindByVesselCd(_portSchedule.VesselCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChange));
        }

        private void ShippingCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingCdSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.ShippingCd = e.Value.ToString();
                _selectedShippingLine = _msmShippingLines.FindByShippingCd(_portSchedule.ShippingCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ShippingCdSelectBox_OnChange));
        }

        public void PortOfCallSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PortOfCallSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.PortOfCallCd = e.Value.ToString();
                _selectedPortOfCall = _msmPorts.FindByPortCd(_portSchedule.PortOfCallCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PortOfCallSelectBox_OnChange));
        }

        public void RouteSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(RouteSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.RoutesCd = e.Value.ToString();
                _selectedRoute = _msmRoutes.FindByRoutesCd(_portSchedule.RoutesCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(RouteSelectBox_OnChange));
        }

        public void PriorPortSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PriorPortSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.PriorPortCd = e.Value.ToString();
                _selectedPriorPort = _msmPorts.FindByPortCd(_portSchedule.PriorPortCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PriorPortSelectBox_OnChange));
        }

        public void NextPortSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(NextPortSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.NextPortCd = e.Value.ToString();
                _selectedNextPort = _msmPorts.FindByPortCd(_portSchedule.NextPortCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NextPortSelectBox_OnChange));
        }

        public void InnerFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(InnerFlgCheckbox_OnChange));

            try
            {
                if ((bool)e.Value)
                {
                    _portSchedule.InnerFlg = 1;
                }
                else
                {
                    _portSchedule.InnerFlg = 0;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(InnerFlgCheckbox_OnChange));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));

            try
            {
                _errorMessages.Clear();
                await ValidateAsync();
                if (_errorMessages.Any()) _showsErrorMessageModal = true;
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
                _portSchedule.OperatorCd = _operatorCd;
                await MstPortScheduleCommandService.SaveAsync(_portSchedule, _userName);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
                await OnSaved.InvokeAsync();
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
                });
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask InitializeAsync()
        {
            var msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmVessels = msmVessels.FindOrderByVesselCd();

            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _yardBlockIds = await YotYardQueryService.FetchAllAsync();
            _berthCds = await MsmCommonQueryService.FetchBerthCdsAsync();
            _bitNumbers = await MsmCommonQueryService.FetchBitNumbersAsync();
            _podBranchNumbers = await MsmCommonQueryService.FetchPodBranchNumbersAsync();
            _gcNumbers = await MsmCommonQueryService.FetchGcNumbersAsync();

            if (!IsEditMode())
            {
                _portSchedule.Eta = DateTime.Now;
            }
            else
            {
                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)PortScheduleId, _operatorCd);

                if (_portSchedule.VesselCd != null)
                    _selectedVessel = _msmVessels.FindByVesselCd(_portSchedule.VesselCd);

                if (_portSchedule.ShippingCd != null)
                    _selectedShippingLine = _msmShippingLines.FindByShippingCd(_portSchedule.ShippingCd);

                if (_portSchedule.PortOfCallCd != null)
                    _selectedPortOfCall = _msmPorts.FindByPortCd(_portSchedule.PortOfCallCd);

                if (_portSchedule.RoutesCd != null)
                    _selectedRoute = _msmRoutes.FindByRoutesCd(_portSchedule.RoutesCd);

                if (_portSchedule.PriorPortCd != null)
                    _selectedPriorPort = _msmPorts.FindByPortCd(_portSchedule.PriorPortCd);

                if (_portSchedule.NextPortCd != null)
                    _selectedNextPort = _msmPorts.FindByPortCd(_portSchedule.NextPortCd);
            }
        }

        private bool IsEditMode()
        {
            return PortScheduleId.GetValueOrDefault() > 0;
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessages.Clear();
            ResetInputErrors();

            if (!_portSchedule.VesselCd.MatchesVesselCdFormat())
            {
                _errorMessages.Add("「本船」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)5文字以下で入力してください。");
                _vesselCdBackColor = DefaultColor.ErrorColor;
            }

            if (_portSchedule.ShippingCd == null)
            {
                _errorMessages.Add("「船社」を選択してください。");
                _shippingCdBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.ImpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸入VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _impVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.ExpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸出VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _expVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.OperatorImpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸入航海次数」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _operatorImpVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.OperatorExpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸出航海次数」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _operatorExpVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!IsEditMode())
            {
                if (await MstPortScheduleQueryService.ContainsSameVesselCdOfImpVoyageNoAsync(_portSchedule.VesselCd, _portSchedule.ImpVoyageNo))
                    _errorMessages.Add("既に同じ本船、輸入VOYが登録されています。");

                if (await MstPortScheduleQueryService.ContainsSameVesselCdOfExpVoyageNoAsync(_portSchedule.VesselCd, _portSchedule.ExpVoyageNo))
                    _errorMessages.Add("既に同じ本船、輸出VOYが登録されています。");
            }

            if (!String.IsNullOrWhiteSpace(_portSchedule.PortOfCallCd) && !_msmPorts.HasMsmPort(_portSchedule.PortOfCallCd))
            {
                _portOfCallCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「寄港地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_portSchedule.PriorPortCd) && !_msmPorts.HasMsmPort(_portSchedule.PriorPortCd))
            {
                _priorPortCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「前港」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_portSchedule.NextPortCd) && !_msmPorts.HasMsmPort(_portSchedule.NextPortCd))
            {
                _nextPortCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「次港」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_portSchedule.StartBit.MatchesBitFormat())
                _errorMessages.Add("「開始BIT」は0以上99999以下の整数(半角)で入力してください。");

            if (!_portSchedule.EndBit.MatchesBitFormat())
                _errorMessages.Add("「終了BIT」は0以上99999以下の整数(半角)で入力してください。");

            if (_portSchedule.Eta == null)
                _errorMessages.Add("「ETA」を選択してください。");

            if (_portSchedule.Etd == null)
                _errorMessages.Add("「ETD」を選択してください。");

            if (!_portSchedule.Remarks.MatchesRemarksFormat())
                _errorMessages.Add("「Remarks」は100文字以下で入力してください。");
        }

        private void ResetInputErrors()
        {
            _vesselCdBackColor = DefaultColor.BackColor;
            _shippingCdBackColor = DefaultColor.BackColor;
            _operatorImpVoyageNoBackColor = DefaultColor.BackColor;
            _operatorExpVoyageNoBackColor = DefaultColor.BackColor;
            _impVoyageNoBackColor = DefaultColor.BackColor;
            _expVoyageNoBackColor = DefaultColor.BackColor;
            _portOfCallCdBackColor = DefaultColor.BackColor;
            _priorPortCdBackColor = DefaultColor.BackColor;
            _nextPortCdBackColor = DefaultColor.BackColor;
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.VesselCd))
                return $"background-color:{_vesselCdBackColor};";

            var vesselColor = _msmVessels.GetSelectedVesselColor(_portSchedule.VesselCd);
            return vesselColor;
        }
    }
}

