using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS007
{
    public partial class MS007 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS007;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IBlCombineTransactionService BlCombineTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS007> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public List<string> BlIdList { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<string> _errorMessageList = new();
        private List<BlDataForGridView> _blGridViewDataList = new();
        private List<MsmCommon> _msmCommonList = new();
        private List<MstBl> _mstBlList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();

        private BlDataForGridView _combinedBl = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd;
        private string _blNoBackgroundColor = "";
        private string _cargoWeightBackgroundColor = "";
        private string _measurementBackgroundColor = "";
        private string _quantityBackgroundColor = "";
        private string _packageCdBackgroundColor = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();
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

        private async Task LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                //var blIdList = BlIdList?.Split(',') ?? Enumerable.Empty<string>();
                var blIdList = BlIdList;
                _mstBlList = await MstBlQueryService.FetchByBlIdListAsync(blIdList);
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmCommonList = await MsmCommonQueryService.FetchPackagesAsync();
                CreateDisplayData(_mstBlList, _msmShippingLineList);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void CreateDisplayData(List<MstBl> mstBlList, List<MsmShippingLine> msmShippingLineList)
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                foreach (var blData in mstBlList)
                {
                    var shippingLine = msmShippingLineList.FindByShippingCd(blData.ShippingCd);

                    BlDataForGridView blForGridView = new BlDataForGridView(blData, shippingLine);

                    _blGridViewDataList.Add(blForGridView);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private void SelectBoxPackageCd_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxPackageCd_OnChange));
            try
            {
                if (e == null)
                    return;

                _combinedBl.PackageCd = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxPackageCd_OnChange));
        }

        private async Task CloseDialog()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialog));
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
            Logger.WriteMethodFinished(_userName, nameof(CloseDialog));
        }

        public async Task SaveButton_OnClickAsync()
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _combinedBl.LastUpdatedByCd = "Test";
                _combinedBl.BlId = _blGridViewDataList[0].BlId;
                await BlCombineTransactionService.RegisterCombinedBlAsync(_blGridViewDataList, _combinedBl, _operatorCd);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;

                if (_errorMessageList.Any())
                {
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    _errorMessageList.Clear();
                    return;
                }

                await CloseDialog();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
            try
            {
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;

                if (_errorMessageList.Any())
                {
                    Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
                    _errorMessageList.Clear();
                    return;
                }

                await CloseDialog();
                await OnSaved!.InvokeAsync(0);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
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

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (_blGridViewDataList.Any())
                {
                    foreach (var blInfo in _blGridViewDataList)
                    {
                        var blInfoList = await MstBlQueryService.FetchByBlIdAndOperatorCdAndUpdateDtAsync(blInfo.BlId, _operatorCd, blInfo.UpdateDt);
                        if (blInfoList == null || blInfoList.Count != 1)
                        {
                            _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                            break;
                        }
                    }
                }

                if (!_combinedBl.BlNo.MatchBlNoFormat())
                {
                    _errorMessageList.Add("「新しいB/L番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");
                    _blNoBackgroundColor = DefaultColor.ErrorColor;
                }
                else
                {
                    if (await MstBlQueryService.IsNewBlNoAlreadyExistAsync(_combinedBl.BlNo, _operatorCd))
                    {
                        _errorMessageList.Add("「B/L NO」が重複するため、保存できません。");
                        _blNoBackgroundColor = DefaultColor.ErrorColor;
                    }
                }

                if (!_combinedBl.CargoWeight.MatchesRequiredCargoWeightFormat())
                {
                    _errorMessageList.Add("「重量(C/W)」は1以上999999以下の整数(半角)で入力してください。");
                    _cargoWeightBackgroundColor = DefaultColor.ErrorColor;
                }

                if (!_combinedBl.Measurement.MatchesRequiredMeasurementFormat())
                {
                    _errorMessageList.Add("「容積」は1以上99999以下の整数(半角)で入力してください。");
                    _measurementBackgroundColor = DefaultColor.ErrorColor;
                }

                if (!_combinedBl.Quantity.MatchesRequiredQuantityFormat())
                {
                    _errorMessageList.Add("「個数」は0以上999999999以下の整数(半角)で入力してください。");
                    _quantityBackgroundColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_combinedBl.PackageCd))
                {
                    _errorMessageList.Add("「単位」が選択されていません。");
                    _packageCdBackgroundColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void ResetInputErrors()
        {
            _blNoBackgroundColor = DefaultColor.BackColor;
            _cargoWeightBackgroundColor = DefaultColor.BackColor;
            _measurementBackgroundColor = DefaultColor.BackColor;
            _quantityBackgroundColor = DefaultColor.BackColor;
            _packageCdBackgroundColor = DefaultColor.BackColor;
        }
    }
}
