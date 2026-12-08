using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS195
{
    public partial class MS195 : ComponentBase
    {
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IBlSplitTransactionService BlNoSplitTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS195> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int BlId { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private HashSet<BlSplitDataForView.FGContainer> _selectedOriginalContainerList = new();
        private List<BlSplitDataForView> _splitedBlList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<string> _errorMessageList = new();

        private BlSplitDataForView _originalBlData = new();
        private MstBl _mstBl = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd = "";
        private int _totalSplitedBl = 1;
        private int _currentSelectedIdForSplitedBl = 0;

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedOriginalContainerList.Count}/{_originalBlData.FGContainerList.Count}";

        private string GetSelectedRowStyle(BlSplitDataForView.FGContainer selectedContainer, int rowIndex)
        {
            if (_selectedOriginalContainerList.Contains(selectedContainer))
                return ListStyle.Row.Selected;
            else
                return "";
        }

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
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
                _mstContainerList = _mstBl.Containers;
                _mstContainerList = _mstContainerList.OrderBy(c => c.ContainerNo).ThenBy(c => c.ContainerSize).ThenBy(c => c.ContainerType).ToList();

                _originalBlData = new BlSplitDataForView(_mstBl, _mstContainerList, _userName);

                InitialsSetupForOneEmtpySplitedBl();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void InitialsSetupForOneEmtpySplitedBl()
        {
            Logger.WriteMethodStarted(_userName, nameof(InitialsSetupForOneEmtpySplitedBl));
            try
            {
                _splitedBlList.Clear();
                _splitedBlList.Add(new BlSplitDataForView());

                _splitedBlList.First().Id = _totalSplitedBl;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InitialsSetupForOneEmtpySplitedBl));
        }

        private async Task AddSplitedBlButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(AddSplitedBlButton_OnClick));
            try
            {
                _splitedBlList.Add(new BlSplitDataForView());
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
                if (CheckedSplitedBlListCount())
                {
                    int indexToDelete = _splitedBlList.FindIndex(splitedBl => splitedBl.Id == _currentSelectedIdForSplitedBl);

                    var deleteSplitedBl = _splitedBlList[indexToDelete].FGContainerList;

                    if (indexToDelete >= 0)
                    {
                        _splitedBlList.RemoveAt(indexToDelete);
                        _currentSelectedIdForSplitedBl = 0;
                    }

                    _originalBlData.FGContainerList.AddRange(deleteSplitedBl);
                    _originalBlData.FGContainerList = _originalBlData.FGContainerList
                        .OrderBy(c => c.ContainerNo)
                        .ThenBy(c => c.ContainerSize)
                        .ThenBy(c => c.ContainerType)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteSplitedBlButton_OnClick));
        }

        private bool CheckedSplitedBlListCount()
        {
            return _splitedBlList.Count() > 1 && _currentSelectedIdForSplitedBl > 0;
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
                            _splitedBlList[indexForAdd].FGContainerList = new List<BlSplitDataForView.FGContainer>();

                        _splitedBlList[indexForAdd].FGContainerList.Add(originalContainer);
                        _splitedBlList[indexForAdd].FGContainerList = _splitedBlList[indexForAdd].FGContainerList.OrderBy(c => c.ContainerNo).ThenBy(c => c.ContainerSize).ThenBy(c => c.ContainerType).ToList();

                        _originalBlData.FGContainerList.Remove(originalContainer);
                    }

                    _selectedOriginalContainerList = new();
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
                await BlNoSplitTransactionService.MS195SaveSplitedBlAsync(_originalBlData, _splitedBlList, _operatorCd);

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
                    if (string.IsNullOrEmpty(splitedContainer.BlNo))
                        return;

                    if (_splitedBlList.MS195HasSameBlNo(splitedContainer.BlNo))
                    {
                        splitedContainer.BlNoBackgroundColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("BL分割後に同じB/L No.が存在します。");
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

        private async ValueTask CheckForBlInfo()
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckForBlInfo));
            try
            {

                if (!await MstBlQueryService.HasSameBlAsync(_originalBlData.BlId, _operatorCd, _originalBlData.UpdateDt))
                    _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

                foreach (var splitedBl in _splitedBlList)
                {
                    if (!splitedBl.BlNo.MatchBlNoCdFormat())
                    {
                        _errorMessageList.Add("「新しいB/L No.」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");
                        splitedBl.BlNoBackgroundColor = DefaultColor.ErrorColor;
                    }
                    else if (await MstBlQueryService.HasSameBlAsync(splitedBl.BlNo, _operatorCd))
                    {
                        _errorMessageList.Add("「B/L No.」が重複する");
                        splitedBl.BlNoBackgroundColor = DefaultColor.ErrorColor;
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
        }

        private async ValueTask CloseDialog()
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

        private bool IsSelectingContainerInformation()
        {
            return _selectedOriginalContainerList?.Any(x => x is not null) ?? false;
        }

        private bool IsSplitCountGreaterThanOne()
        {
            return _splitedBlList.Count > 1 ? true : false;
        }

        private bool IsBlSplitNotChosen()
        {
            int indexToDelete = _splitedBlList.FindIndex(splitedBl => splitedBl.Id == _currentSelectedIdForSplitedBl);
            return indexToDelete >= 0 ? true : false;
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
