using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared;
using Radzen;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS070
{
    public partial class MS070 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS070;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselCommandService MsmVesselCommandService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS070> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmVessel> _msmVesselList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<VesselDataForGridView> _vesselGridViewDataList = new();
        private HashSet<VesselDataForGridView> _selectedVesselList = new();
        private List<string> _errorMessageList = new();

        private MsmVessel _msmVessel = new();
        private VesselDataForGridView _editedVesselData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _operatorCd = "";
        private string _vesselCdBackColor = "";
        private string _vesselNmJpnBackColor = "";
        private string _vesselNmEngBackColor = "";
        private string _vesselRnEngBackColor = "";
        private string _callSignBackColor = "";
        private string _imoNoBackColor = "";
        private string _nationalityBackColor = "";
        private string _lengthBackColor = "";
        private string _bowToBridgeBackColor = "";
        private string _grossTonnageBackColor = "";
        private string _pureTonnageBackColor = "";

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;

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
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task LoadLatestVesselDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestVesselDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestVesselDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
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
                var vesselDataForGridViewsList = new List<VesselDataForGridView>();
                _msmVesselList.Sort((c1, c2) => c1.VesselCd.CompareTo(c2.VesselCd));
                foreach (var vessel in _msmVesselList)
                {
                    var shippingLine = _msmShippingLineList.FindByShippingCd(vessel.ShippingCd);
                    var vesselDataForView = new VesselDataForGridView(vessel, shippingLine);
                    vesselDataForGridViewsList.Add(vesselDataForView);
                }
                _vesselGridViewDataList = vesselDataForGridViewsList;

                if (IsSelectingOneVessel())
                {
                    var selectedVessel = _selectedVesselList.First();
                    _selectedVesselList = _vesselGridViewDataList
                        .Where(x => x.VesselCd == selectedVessel.VesselCd)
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

                _editedVesselData = new();
                _selectedVesselList = new();
                await LoadLatestVesselDataAsync();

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
                    _editedVesselData = new VesselDataForGridView();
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
                if (!IsSelectingVessels())
                    return;

                if (!IsSelectingOneVessel())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedVesselData = _selectedVesselList.First().Clone();
                ResetInputErrors();
                _crudMode = CrudMode.Update;
                _showsModal = true;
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
                if (!IsSelectingVessels())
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

        private async Task EditCancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditCancelButton_OnClickAsync));
            try
            {
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(EditCancelButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedVesselList = new();

                if (IsSelectingVessels())
                    _editedVesselData = _selectedVesselList.FirstOrDefault().Clone();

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
                await ValidateEditedVesselsAsync();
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
                var vesselToSave = _editedVesselData.ConvertToMsmVessel(_userName);
                await MsmVesselCommandService.SaveAsync(vesselToSave);

                _selectedVesselList = new();
                _selectedVesselList.Add(_editedVesselData);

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
                var deleteVesselList = _selectedVesselList
                    .Select(vessel => vessel.ConvertToMsmVessel(_userName))
                    .ToList();

                _errorMessageList.Clear();
                await MsmVesselCommandService.DeleteAsync(deleteVesselList);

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
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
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
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await LoadLatestVesselDataAsync();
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

        private async ValueTask ValidateEditedVesselsAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedVesselsAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedVesselData.VesselCd.MatchesVesselCdFormat())
                {
                    _vesselCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「本船コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
                }

                if (_crudMode == CrudMode.Create)
                {
                    if (await MsmVesselQueryService.HasSameVesselAsync(_editedVesselData.VesselCd))
                    {
                        _vesselCdBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("既に同じ本船が登録されています。");
                    }
                }

                if (!_editedVesselData.VesselNmEng.MatchesVesselNmEngFormat())
                {
                    _vesselNmEngBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「本船名（英）」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
                }

                if (!_editedVesselData.VesselRnEng.MatchesVesselRnEngFormat())
                {
                    _vesselRnEngBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「本船略名（英）」は20文字以下で入力してください。");
                }

                if (!_editedVesselData.VesselNmJpn.MatchesVesselNmJpnFormat())
                {
                    _vesselNmJpnBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「本船名（日）」は50文字以下で入力してください。");
                }

                if (!_editedVesselData.CallSign.MatchesCallSignFormat())
                {
                    _callSignBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「CallSign」は9文字以下で入力してください。");
                }
                else if (!_editedVesselData.IsInnerVessel)
                {
                    if (string.IsNullOrWhiteSpace(_editedVesselData.CallSign))
                    {
                        _callSignBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("内航船以外の場合、「CallSign」は必須入力です。");
                    }
                }

                if (!_editedVesselData.ImoNo.MatchesImoNoFormat())
                {
                    _imoNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「IMO番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)で入力してください。");
                }


                if (!_editedVesselData.Nationality.MatchesNationalityFormat())
                {
                    _nationalityBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「国籍」は20文字以下で入力してください。");
                }

                if (!_editedVesselData.Length.MatchesVesselLengthFormat())
                {
                    _lengthBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「長さ（m）」は1以上99999以下の整数(半角)で入力してください。");
                }

                if (!_editedVesselData.BowToBridge.MatchesBowToBridgeFormat())
                {
                    _bowToBridgeBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「BowToBridge」は1以上999999999以下の整数(半角)で入力してください。");
                }

                if (!_editedVesselData.GrossTonnage.MatchesTonnageFormat())
                {
                    _grossTonnageBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「総トン数（G/T）」は1以上999999以下の整数(半角)で入力してください。");
                }

                if (!_editedVesselData.PureTonnage.MatchesTonnageFormat())
                {
                    _pureTonnageBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「純トン数（N/T）」は1以上999999以下の整数(半角)で入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedVesselsAsync));
        }

        private void ResetInputErrors()
        {
            _vesselCdBackColor = DefaultColor.BackColor;
            _vesselNmEngBackColor = DefaultColor.BackColor;
            _vesselRnEngBackColor = DefaultColor.BackColor;
            _vesselNmJpnBackColor = DefaultColor.BackColor;
            _callSignBackColor = DefaultColor.BackColor;
            _imoNoBackColor = DefaultColor.BackColor;
            _nationalityBackColor = DefaultColor.BackColor;
            _lengthBackColor = DefaultColor.BackColor;
            _bowToBridgeBackColor = DefaultColor.BackColor;
            _grossTonnageBackColor = DefaultColor.BackColor;
            _pureTonnageBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingVessels()
        {
            return _selectedVesselList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneVessel()
        {
            return _selectedVesselList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedVesselCountLabel
            => $"選択中：{_selectedVesselList.Count}/{_vesselGridViewDataList.Count}";

        private string GetSelectedRowStyle(VesselDataForGridView vesselData, int rowIndex)
        {
            return _selectedVesselList.Contains(vesselData) ? ListStyle.Row.Selected : "";
        }

        private Func<VesselDataForGridView, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.ShippingLineTextColor) ? DefaultColor.TextColor : x.ShippingLineTextColor;
            var backColor = string.IsNullOrWhiteSpace(x.ShippingLineBackColor) ? DefaultColor.BackColor : x.ShippingLineBackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<VesselDataForGridView, string> _textCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };
    }
}
