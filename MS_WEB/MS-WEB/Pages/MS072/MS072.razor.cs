using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS072
{
    public partial class MS072 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS072;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortCommandService MsmPortCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS072> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<PortDataForGridView> _portGridViewDataList = new();
        private List<MsmPort> _msmPortList = new();
        private List<string> _errorMessageList = new();
        private HashSet<PortDataForGridView> _selectedPortList = new();

        private PortDataForGridView _editedPortData = new();
        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private string _userName = "";
        private string _portCdBackColor = "";
        private string _portNmBackColor = "";
        private string _unLocodeBackColor = "";
        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;
        private readonly char[] _initials = Enumerable.Range('A', 26).Select(x => (char)x).ToArray();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestPortDataAsync();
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
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async Task LoadLatestPortDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestPortDataAsync));
            try
            {
                await LoadCurrentMasterDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestPortDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmPortList = await MsmPortQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                _portGridViewDataList = _msmPortList
                    .Select(x => new PortDataForGridView(x))
                    .ToList();

                if (IsSelectingOnePort())
                {
                    var selectedPort = _selectedPortList.First();
                    _selectedPortList = _portGridViewDataList
                        .Where(msmPort => msmPort.PortCd == selectedPort.PortCd)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _editedPortData = new();
                _selectedPortList = new();
                await LoadLatestPortDataAsync();

                if (_errorMessageList.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RedisplayButton_OnClickAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedPortData = new();
                    ResetInputErrors();
                    _crudMode = CrudMode.Create;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
        }

        private async Task ShowEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowEditModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingPorts())
                    return;

                if (!IsSelectingOnePort())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedPortData = _selectedPortList.First().Clone();

                await Task.Run(() =>
                {
                    ResetInputErrors();
                    _crudMode = CrudMode.Update;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowEditModalButton_OnClickAsync));
        }

        private async Task ShowDeletePopupDialogButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
            try
            {
                if (!IsSelectingPorts())
                    return;

                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                    _crudMode = CrudMode.Delete;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
        }

        private async Task EditCancelbutton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditCancelbutton_OnClickAsync));
            try
            {
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(EditCancelbutton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedPortList = new();

                if (IsSelectingPorts())
                    _editedPortData = _selectedPortList.FirstOrDefault().Clone();

                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _crudMode = CrudMode.Read;
                    _showsModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var portToSave = _editedPortData.ConvertToMsmPort(_userName);
                await MsmPortCommandService.SaveAsync(portToSave);

                _selectedPortList = new();
                _selectedPortList.Add(_editedPortData);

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

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesForDeleteButton_OnClickAsync));
            try
            {
                var deletePortList = _selectedPortList
                    .Select(port => port.ConvertToMsmPort(_userName))
                    .ToList();

                _errorMessageList.Clear();
                await MsmPortCommandService.DeleteAsync(deletePortList);

                _editedPortData = new();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。"); ;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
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
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await LoadLatestPortDataAsync();
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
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

        private void ResetInputErrors()
        {
            _portCdBackColor = DefaultColor.BackColor;
            _portNmBackColor = DefaultColor.BackColor;
            _unLocodeBackColor = DefaultColor.BackColor;
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedPortData.PortCd.MatchesPortCdFormat())
                {
                    _portCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「PORTコード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)5文字以下で入力してください。");
                }

                if (_crudMode == CrudMode.Create)
                {
                    if (await MsmPortQueryService.HasSamePortAsync(_editedPortData.PortCd))
                    {
                        _portCdBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("既に同じPORTコードが登録されています。");
                    }
                }

                if (!_editedPortData.PortNm.MatchesPortNmFormat())
                {
                    _portNmBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「PORT名」は20文字以下で入力してください。");
                }

                if (!_editedPortData.UnLocode.MatchesUnLocodeFormat())
                {
                    _unLocodeBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「UN/LOCODE」は5文字以下で入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private bool IsSelectingPorts()
        {
            return _selectedPortList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOnePort()
        {
            return _selectedPortList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedPortDataCountLabel
            => $"選択中：{_selectedPortList.Count}/{_portGridViewDataList.Count}";

        private string GetSelectedRowStyle(PortDataForGridView portData, int rowIndex)
        {
            return _selectedPortList.Contains(portData) ? ListStyle.Row.Selected : "";
        }

        private Func<PortDataForGridView, string> _portDataCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private async Task FilterPortsButton_OnClickAsync(char? initial)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await RedisplayButton_OnClickAsync();
                _portGridViewDataList = FilterPortsByInitial(initial);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private List<PortDataForGridView> FilterPortsByInitial(char? initial)
        {
            List<PortDataForGridView> ports = new();

            if (initial is null)
                ports = _portGridViewDataList
                    .Where(p => !_initials.Contains(p.PortCd.FirstOrDefault()))
                    .ToList();
            else
                ports = _portGridViewDataList
                    .Where(p => p.PortCd.StartsWith((char)initial))
                    .ToList();

            return ports.OrderBy(p => p.PortCd).ToList();
        }
    }
}
