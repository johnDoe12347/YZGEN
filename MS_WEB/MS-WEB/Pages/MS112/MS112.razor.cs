using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MudBlazor;

namespace MS_WEB.Pages.MS112
{
    public partial class MS112 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS112;
        public FunctionCode FunctionCode => FunctionCode.Vp;

        #region Fields
        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleCommandService YotWorkScheduleCommandService { get; set; } = null!;
        [Inject]
        public IWorkManagementTransactionService WorkManagementTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS112> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private string _operatorCd;
        private User _user = new();

        private List<MsmCommon> _vehicles = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _portSchedules = new();

        private DateTime _inputShowWorkDate = DateTime.Today;
        private string _inputCargohandringVehicleCd = "";
        private string _inputLocationFrom = "";
        private string _inputLocationTo = "";
        private string _inputRemarks = "";

        private MstPortschedule? _selectedPortSchedule = new();

        private int ShowWorkType { get; set; } = _workTypeWorking;
        private const int _workTypePlanning = 1;
        private const int _workTypeWorking = 2;
        private const int _workTypeComplete = 3;

        private List<FGWorkProgress> _fgWorkProgress = new();
        private List<FGWorkProgress> _selectedWorkProgress = new();

        private bool _showsRegistDsWorkModal = false;
        private bool _showsRegistLdWorkModal = false;
        private bool _showsConfirmationModal = false;
        private bool _isReloadProcessing = false;
        private enmConfirmMode _confirmMode = 0;
        private enum enmConfirmMode
        {
            RegistDsWork,
            RegistLdWork,
            RegistWorkProgress,
            PlanningToWork,
            WaitingForWork,
            Working,
            CompleteToWork,
            RemoveWork
        }

        private bool _showsErrorMessageModal = false;
        private string _errorTitle = "";
        private List<string> _errorMessages = new();
        #endregion

        #region Property

        private List<string> ConfirmationTexts
        {
            get
            {
                List<string> lst = new();
                switch (_confirmMode)
                {
                    case enmConfirmMode.RegistDsWork:
                    case enmConfirmMode.RegistLdWork:
                    case enmConfirmMode.RegistWorkProgress:
                        lst.Add("入力した内容で保存しますか？");
                        break;
                    case enmConfirmMode.PlanningToWork:
                        lst.Add("選択した内容で「予定」処理を実行します。");
                        lst.Add("よろしいですか？");
                        break;
                    case enmConfirmMode.WaitingForWork:
                        lst.Add("選択した内容で「作業待ち」処理を実行します。");
                        lst.Add("よろしいですか？");
                        break;
                    case enmConfirmMode.Working:
                        lst.Add("選択した内容で「作業中」処理を実行します。");
                        lst.Add("よろしいですか？");
                        break;
                    case enmConfirmMode.CompleteToWork:
                        lst.Add("選択した内容で「完了」処理を実行します。");
                        lst.Add("よろしいですか？");
                        break;
                    case enmConfirmMode.RemoveWork:
                        lst.Add("選択した内容で「削除」処理を実行します。");
                        lst.Add("よろしいですか？");
                        break;
                }
                return lst;
            }
        }
        #endregion

        #region 初期化
        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await InitializeAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask InitializeAsync()
        {
            _vehicles = await MsmCommonQueryService.FetchVehiclesAsync();
            _vessels = await MsmVesselQueryService.FetchAllAsync();

        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        /// <summary>
        /// 作業グリッド再読込
        /// </summary>
        private async ValueTask loadFlexGrid()
        {
            //作業グリッド再読込
            ClearRegistWorkProgressArea();
            await GetFGWorkProgress();
        }
        #endregion

        #region ラジオボタン切り替えイベント
        public async Task WorkStateRadio_OnChangeAsync(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(_userName, nameof(WorkStateRadio_OnChangeAsync));
            try
            {
                switch (args?.Value?.ToString() ?? "")
                {
                    case "0": //予定
                        ShowWorkType = _workTypePlanning;
                        break;
                    case "12": //作業
                        ShowWorkType = _workTypeWorking;
                        break;
                    case "3": //完了
                        ShowWorkType = _workTypeComplete;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(WorkStateRadio_OnChangeAsync));
        }

        #endregion

        #region ボタンイベント

        /// <summary>
        /// 検索ボタン
        /// </summary>
        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing) return;

                _isReloadProcessing = true;

                await loadFlexGrid();

                if (_errorMessages.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        /// <summary>
        /// 本船揚げ作業作成ボタン
        /// </summary>
        public async Task RegistDsWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegistDsWorkButton_OnClickAsync));
            try
            {
                _selectedPortSchedule = new();
                _portSchedules = await MstPortScheduleQueryService.FetchIncompleteImportAsync(_operatorCd);
                _showsRegistDsWorkModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegistDsWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 本船積み作業作成ボタン
        /// </summary>
        public async Task RegistLdWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegistLdWorkButton_OnClickAsync));
            try
            {
                _selectedPortSchedule = new();
                _portSchedules = await MstPortScheduleQueryService.FetchIncompleteExportAsync(_operatorCd);
                _showsRegistLdWorkModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegistLdWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 保存ボタン
        /// </summary>
        public async Task RegistWorkProgressButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegistWorkProgressButton_OnClickAsync));
            try
            {
                if (!validateSingleItem())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress.Count < 1)
                {
                    //チェック
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.RegistWorkProgress;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegistWorkProgressButton_OnClickAsync));
        }

        /// <summary>
        /// 予定ボタン
        /// </summary>
        public async Task PlanningToWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(PlanningToWorkButton_OnClickAsync));
            try
            {

                if (_selectedWorkProgress.Count < 1)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.PlanningToWork;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PlanningToWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 作業待ちボタン
        /// </summary>
        public async Task WaitingForWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(WaitingForWorkButton_OnClickAsync));
            try
            {
                if (_selectedWorkProgress.Count < 1)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.WaitingForWork;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(WaitingForWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 作業中ボタン
        /// </summary>
        public async Task WorkingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(WorkingButton_OnClickAsync));
            try
            {

                if (_selectedWorkProgress.Count < 1)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.Working;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(WorkingButton_OnClickAsync));
        }

        /// <summary>
        /// 完了ボタン
        /// </summary>
        public async Task CompleteToWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CompleteToWorkButton_OnClickAsync));
            try
            {
                if (_selectedWorkProgress.Count < 1)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.CompleteToWork;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CompleteToWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 削除ボタン
        /// </summary>
        public async Task RemoveWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveWorkButton_OnClickAsync));
            try
            {
                if (_selectedWorkProgress.Count < 1)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("行が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedWorkProgress[0].OrderId != 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("このデータは進捗状況を変更できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _confirmMode = enmConfirmMode.RemoveWork;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RemoveWorkButton_OnClickAsync));
        }
        #endregion

        #region グリッド行選択イベント
        private void FGWorkProgress_RowClick(DataGridRowClickEventArgs<FGWorkProgress> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGWorkProgress_RowClick));
            try
            {
                FGWorkProgress previousItem = _selectedWorkProgress.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedWorkProgress.Clear();
                    _inputCargohandringVehicleCd = "";
                    _inputLocationFrom = "";
                    _inputLocationTo = "";
                    _inputRemarks = "";
                }
                else
                {
                    _selectedWorkProgress.Clear();
                    _selectedWorkProgress.Add(selectedRow.Item);
                    _inputCargohandringVehicleCd = selectedRow.Item.VehicleIdFromToCd;
                    _inputLocationFrom = selectedRow.Item.LocationFrom;
                    _inputLocationTo = selectedRow.Item.LocationTo;
                    _inputRemarks = selectedRow.Item.Remarks;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGWorkProgress_RowClick));
        }
        #endregion

        #region 画面再読込

        private void ClearRegistWorkProgressArea()
        {
            _inputCargohandringVehicleCd = "";
            _inputLocationFrom = "";
            _inputLocationTo = "";
            _inputRemarks = "";
        }

        private async ValueTask GetFGWorkProgress()
        {
            _fgWorkProgress.Clear();
            _selectedWorkProgress.Clear();

            //車両マスタと本船マスタ再読込
            _vehicles = await MsmCommonQueryService.FetchVehiclesAsync();
            _vessels = await MsmVesselQueryService.FetchAllAsync();

            // 作業再読込
            if (ShowWorkType == _workTypePlanning || ShowWorkType == _workTypeWorking)
            {
                //YotWorkSchedule
                List<YotWorkSchedule> lst = new();
                if (ShowWorkType == _workTypePlanning)
                {
                    lst = await YotWorkScheduleQueryService.FetchInByWorkStateCdAsync("0");
                }
                else
                {
                    lst = await YotWorkScheduleQueryService.FetchInByWorkStateCdAsync("1");
                    lst.AddRange(await YotWorkScheduleQueryService.FetchInByWorkStateCdAsync("2"));
                }
                foreach (var ws in lst)
                {
                    var cntr = await MstContainerQueryService.FetchInManagementByContainerInfoIdAsync((int)ws.ContainerInfoId);
                    var vsl = _vessels.Find(x => x.VesselCd == ws.VesselCd);
                    FGWorkProgress item = new()
                    {
                        WorkScheduleId = ws.WorkScheduleId,
                        WorkStateCd = ws.WorkStateCd,
                        OperationCd = ws.OperationCd,
                        WorkStartDt = ws.WorkStartDt,
                        ContainerNo = ws.ContainerNo,
                        BlNo = ws.BlNo,
                        BookingNo = ws.BookingNo,
                        VesselCd = ws.VesselCd,
                        DsVoyageNo = ws.DsVoyageNo,
                        LdVoyageNo = ws.LdVoyageNo,
                        Remarks = ws.Remarks,
                        ContainerSize = ws.ContainerSize,
                        ContainerType = ws.ContainerType,
                        ContainerHeight = ws.ContainerHeight,
                        SpecialRemarksCd = cntr?.SpecialRemarksCd ?? "",
                        LocationFrom = ws.LocationFrom,
                        LocationTo = ws.LocationTo,
                        VehicleIdFromCd = ws.VehicleIdFrom,
                        VehicleIdToCd = ws.VehicleIdTo,
                        VehicleIdFromString = _vehicles.Find(x => x.Value5 == ws.VehicleIdFrom)?.Value1 ?? "",
                        VehicleIdToString = _vehicles.Find(x => x.Value5 == ws.VehicleIdTo)?.Value1 ?? "",
                        WorkEndDt = ws.WorkEndDt,
                        TextColor = vsl?.TextColor ?? "",
                        BackColor = vsl?.BackColor ?? "",
                        ForwardingNo = ws.ForwardingNo,
                        PlaCardNo = ws.PlacardNo
                    };

                    _fgWorkProgress.Add(item);
                }
            }
            else
            {
                DateTime beginDate = _inputShowWorkDate;
                DateTime endDate = beginDate.AddDays(1);

                //YotWorkResult
                List<YotWorkResult> lst = new();
                lst = await YotWorkResultQueryService.FetchByWorkEndDtPeriodAsync(beginDate, endDate);
                foreach (var wr in lst)
                {
                    var cntr = await MstContainerQueryService.FetchInManagementByContainerInfoIdAsync((int)wr.ContainerInfoId);
                    var vsl = _vessels.Find(x => x.VesselCd == wr.VesselCd);
                    FGWorkProgress item = new()
                    {
                        OrderId = wr.OrderId,
                        WorkScheduleId = (int)wr.WorkScheduleId,
                        WorkStateCd = wr.WorkStateCd,
                        OperationCd = wr.OperationCd,
                        WorkStartDt = wr.WorkStartDt,
                        ContainerNo = wr.ContainerNo,
                        BlNo = wr.BlNo,
                        BookingNo = wr.BookingNo,
                        VesselCd = wr.VesselCd,
                        DsVoyageNo = wr.DsVoyageNo,
                        LdVoyageNo = wr.LdVoyageNo,
                        Remarks = wr.Remarks,
                        ContainerSize = wr.ContainerSize,
                        ContainerType = wr.ContainerType,
                        ContainerHeight = wr.ContainerHeight,
                        SpecialRemarksCd = cntr?.SpecialRemarksCd ?? "",
                        LocationFrom = wr.LocationFrom,
                        LocationTo = wr.LocationTo,
                        VehicleIdFromCd = wr.VehicleIdFrom,
                        VehicleIdToCd = wr.VehicleIdTo,
                        VehicleIdFromString = _vehicles.Find(x => x.Value5 == wr.VehicleIdFrom)?.Value1 ?? "",
                        VehicleIdToString = _vehicles.Find(x => x.Value5 == wr.VehicleIdTo)?.Value1 ?? "",
                        WorkEndDt = wr.WorkEndDt,
                        TextColor = vsl?.TextColor ?? "",
                        BackColor = vsl?.BackColor ?? "",
                        ForwardingNo = wr.ForwardingNo,
                        PlaCardNo = wr.PlacardNo
                    };

                    _fgWorkProgress.Add(item);
                }
            }
        }

        #endregion

        #region チェック処理
        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <returns></returns>
        private bool validateSingleItem()
        {
            _errorMessages.Clear();
            _errorTitle = "バリデーションエラー";
            //入力チェック
            if (!string.IsNullOrEmpty(_inputCargohandringVehicleCd) &&
                !_vehicles.Any(x => x.Value5 == _inputCargohandringVehicleCd))
            {
                _errorMessages.Add("荷役車両の入力が不正です。");
            }
            if (!_inputLocationFrom.MatchesCommonAlphanumericSpaceFormat(12))
            {
                _errorMessages.Add("REMARKS(ゲートイン)の入力が不正です。");
            }
            if (!_inputLocationTo.MatchesCommonAlphanumericSpaceFormat(12))
            {
                _errorMessages.Add("REMARKS(ゲートイン)の入力が不正です。");
            }
            if (!_inputRemarks.MatchesCommonAlphanumericSpaceFormat(100))
            {
                _errorMessages.Add("REMARKS(ゲートイン)の入力が不正です。");
            }

            return _errorMessages.Count == 0;
        }
        #endregion

        #region 登録処理

        private async ValueTask<bool> RegistDsWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 本船揚げ作業作成
            _errorMessages = await WorkManagementTransactionService.RegistDsWork(_userName, _selectedPortSchedule.PortScheduleId);
            return true;
        }
        private async ValueTask<bool> RegistLdWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 本船積み作業作成
            _errorMessages = await WorkManagementTransactionService.RegistLdWork(_userName, _selectedPortSchedule.PortScheduleId);
            return true;
        }
        private async ValueTask<bool> RegistWorkProgress()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 保存
            _errorMessages = await WorkManagementTransactionService.RegistWorkProgressAsync(_userName, selectedWork.WorkScheduleId,
                                             _inputCargohandringVehicleCd, _inputLocationFrom, _inputLocationTo, _inputRemarks);
            if (_errorMessages.Count > 0)
            {
                // 失敗メッセージを表示
                _errorTitle = "登録エラー";
                _showsErrorMessageModal = true;
                return false;
            }
            return true;
        }
        private async ValueTask<bool> PlanningToWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            //予定
            return await YotWorkScheduleCommandService.PlanningToWorkAsync(_userName, selectedWork.WorkScheduleId);
        }
        private async ValueTask<bool> WaitingForWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 作業待ち
            return await YotWorkScheduleCommandService.WaitingForWorkAsync(_userName, selectedWork.WorkScheduleId);
        }
        private async ValueTask<bool> Working()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 作業中
            return await YotWorkScheduleCommandService.WorkingAsync(_userName, selectedWork.WorkScheduleId);
        }
        private async ValueTask<bool> CompleteToWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 完了
            _errorMessages = await WorkManagementTransactionService.CompleteToWorkAsync(_userName, selectedWork.WorkScheduleId);
            if (_errorMessages.Count > 0)
            {
                // 失敗メッセージを表示
                _errorTitle = "登録エラー";
                _showsErrorMessageModal = true;
                return false;
            }
            return true;
        }

        private async ValueTask<bool> RemoveWork()
        {
            //選択された作業
            var selectedWork = _selectedWorkProgress.FirstOrDefault();

            // 削除
            _errorMessages = await WorkManagementTransactionService.RemoveWorkAsync(_userName, selectedWork.WorkScheduleId);
            if (_errorMessages.Count > 0)
            {
                // 失敗メッセージを表示
                _errorTitle = "登録エラー";
                _showsErrorMessageModal = true;
                return false;
            }
            return true;
        }

        #endregion

        #region モーダル画面イベント
        /// <summary>
        /// 閉じるボタン
        /// </summary>
        /// <returns></returns>
        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await CloseAllModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task CloseAllModal()
        {
            _showsRegistDsWorkModal = false;
            _showsRegistLdWorkModal = false;
            _showsConfirmationModal = false;
            _showsErrorMessageModal = false;
            _isReloadProcessing = false;
            _errorTitle = "";
            _errorMessages.Clear();
        }

        /// <summary>
        /// 本船選択
        /// </summary>
        public async void VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselVoyageSelectBox_OnChange));
            try
            {
                if (e == null || e.Value == null) return;
                var selectPortScheduleId = 0;
                if (!int.TryParse(e.Value.ToString(), out selectPortScheduleId)) { return; }

                _selectedPortSchedule = _portSchedules.Find(x => x.PortScheduleId == selectPortScheduleId);
                if (_selectedPortSchedule == null)
                {
                    _selectedPortSchedule = new();
                    return;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselVoyageSelectBox_OnChange));
        }

        /// <summary>
        /// 作成ボタン(本船揚げ)
        /// </summary>
        public async Task SaveDsWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveDsWorkButton_OnClickAsync));
            try
            {
                //確認メッセージ
                _confirmMode = enmConfirmMode.RegistDsWork;
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsRegistDsWorkModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveDsWorkButton_OnClickAsync));
        }

        /// <summary>
        /// 作成ボタン(本船積み)
        /// </summary>
        public async Task SaveLdWorkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveLdWorkButton_OnClickAsync));
            try
            {
                //確認メッセージ
                _confirmMode = enmConfirmMode.RegistLdWork;
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsRegistLdWorkModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveLdWorkButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var result = false;
                switch (_confirmMode)
                {
                    case enmConfirmMode.RegistDsWork:
                        result = await RegistDsWork();
                        break;
                    case enmConfirmMode.RegistLdWork:
                        result = await RegistLdWork();
                        break;
                    case enmConfirmMode.RegistWorkProgress:
                        result = await RegistWorkProgress();
                        break;
                    case enmConfirmMode.PlanningToWork:
                        result = await PlanningToWork();
                        break;
                    case enmConfirmMode.WaitingForWork:
                        result = await WaitingForWork();
                        break;
                    case enmConfirmMode.Working:
                        result = await Working();
                        break;
                    case enmConfirmMode.CompleteToWork:
                        result = await CompleteToWork();
                        break;
                    case enmConfirmMode.RemoveWork:
                        result = await RemoveWork();
                        break;
                }
                if (result)
                {
                    await CloseAllModal();
                    // 成功したなら再読込
                    await loadFlexGrid();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        #endregion
        private string GetSelectedFGWorkRowStyle(FGWorkProgress fgWorkData, int rowIndex)
        {
            return _selectedWorkProgress.Contains(fgWorkData) ? ListStyle.Row.Selected : "";
        }
    }
}

