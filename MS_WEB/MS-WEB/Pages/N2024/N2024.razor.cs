using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.N2024
{
    public partial class N2024 : ComponentBase
    {
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public ICyaTransactionService CyaTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N2024> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int ContainerInfoId { get; set; } = 0;
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<string> _tempDsFlgList = new();
        private List<string> _errorMessages = new();

        private CyaViewModel _cyaViewModel = new();
        private User _user = new();

        private string _operatorCd;
        private string _userName = "";
        private string _exportDateTime = "";
        private string _govermentOfficeBackColor = DefaultColor.BackgroundColor;
        private string _deliveryDateBackColor = DefaultColor.BackgroundColor;
        private string _deliveryTimeBackColor = DefaultColor.BackgroundColor;
        private string _loadingVesselBackColor = DefaultColor.BackgroundColor;
        private string _voyageNumberBackColor = DefaultColor.BackgroundColor;
        private string _containerDisplayBackColor = DefaultColor.BackgroundColor;
        private string _containerIdentificationBackColor = DefaultColor.BackgroundColor;
        private string _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _deliveryTimeTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisableItem = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await LoadCurrentMasterDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ResetInputErrors();
                Validate();

                if (_errorMessages.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsCya = _cyaViewModel.ConvertToMstNaccsCya();
                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdOperatorCdAsync(ContainerInfoId, _operatorCd);
                await CyaTransactionService.SaveCyaInformationAsync(naccsCya, mstContainer);

                _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                _isDisableItem = true;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdOperatorCdAsync(ContainerInfoId, _operatorCd);

                if (mstContainer == null)
                    return;

                var mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(mstContainer.PortScheduleId.GetValueOrDefault(), _operatorCd);
                var naccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(mstContainer.ContainerSize, mstContainer.ContainerType, mstContainer.ContainerHeight);
                var shippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd);

                var impNo = 1;
                var expNo = 2;

                var mstBl = new MstBl();
                var mstBooking = new MstBooking();
                var ctstWorkResult = new CtstWorkResult();
                var tempDsFlg = "";

                if (mstContainer.ImpOrExp == impNo)
                {
                    mstBl = mstContainer.Bls.FirstOrDefault();
                    ctstWorkResult = await CtstWorkResultQueryService.FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAsync(mstContainer.ContainerNo, mstContainer.VesselCd, mstContainer.VoyageNo);
                    _tempDsFlgList.Add("23");
                    tempDsFlg = mstBl.OnceLandFlg == 1 ? "28" : "23";
                }

                else if (mstContainer.ImpOrExp == expNo)
                {
                    mstBooking = await MstBookingQueryService.FetchByBookingCdAndOperatorCdAsync(mstContainer.BookingId.GetValueOrDefault(), _operatorCd);
                    ctstWorkResult = await CtstWorkResultQueryService.FetchExportContainerByContainerNoVesselCdAndExpVoyageNoAsync(mstContainer.ContainerNo, mstContainer.VesselCd, mstContainer.VoyageNo);
                    _tempDsFlgList.Add("22");

                    tempDsFlg = mstBooking.OnceLandFlg == 1 ? "28" : "22";
                }

                _tempDsFlgList.Add("28");

                _cyaViewModel = new CyaViewModel(mstContainer, mstPortschedule, mstBl, mstBooking, ctstWorkResult, naccsTypeChange, shippingLine, _operatorCd);
                _cyaViewModel.TempDsFlg = tempDsFlg;

                if (_cyaViewModel?.DeliveryDate != null)
                    _deliveryDateTextColor = DefaultColor.TextColor;

                if (_cyaViewModel?.DeliveryTime != null)
                    _deliveryTimeTextColor = DefaultColor.TextColor;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_cyaViewModel.DeliveryDate == null || _cyaViewModel.DeliveryTime == null)
                    _errorMessages.Add("必須項目[搬入日時 ＊]が入力されていません。");

                if (_cyaViewModel.DeliveryDate == null)
                    _deliveryDateBackColor = DefaultColor.ErrorColor;

                if (_cyaViewModel.DeliveryTime == null)
                    _deliveryTimeBackColor = DefaultColor.ErrorColor;

                if (_cyaViewModel.DeliveryDate != null && _cyaViewModel.DeliveryDate.Value.Date > DateTime.Now.Date)
                {
                    _deliveryDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("日付項目[搬入日時＊]が正しくありません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputErrors()
        {
            _deliveryDateBackColor = DefaultColor.BackgroundColor;
            _deliveryTimeBackColor = DefaultColor.BackgroundColor;
            _loadingVesselBackColor = DefaultColor.BackgroundColor;
            _voyageNumberBackColor = DefaultColor.BackgroundColor;
            _containerDisplayBackColor = DefaultColor.BackgroundColor;
            _containerIdentificationBackColor = DefaultColor.BackgroundColor;
        }

        private async Task DeliveryDate_OnChangeAsync(ChangeEventArgs e)
        {
            _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;
            _cyaViewModel.DeliveryDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _cyaViewModel.DeliveryDate = Convert.ToDateTime(e.Value);
            _deliveryDateTextColor = DefaultColor.TextColor;
        }

        private async Task DeliveryTime_OnChangeAsync(ChangeEventArgs e)
        {
            _deliveryTimeTextColor = DefaultColor.DateEmptyTextColor;
            _cyaViewModel.DeliveryTime = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _cyaViewModel.DeliveryTime = Convert.ToDateTime(e.Value);
            _deliveryTimeTextColor = DefaultColor.TextColor;
        }
    }
}
