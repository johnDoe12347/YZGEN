using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS089
{
    public partial class MS089 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS089;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteCommandService MsmRouteCommandService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService msmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS089> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private HashSet<RouteDataForGridView> _selectedRouteList = new();
        private List<MsmRoute> _msmRouteList = new();
        private List<RouteDataForGridView> _routeGirdViewDataList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmOperator> _msmOperatorList = new();
        private List<string> _errorMessageList = new();
        private User _user = new();

        private RouteDataForGridView _editedRouteData = new();
        private CrudMode _crudMode = CrudMode.Read;

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;
        private string _userName = "";
        private string _routeCdBackColor = "";
        private string _routeNmBackColor = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestRouteDataAsync();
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

        private async ValueTask LoadLatestRouteDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestRouteDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestRouteDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmRouteList = await MsmRouteQueryService.FetchAllAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmOperatorList = await msmOperatorQueryService.FetchAllAsync();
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
            List<RouteDataForGridView> routeDataForGridViewList = new List<RouteDataForGridView>();
            try
            {
                _selectedRouteList = new List<RouteDataForGridView>().ToHashSet();
                foreach (var route in _msmRouteList)
                {
                    var shippingLine = _msmShippingLineList.FindByShippingCd(route.ShippingCd);
                    RouteDataForGridView routeDataForView = new RouteDataForGridView(route, shippingLine);
                    routeDataForGridViewList.Add(routeDataForView);
                }

                if (_editedRouteData.RoutesCd != null)
                {
                    _selectedRouteList = routeDataForGridViewList
                        .Where(msmRoute => msmRoute.RoutesCd == _editedRouteData.RoutesCd)
                        .ToHashSet();
                }

                _routeGirdViewDataList = routeDataForGridViewList;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                routeDataForGridViewList = null;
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

                _editedRouteData = new RouteDataForGridView();
                await LoadLatestRouteDataAsync();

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
                    _editedRouteData = new RouteDataForGridView();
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
                if (!IsSelectingRoutes())
                    return;

                if (!IsSelectingOneRoute())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedRouteData = _selectedRouteList.FirstOrDefault().Clone();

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
                if (!IsSelectingRoutes())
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

        private async Task CloseDialog()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialog));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedRouteList = new();

                if (IsSelectingRoutes())
                    _editedRouteData = _selectedRouteList.FirstOrDefault().Clone();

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
            Logger.WriteMethodFinished(_userName, nameof(CloseDialog));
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
                await SaveMsmRouteAsyncAsync();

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
                await DeleteMsmRoutesAsync();

                _editedRouteData = new RouteDataForGridView();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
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

                await LoadLatestRouteDataAsync();
                await CloseDialog();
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

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedRouteData.RoutesCd.MatchesRouteCdFormat())
                {
                    _errorMessageList.Add("「航路コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)10文字以下で入力してください。");
                    _routeCdBackColor = DefaultColor.ErrorColor;
                }

                if (_crudMode == CrudMode.Create)
                {
                    if (await MsmRouteQueryService.HasSameRouteAsync(_editedRouteData.RoutesCd))
                    {
                        _errorMessageList.Add("既に同じ航路コードが登録されています。");
                        _routeCdBackColor = DefaultColor.ErrorColor;
                    }
                }

                if (!_editedRouteData.RoutesNm.MatchesRoutesNmFormat())
                {
                    _routeNmBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「航路名」は20文字以下で入力してください。");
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
            _routeCdBackColor = DefaultColor.BackColor;
            _routeNmBackColor = DefaultColor.BackColor;
        }

        private void SelectBoxOperatorCd_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxOperatorCd_OnChange));
            try
            {
                if (e == null)
                    return;

                _editedRouteData.OperatorCd = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxOperatorCd_OnChange));
        }

        private bool IsSelectingRoutes()
        {
            return _selectedRouteList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneRoute()
        {
            return _selectedRouteList?.Count(x => x is not null) == 1;
        }

        private async ValueTask SaveMsmRouteAsyncAsync()
        {
            MsmRoute routeToSave = _editedRouteData.ConvertToMsmRoute();
            routeToSave.LastUpdatedByCd = _userName;
            await MsmRouteCommandService.SaveAsync(routeToSave);
        }

        private async ValueTask DeleteMsmRoutesAsync()
        {
            var deleteRouteList = _selectedRouteList
                    .Select(route => route.ConvertToMsmRoute())
                    .ToList();

            foreach (var route in deleteRouteList)
                route.LastUpdatedByCd = _userName;

            await MsmRouteCommandService.DeleteAsync(deleteRouteList);
        }

        private string GetSelectedRouteDataRowStyle(RouteDataForGridView routeData, int rowIndex)
        {
            return _selectedRouteList.Contains(routeData) ? ListStyle.Row.Selected : "";
        }

        private Func<RouteDataForGridView, string> _shippingCdColorCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.ShippingLineTextColor) ? DefaultColor.TextColor : x.ShippingLineTextColor;
            var backColor = string.IsNullOrWhiteSpace(x.ShippingLineBackColor) ? DefaultColor.BackColor : x.ShippingLineBackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<RouteDataForGridView, string> _textCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private string CurrentSelectedContainerDataCountLabel
          => $"選択中：{_selectedRouteList.Count}/{_routeGirdViewDataList.Count}";
    }
}
