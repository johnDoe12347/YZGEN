using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS006
{
    public partial class MS006 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS006;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IBlSplitTransactionService BlNoSplitTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS006> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int BlId { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<BlDataForView.FGContainer> _selectedOriginalContainerList;
        private List<BlDataForView> _splitedBlList = new();
        private List<string> _errorMessageList = new();

        private BlDataForView _originalBlData = new();
        private MstBl _mstBl = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd = "";
        private int _totalSplitedBl = 1;
        private int _currentSelectedIdForSplitedBl = 0;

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

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _mstBl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(BlId, _operatorCd);
                _originalBlData = new BlDataForView(_mstBl);

                InitialsSetupForTwoEmtpySplitedBl();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void InitialsSetupForTwoEmtpySplitedBl()
        {
            Logger.WriteMethodStarted(_userName, nameof(InitialsSetupForTwoEmtpySplitedBl));
            try
            {
                _splitedBlList.Clear();
                _splitedBlList.Add(new BlDataForView());
                _splitedBlList.Add(new BlDataForView());

                _splitedBlList[0].Id = _totalSplitedBl;
                _totalSplitedBl = _totalSplitedBl + 1;
                _splitedBlList[1].Id = _totalSplitedBl;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InitialsSetupForTwoEmtpySplitedBl));
        }

        private async Task AddSplitedBlButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(AddSplitedBlButton_OnClick));
            try
            {
                _splitedBlList.Add(new BlDataForView());
                _totalSplitedBl = _totalSplitedBl + 1;
                _splitedBlList[_splitedBlList.Count() - 1].Id = _totalSplitedBl;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddSplitedBlButton_OnClick));
        }

        private async Task DeleteSplitedBlButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteSplitedBlButton_OnClick));
            try
            {
                if (_splitedBlList.Count() > 2 && _currentSelectedIdForSplitedBl > 0)
                {
                    int indexToDelete = _splitedBlList.FindIndex(splitedBl => splitedBl.Id == _currentSelectedIdForSplitedBl);

                    if (indexToDelete >= 0)
                    {
                        _splitedBlList.RemoveAt(indexToDelete);
                        _currentSelectedIdForSplitedBl = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteSplitedBlButton_OnClick));
        }

        private async Task SelectBlPanel_OnClick(int id)
        {
            _currentSelectedIdForSplitedBl = id;
        }

        public async Task SplitContainerForSplitedBl_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(SplitContainerForSplitedBl_OnClick));
            try
            {
                _errorMessageList.Clear();

                if (_currentSelectedIdForSplitedBl == 0)
                {
                    _errorMessageList.Add("分割先BLを選択してください。");
                    Logger.WriteMethodFinished(_userName, nameof(SplitContainerForSplitedBl_OnClick));
                    return;
                }

                foreach (var splitedContainer in _splitedBlList)
                {
                    foreach (var originalContainer in _selectedOriginalContainerList)
                    {
                        if (splitedContainer.FGContainerList != null && splitedContainer.FGContainerList.Contains(originalContainer))
                        {
                            _errorMessageList.Add("既に選択されています。");
                            Logger.WriteMethodFinished(_userName, nameof(SplitContainerForSplitedBl_OnClick));
                            return;
                        }
                    }
                }

                int indexForAdd = _splitedBlList.FindIndex(splitedBl => splitedBl.Id == _currentSelectedIdForSplitedBl);

                if (indexForAdd >= 0)
                {
                    foreach (var originalContainer in _selectedOriginalContainerList)
                    {
                        if (_splitedBlList[indexForAdd].FGContainerList == null)
                            _splitedBlList[indexForAdd].FGContainerList = new List<BlDataForView.FGContainer>();

                        _splitedBlList[indexForAdd].PackageCd = _originalBlData.PackageCd;
                        _splitedBlList[indexForAdd].FGContainerList.Add(originalContainer);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SplitContainerForSplitedBl_OnClick));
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
                await BlNoSplitTransactionService.SaveSplitedBlAsync(_originalBlData, _splitedBlList, _operatorCd);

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

                await CheckForBlInfo();
                CheckAllOriginalContainerIsSplited();
                CheckForDuplicateBlNo();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void CheckForDuplicateBlNo()
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckForDuplicateBlNo));
            try
            {
                foreach (var splitedContainer in _splitedBlList)
                {
                    if (_splitedBlList.HasSameBlNo(splitedContainer.BlNo))
                    {
                        splitedContainer.BlNoBackgroundColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("BL分割後に同じB/L NOが存在します。");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckForDuplicateBlNo));
        }

        private void CheckAllOriginalContainerIsSplited()
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckAllOriginalContainerIsSplited));
            try
            {
                bool hasSameContainer;
                foreach (var originalContainer in _originalBlData.FGContainerList)
                {
                    hasSameContainer = false;
                    foreach (var splitedContainer in _splitedBlList)
                    {
                        if (splitedContainer.FGContainerList != null && splitedContainer.FGContainerList.Contains(originalContainer))
                        {
                            hasSameContainer = true;
                            break;
                        }
                    }

                    if (hasSameContainer == false)
                        _errorMessageList.Add("コンテナNO「" + originalContainer.ContainerNo + "」が分割後に存在しません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckAllOriginalContainerIsSplited));
        }

        private async ValueTask CheckForBlInfo()
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckForBlInfo));
            try
            {
                int? totalCargoWeight = 0;
                int? totalMeasurement = 0;
                long totalQuantity = 0;

                if (!await MstBlQueryService.HasSameBlAsync(_originalBlData.BlId, _operatorCd, _originalBlData.UpdateDt))
                    _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

                foreach (var splitedBl in _splitedBlList)
                {
                    if (!splitedBl.BlNo.MatchBlNoCdFormat())
                    {
                        _errorMessageList.Add("「新しいB/L番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");
                        splitedBl.BlNoBackgroundColor = DefaultColor.ErrorColor;
                    }
                    else
                    {
                        if (await MstBlQueryService.HasSameBlAsync(splitedBl.BlNo, _operatorCd))
                            _errorMessageList.Add("「B/L NO」が重複する");
                    }

                    if (!splitedBl.CargoWeight.MatchesOptionalCargoWeightFormat())
                    {
                        _errorMessageList.Add("「重量(C/W)」は1以上999999以下の整数(半角)で入力してください。");
                        splitedBl.CargoWeightBackgroundColor = DefaultColor.ErrorColor;
                    }
                    else
                    {
                        totalCargoWeight = totalCargoWeight + splitedBl.CargoWeight;
                    }

                    if (!splitedBl.Measurement.MatchesOptionalMeasurementFormat())
                    {
                        _errorMessageList.Add("「容積」は1以上99999以下の整数(半角)で入力してください。");
                        splitedBl.MeasurementBackgroundColor = DefaultColor.ErrorColor;
                    }
                    else
                    {
                        totalMeasurement = totalMeasurement + splitedBl.Measurement;
                    }

                    if (!splitedBl.Quantity.MatchesOptionalQuantityFormat())
                    {
                        _errorMessageList.Add("「個数」は0以上999999999以下の整数(半角)で入力してください。");
                        splitedBl.QuantityBackgroundColor = DefaultColor.ErrorColor;
                    }
                    else
                    {
                        totalQuantity = totalQuantity + Convert.ToInt32(splitedBl.Quantity);
                    }

                    if (splitedBl.FGContainerList.Any())
                    {
                        foreach (var containerInfo in splitedBl.FGContainerList)
                        {
                            if (!await MstContainerQueryService.HasSameContainerAsync(containerInfo.ContainerInfoId, _operatorCd, containerInfo.UpdateDt))
                            {
                                _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                                break;
                            }
                        }
                    }
                    else
                    {
                        _errorMessageList.Add("分割後のB/Lにコンテナがありません。");
                    }
                }

                if (totalCargoWeight != _originalBlData.CargoWeight)
                {
                    _errorMessageList.Add("分割前と分割後の重量(C/W)(合計)が一致していません。");
                    _splitedBlList.All(blSplit => { blSplit.CargoWeightBackgroundColor = DefaultColor.ErrorColor; return true; });
                }

                if (totalMeasurement != _originalBlData.Measurement)
                {
                    _errorMessageList.Add("分割前と分割後の容積(合計)が一致していません。");
                    _splitedBlList.All(blSplit => { blSplit.MeasurementBackgroundColor = DefaultColor.ErrorColor; return true; });
                }

                if (totalQuantity != Convert.ToInt32(_originalBlData.Quantity))
                {
                    _errorMessageList.Add("分割前と分割後の個数(合計)が一致していません。");
                    _splitedBlList.All(blSplit => { blSplit.QuantityBackgroundColor = DefaultColor.ErrorColor; return true; });
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckForBlInfo));
        }

        private void ResetInputErrors()
        {
            _splitedBlList.All(splitedBl => { splitedBl.BlNoBackgroundColor = DefaultColor.BackColor; return true; });
            _splitedBlList.All(splitedBl => { splitedBl.CargoWeightBackgroundColor = DefaultColor.BackColor; return true; });
            _splitedBlList.All(splitedBl => { splitedBl.MeasurementBackgroundColor = DefaultColor.BackColor; return true; });
            _splitedBlList.All(splitedBl => { splitedBl.QuantityBackgroundColor = DefaultColor.BackColor; return true; });
        }

        private async Task CloseDialog()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialog));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialog));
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
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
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
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
                    return;
                }

                await CloseDialog();
                await OnSaved!.InvokeAsync(BlId);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }
    }
}
