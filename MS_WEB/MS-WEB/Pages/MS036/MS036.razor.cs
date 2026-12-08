using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS036
{
    public partial class MS036 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS036;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstForwardingSaveTransactionService MstForwardingSaveTransactionService { get; set; } = null;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS036> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int ForwardingId { get; set; }

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<MsmCommon> _msmCommonContainerSizeList = new();
        private List<MsmCommon> _msmCommonContainerTypeList = new();
        private List<MsmCommon> _msmCommonContainerRankList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<ContainerSpecification> _containerSpecificationForViewList = new();
        private List<ContainerInformation> _containerInfoForViewList = new();
        private HashSet<ContainerSpecification> _selectedContainerSpecificationForViewList = new();
        private HashSet<ContainerInformation> _selectedContainerInformationList = new();
        private List<string> _errorMessageList = new();
        private ForwardingForView _editedForwardingForView = new();
        private User _user = new();
        private string _userName = "";
        private string _operatorCd;
        private string _shippingCdBackColor;
        private string _forwardingNoBackColor;
        private string _forwardingToBackColor;
        private string _forwardingFromBackColor;
        private string _containerSizeBackColor;
        private string _containerTypeBackColor;
        private string _scheduleCountBackColor;
        private string _forwardingDateTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsModal = true;
        private bool _isCarryInDisable = false;
        private bool _isCarryOutDisable = true;
        private int? _scheduleCount;
        private int _recordCount = 1;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadMasterDataAsync();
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

        private async Task LoadMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadMasterDataAsync));
            try
            {
                ResetInputErrors();
                ResetContainerSpecInputErrors();

                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmTerminalList = await MsmTerminalQueryService.FetchAllAsync();
                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                _msmCommonContainerSizeList = await MsmCommonQueryService.FetchContainerSizesAsync();
                _msmCommonContainerTypeList = await MsmCommonQueryService.FetchContainerTypesAsync();
                _msmCommonContainerRankList = await MsmCommonQueryService.FetchContainerGradesAsync();
                //_mstContainerList = await MstContainerQueryService.FetchAllAsync();

                if (_editedForwardingForView.ForwardingDate != null)
                    _forwardingDateTextColor = DefaultColor.TextColor;

                if (ForwardingId > 0)
                    await CreateDisplayForUpdate();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterDataAsync));
        }

        private async ValueTask CreateDisplayForUpdate()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayForUpdate));
            try
            {
                var mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAndOperatorCdAsync(ForwardingId, _operatorCd);
                var forwardingFromRecord = await MsmTerminalQueryService.FetchByTerminalCdAsync(mstForwarding.ForwardingFrom);
                var forwardingToRecord = await MsmTerminalQueryService.FetchByTerminalCdAsync(mstForwarding.ForwardingTo);

                _editedForwardingForView.ForwardingId = ForwardingId;
                _editedForwardingForView.ShippingCd = mstForwarding.ShippingCd;
                _editedForwardingForView.ShippingNmJpn = mstForwarding.ShippingNmJpn;
                _editedForwardingForView.ForwardingDiv = mstForwarding.ForwardingDiv != 2 ? 1 : 2;
                _editedForwardingForView.ForwardingNo = mstForwarding.ForwardingNo;
                _editedForwardingForView.ForwardingDate = mstForwarding.ForwardingDate;
                _editedForwardingForView.ForwardingFrom = forwardingFromRecord == null ? null : forwardingFromRecord.TerminalCd;
                _editedForwardingForView.ForwardingFromNmJpn = forwardingFromRecord == null ? null : forwardingFromRecord.TerminalNmJpn;
                _editedForwardingForView.ForwardingTo = forwardingToRecord == null ? null : forwardingToRecord.TerminalCd;
                _editedForwardingForView.ForwardingToNmJpn = forwardingToRecord == null ? null : forwardingToRecord.TerminalNmJpn;
                _editedForwardingForView.VesselCd = mstForwarding.VesselCd;
                _editedForwardingForView.VesselNmJpn = mstForwarding.VesselNmJpn;
                _editedForwardingForView.VoyageNo = mstForwarding.VoyageNo;
                _editedForwardingForView.Remarks = mstForwarding.Remarks;
                _editedForwardingForView.UpdateDt = mstForwarding.UpdateDt;

                if (_editedForwardingForView.ForwardingDiv == 1)
                {
                    _isCarryInDisable = false;
                    _isCarryOutDisable = true;
                    _forwardingFromBackColor = DefaultColor.BackColor;
                    _forwardingToBackColor = "#e9ecef";
                }
                else
                {
                    _isCarryInDisable = true;
                    _isCarryOutDisable = false;
                    _forwardingFromBackColor = "#e9ecef";
                    _forwardingToBackColor = DefaultColor.BackColor;
                }

                if (_editedForwardingForView.ForwardingDate != null)
                    _forwardingDateTextColor = DefaultColor.TextColor;

                await CreateDisplayForContainerInfo();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayForUpdate));
        }

        private async ValueTask CreateDisplayForContainerInfo()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayForContainerInfo));
            try
            {
                var mstContainerList = await MstContainerQueryService.FetchByForwardingIdAsync(ForwardingId);

                foreach (var mstContainer in mstContainerList)
                {
                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var containerInfo = new ContainerInformation();

                    containerInfo.ContainerInfoId = mstContainer.ContainerInfoId;
                    containerInfo.ContainerSize = mstContainer.ContainerSize;
                    containerInfo.ContainerType = mstContainer.ContainerType;
                    containerInfo.ContainerHeight = mstContainer.ContainerHeight;
                    containerInfo.RankCd = mstContainer.RankCd;
                    containerInfo.ContainerNo = mstContainer.ContainerNo;
                    containerInfo.VanFlg = mstContainer.VanFlg == 0 ? false : true;
                    containerInfo.YardLocation = mstContainer.YardLocation;
                    containerInfo.GateInOutDate = mstPermission == null ? null
                        : _editedForwardingForView.ForwardingDiv == 1 ? $"{mstPermission.GateInDate:yyyy/MM/dd}"
                        : _editedForwardingForView.ForwardingDiv == 2 ? $"{mstPermission.GateOutDate:yyyy/MM/dd}"
                        : null;
                    containerInfo.UpdateDt = mstContainer.UpdateDt;

                    _containerInfoForViewList.Add(containerInfo);
                }

                if (_containerInfoForViewList.Any())
                {
                    _editedForwardingForView.ContainerNo = _containerInfoForViewList.First().ContainerNo;
                    _editedForwardingForView.ContainerSize = _containerInfoForViewList.First().ContainerSize;
                    _editedForwardingForView.ContainerType = _containerInfoForViewList.First().ContainerType;
                    _editedForwardingForView.RankCd = _containerInfoForViewList.First().RankCd;
                }

                await CreateDisplayForContainerSpecification(mstContainerList);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayForContainerInfo));
        }

        private async ValueTask CreateDisplayForContainerSpecification(List<MstContainer> mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayForContainerSpecification));
            try
            {
                _containerSpecificationForViewList = mstContainerList.FindContainerSpecification();

                foreach (var containerSpecification in _containerSpecificationForViewList)
                {
                    var containerInfoIdList = mstContainerList.FindByContainerSizeContainerTypeAndRankCd(containerSpecification.ContainerSize, containerSpecification.ContainerType, containerSpecification.RankCd);
                    var yotWorkResultList = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(containerInfoIdList);
                    containerSpecification.ResultCount = yotWorkResultList.Count;
                }

                if (_containerSpecificationForViewList.Any())
                    _scheduleCount = _containerSpecificationForViewList.First().ScheduleCount;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayForContainerSpecification));
        }

        private async Task ShippingLineSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineSelectBox_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedForwardingForView.ShippingCd = e.Value.ToString();
                var selectedShippingLine = _msmShippingLineList.FindByShippingCd(_editedForwardingForView.ShippingCd);

                if (selectedShippingLine != null)
                    _editedForwardingForView.ShippingNmJpn = selectedShippingLine.ShippingNmJpn;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChangeAsync));
        }

        private async Task ForwardingFromSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ForwardingFromSelectBox_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedForwardingForView.ForwardingFrom = e.Value.ToString();
                var selectedTerminal = _msmTerminalList.FindByTerminalCd(_editedForwardingForView.ForwardingFrom);

                if (selectedTerminal != null)
                    _editedForwardingForView.ForwardingFromNmJpn = selectedTerminal.TerminalNmJpn;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ForwardingFromSelectBox_OnChangeAsync));
        }

        private async Task VesselCdSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselCdSelectBox_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedForwardingForView.VesselCd = e.Value.ToString();
                var selectedVessel = _msmVesselList.FindByVesselCd(_editedForwardingForView.VesselCd);

                if (selectedVessel != null)
                    _editedForwardingForView.VesselNmJpn = selectedVessel.VesselNmJpn;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselCdSelectBox_OnChangeAsync));
        }

        private async Task ForwardingToSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ForwardingToSelectBox_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedForwardingForView.ForwardingTo = e.Value.ToString();
                var selectedTerminal = _msmTerminalList.FindByTerminalCd(_editedForwardingForView.ForwardingTo);

                if (selectedTerminal != null)
                    _editedForwardingForView.ForwardingToNmJpn = selectedTerminal.TerminalNmJpn;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ForwardingToSelectBox_OnChangeAsync));
        }

        private async Task ForwardingDivRadio_ChangeAsync(int forwardingDiv)
        {
            Logger.WriteMethodStarted(_userName, nameof(ForwardingDivRadio_ChangeAsync));
            try
            {
                if (forwardingDiv == 1)
                {
                    _isCarryInDisable = false;
                    _isCarryOutDisable = true;
                    _forwardingFromBackColor = DefaultColor.BackColor;
                    _forwardingToBackColor = "#e9ecef";
                }
                else
                {
                    _isCarryInDisable = true;
                    _isCarryOutDisable = false;
                    _forwardingFromBackColor = "#e9ecef";
                    _forwardingToBackColor = DefaultColor.BackColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ForwardingDivRadio_ChangeAsync));
        }

        private async Task AddContainerspecificationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(AddContainerspecificationAsync));
            try
            {
                var totalCount = 0;

                await ValidateContainerSpecificationAsync();

                if (_errorMessageList.Any())
                    return;

                var sameContainerSpec = FindContainerSpecification();
                var containerSpec = new ContainerSpecification();

                if (sameContainerSpec == null)
                {
                    containerSpec.ContainerSize = _editedForwardingForView.ContainerSize;
                    containerSpec.ContainerType = _editedForwardingForView.ContainerType;
                    containerSpec.RankCd = _editedForwardingForView.RankCd;
                    containerSpec.ScheduleCount = Convert.ToInt32(_scheduleCount);
                    containerSpec.ResultCount = 0;
                    _containerSpecificationForViewList.Add(containerSpec);
                    totalCount = Convert.ToInt32(_scheduleCount);
                }
                else if (sameContainerSpec != null && sameContainerSpec.ScheduleCount < Convert.ToInt32(_scheduleCount))
                {
                    totalCount = Convert.ToInt32(_scheduleCount) - sameContainerSpec.ScheduleCount;
                    containerSpec = sameContainerSpec;
                    containerSpec.ScheduleCount = Convert.ToInt32(_scheduleCount);
                }
                else
                {
                    return;
                }

                if (totalCount > 0)
                {
                    for (int count = 0; count < totalCount; count++)
                    {
                        var containerInfo = new ContainerInformation();
                        containerInfo.RowNo = _recordCount;
                        containerInfo.ContainerSize = containerSpec.ContainerSize;
                        containerInfo.ContainerType = containerSpec.ContainerType;
                        containerInfo.RankCd = containerSpec.RankCd;
                        _containerInfoForViewList.Add(containerInfo);
                        _recordCount = _recordCount + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddContainerspecificationAsync));
        }

        private ContainerSpecification FindContainerSpecification()
        {
            Logger.WriteMethodStarted(_userName, nameof(FindContainerSpecification));
            var containerSpec = new ContainerSpecification();
            try
            {
                if (IsExistingContainerSpecification())
                {
                    containerSpec = _containerSpecificationForViewList
                        .FirstOrDefault(x =>
                            x.ContainerSize == _editedForwardingForView.ContainerSize
                            && x.ContainerType == _editedForwardingForView.ContainerType
                            && x.RankCd == _editedForwardingForView.RankCd);
                }
                else
                {
                    containerSpec = null;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                containerSpec = null;
            }
            Logger.WriteMethodFinished(_userName, nameof(FindContainerSpecification));
            return containerSpec;
        }

        private async Task AddContainerInformationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(AddContainerInformationAsync));
            try
            {
                if (string.IsNullOrWhiteSpace(_editedForwardingForView.ContainerNo))
                {
                    _errorMessageList.Add("「コンテナNO」が選択されていません。");
                    return;
                }

                var isExistContainerNo = _containerInfoForViewList.Any(x => x.ContainerNo == _editedForwardingForView.ContainerNo);

                if (isExistContainerNo)
                {
                    _errorMessageList.Add("コンテナNoは既に選択されています。");
                    return;
                }

                var mstContainerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_editedForwardingForView.ContainerNo);
                var mstContainer = mstContainerList.FindByContainerNo(_editedForwardingForView.ContainerNo);

                await ValidateContainerInformationAsync(mstContainer);

                if (_errorMessageList.Any())
                    return;

                foreach (var containerInformation in _selectedContainerInformationList)
                {
                    containerInformation.ContainerNo = _editedForwardingForView.ContainerNo;
                    containerInformation.VanFlg = mstContainer.VanFlg == 0 ? false : true;
                    containerInformation.YardLocation = mstContainer.YardLocation;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddContainerInformationAsync));
        }

        private async Task ClearContainerInformationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearContainerInformationAsync));
            try
            {
                _selectedContainerInformationList.All(selectedContainer => { selectedContainer.ContainerNo = string.Empty; return true; });
                _selectedContainerInformationList.All(selectedContainer => { selectedContainer.VanFlg = false; return true; });
                _selectedContainerInformationList.All(selectedContainer => { selectedContainer.YardLocation = string.Empty; return true; });
                _selectedContainerInformationList.All(selectedContainer => { selectedContainer.GateInOutDate = string.Empty; return true; });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerInformationAsync));
        }

        private async Task DeleteContainerInformationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteContainerInformationAsync));
            try
            {
                foreach (var containerInformation in _selectedContainerInformationList)
                {
                    var deleteContainerInfoIndex = _containerInfoForViewList.FindIndex(containerInfo => containerInfo.RowNo == containerInformation.RowNo);

                    if (deleteContainerInfoIndex >= 0)
                    {
                        var deleteContainerSpecIndex = _containerSpecificationForViewList
                            .FindIndex(containerSpec =>
                                containerSpec.ContainerSize == containerInformation.ContainerSize
                                && containerSpec.ContainerType == containerInformation.ContainerType
                                && containerSpec.RankCd == containerInformation.RankCd);

                        if (deleteContainerSpecIndex >= 0 && _containerSpecificationForViewList[deleteContainerSpecIndex].ScheduleCount > 1)
                            _containerSpecificationForViewList[deleteContainerSpecIndex].ScheduleCount = _containerSpecificationForViewList[deleteContainerSpecIndex].ScheduleCount - 1;
                        else
                            _containerSpecificationForViewList.RemoveAt(deleteContainerSpecIndex);

                        _containerInfoForViewList.RemoveAt(deleteContainerInfoIndex);
                    }
                }

                _selectedContainerInformationList = new();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteContainerInformationAsync));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                ResetInputErrors();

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

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                if (ForwardingId > 0)
                    await MstForwardingSaveTransactionService.UpdateAsync(_editedForwardingForView, _containerInfoForViewList, _operatorCd);
                else
                    await MstForwardingSaveTransactionService.SaveAsync(_editedForwardingForView, _containerInfoForViewList, _operatorCd);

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

        public async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });

                _errorMessageList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();

                if (string.IsNullOrWhiteSpace(_editedForwardingForView.ShippingCd))
                {
                    _errorMessageList.Add("「船社」が選択されていません。");
                    _shippingCdBackColor = DefaultColor.ErrorColor;
                }

                if (!_editedForwardingForView.ForwardingNo.MatchesForwardingNoFormat())
                {
                    _errorMessageList.Add("「回送番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");
                    _forwardingNoBackColor = DefaultColor.ErrorColor;
                }

                if (_editedForwardingForView.ForwardingDiv == 1)
                {
                    if (string.IsNullOrWhiteSpace(_editedForwardingForView.ForwardingFrom))
                    {
                        _errorMessageList.Add("「場所」が選択されていません。");
                        _forwardingFromBackColor = DefaultColor.ErrorColor;
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(_editedForwardingForView.ForwardingTo))
                    {
                        _errorMessageList.Add("「場所」が選択されていません。");
                        _forwardingToBackColor = DefaultColor.ErrorColor;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private async ValueTask ValidateContainerSpecificationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateContainerSpecificationAsync));
            try
            {
                ResetContainerSpecInputErrors();
                _errorMessageList.Clear();

                if (string.IsNullOrWhiteSpace(_editedForwardingForView.ContainerSize))
                {
                    _errorMessageList.Add("「サイズ」が選択されていません。");
                    _containerSizeBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_editedForwardingForView.ContainerType))
                {
                    _errorMessageList.Add("「タイプ」が選択されていません。");
                    _containerTypeBackColor = DefaultColor.ErrorColor;
                }

                if (!_scheduleCount.MatchesScheduleCountFormat())
                {
                    _errorMessageList.Add("「本数」は0以上99以下の整数(半角)で入力してください。");
                    _scheduleCountBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerSpecificationAsync));
        }

        private async ValueTask ValidateContainerInformationAsync(MstContainer mstContainer)
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateContainerInformationAsync));
            try
            {
                _errorMessageList.Clear();

                foreach (var containerInformation in _selectedContainerInformationList)
                {
                    if (containerInformation.ContainerSize != mstContainer.ContainerSize || containerInformation.ContainerType != mstContainer.ContainerType)
                    {
                        _errorMessageList.Add("サイズまたはタイプがコンテナマスタの情報と違います。");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerInformationAsync));
        }

        private void ResetInputErrors()
        {
            _shippingCdBackColor = DefaultColor.BackColor;
            _forwardingNoBackColor = DefaultColor.BackColor;

            if (_isCarryInDisable == false)
                _forwardingFromBackColor = DefaultColor.BackColor;
            else
                _forwardingFromBackColor = "#e9ecef";

            if (_isCarryOutDisable == false)
                _forwardingToBackColor = DefaultColor.BackColor;
            else
                _forwardingToBackColor = "#e9ecef";
        }

        private void ResetContainerSpecInputErrors()
        {
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _scheduleCountBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingContainerInformation()
        {
            return _selectedContainerInformationList?.Any(x => x is not null) ?? false;
        }

        private bool IsExistingContainerSpecification()
        {
            return _containerSpecificationForViewList?.Any(x => x is not null) ?? false;
        }

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedContainerSpecificationForViewList.Count}/{_containerSpecificationForViewList.Count}";

        private string GetSelectedRowStyle(ContainerSpecification container, int rowIndex)
        {
            return _selectedContainerSpecificationForViewList.Contains(container) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerInformationRowStyle(ContainerInformation containerInformation, int rowIndex)
        {
            return _selectedContainerInformationList.Contains(containerInformation) ? ListStyle.Row.Selected : "";
        }

        private async Task ForwardingDate_OnChangeAsync(ChangeEventArgs e)
        {
            _forwardingDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedForwardingForView.ForwardingDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedForwardingForView.ForwardingDate = Convert.ToDateTime(e.Value);
            _forwardingDateTextColor = DefaultColor.TextColor;
        }
    }
}
