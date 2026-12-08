using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared;
using MudBlazor;

namespace MS_WEB.Pages.MS129
{
    public partial class MS129Export : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS129;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        #region Fields
        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        //[Inject]
        //public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        //[Inject]
        //public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IGateInWorkCreateTransactionService GateInWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS129Export> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        //[Parameter]
        //public int? PortScheduleId { get; set; }

        private List<FGExportContainerInfo> _fgExportContainerInfos = new();

        private List<FGExportContainerDamage> _fgExportContainerDamages = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<MstDamage> _damages = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private FGExportContainerInfo _selectedExportContainerInfo = null;
        private MstBooking _booking = new();
        private MsmShippingLine _shippingLine = new();
        private MstPortschedule _portSchedule = new();
        private MsmVessel _vessel = new();
        private MstContainer _container = new();
        private MstDamage _damage = new();
        private YotEir _eir = new();

        private bool _showsErrorMessageModal = false;
        private bool _isSearchProcess = false;
        private bool _hidesNewButton = false;
        private bool _hidesReprintButton = true;
        private bool _showsContainerDamageRegistModal = false;
        private bool _showsConfirmationModal = false;
        private string _errorTitle = "";
        private string _userName = "";
        private string _operatorCd;
        private string _inputContainerNo = "";
        private string _inputBookingNo = "";
        private string _inputUserName = "";
        private string _inputYardLocation = "";
        private string _inputContainerNoBackColor;
        private string _inputBookingNoBackColor;
        private string _inputUserNameBackColor;
        private string _inputGrossWeightBackColor;
        private string _inputGateRemarkBackColor;
        private string _inputCarrierJpBackColor;
        private string _inputOverTopBackColor;
        private string _inputOverWideLeftBackColor;
        private string _inputOverWideRightBackColor;
        private string _inputOverLengthFrontBackColor;
        private string _inputOverLengthAfterBackColor;
        private string _inputSeal1BackColor;
        private string _inputSeal2BackColor;
        private string _inputSeal3BackColor;
        private string _inputReseal1BackColor;
        private string _inputReseal2BackColor;
        private string _inputReseal3BackColor;
        private string _inputYardLocationBackColor;
        private string _ventilationStatus = "";
        //private bool _showsSavedMessageModal = false;
        //private List<MsmVessel> _msmVessels = new();
        //private List<MsmRoute> _msmRoutes = new();
        //private List<MsmPort> _msmPorts = new();
        //private List<string> _yardBlockIds = new();
        //private List<MsmCommon> _berthCds = new();
        //private List<MsmCommon> _bitNumbers = new();
        //private List<MsmCommon> _gcNumbers = new();
        //private List<MsmCommon> _podBranchNumbers = new();
        //private MsmPort? _selectedPortOfCall = new();
        //private MsmRoute? _selectedRoute = new();
        //private MsmPort? _selectedPriorPort = new();
        //private MsmPort? _selectedNextPort = new();
        #endregion

        #region 初期化
        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
            await InitializeAsync();
        }

        private async ValueTask InitializeAsync()
        {
            _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
            _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();

            //_msmVessels = await MsmVesselQueryService.FetchAllAsync();
            //_msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            //_msmPorts = await MsmPortQueryService.FetchAllAsync();
            //_msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            //_yardBlockIds = await YotYardQueryService.FetchAllAsync();
            //_berthCds = await MsmCommonQueryService.FetchBerthCdsAsync();
            //_bitNumbers = await MsmCommonQueryService.FetchBitNumbersAsync();
            //_podBranchNumbers = await MsmCommonQueryService.FetchPodBranchNumbersAsync();
            //_gcNumbers = await MsmCommonQueryService.FetchGcNumbersAsync();

            //if (!IsEditMode())
            //{
            //    _portSchedule.Eta = DateTime.Now;
            //}
            //else
            //{
            //    _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)PortScheduleId, _operatorCd);

            //    if (_portSchedule.VesselCd != null)
            //        _selectedVessel = _msmVessels.FindByVesselCd(_portSchedule.VesselCd);

            //    if (_portSchedule.PortOfCallCd != null)
            //        _selectedPortOfCall = _msmPorts.FindByPortCd(_portSchedule.PortOfCallCd);

            //    if (_portSchedule.RoutesCd != null)
            //        _selectedRoute = _msmRoutes.FindByRoutesCd(_portSchedule.RoutesCd);

            //    if (_portSchedule.PriorPortCd != null)
            //        _selectedPriorPort = _msmPorts.FindByPortCd(_portSchedule.PriorPortCd);

            //    if (_portSchedule.NextPortCd != null)
            //        _selectedNextPort = _msmPorts.FindByPortCd(_portSchedule.NextPortCd);
            //}
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _inputUserName = _userName;
            _operatorCd = _user.OperatorCode.Value;
        }

        /// <summary>
        /// コンテナダメージ登録ボタン
        /// </summary>
        public async Task ShowContainerDamageRegistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowContainerDamageRegistScreenButton_OnClickAsync));
            try
            {
                //チェック
                //コンテナ番号が選択、または特定されていません。

                //ShowPopup
                //引数:ContainerNo、ContainerInfoId
                //他画面呼び出し MS032/ShowContainerDamageRegistScreen

                //画面終了時
                //loadFlexGridDamage();

                if (_container.ContainerInfoId < 1)
                {
                    //チェック
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("コンテナ番号が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsContainerDamageRegistModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowContainerDamageRegistScreenButton_OnClickAsync));
        }

        private async Task NewOrReprint_OnChangeAsync(int value)
        {
            Logger.WriteMethodStarted(_userName, nameof(NewOrReprint_OnChangeAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (value == 0)
                    {
                        _hidesNewButton = false;
                        _hidesReprintButton = true;
                    }
                    else
                    {
                        _hidesNewButton = true;
                        _hidesReprintButton = false;
                    }
                });
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NewOrReprint_OnChangeAsync));
        }
        #endregion

        #region ボタンイベント
        /// <summary>
        /// クリアボタン(コンテナ番号)
        /// </summary>
        public async Task ClearContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearContainerButton_OnClickAsync));
            try
            {
                ResetInputErrors();
                clearSearchArea1();
                clearSearchArea2();
                clearBasicInfoArea();
                clearContainerDetailArea();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerButton_OnClickAsync));
        }

        /// <summary>
        /// 照会ボタン(コンテナ番号)
        /// </summary>
        public async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ResetInputErrors();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    //チェック
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("コンテナ番号が入力されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                clearSearchArea2();
                clearBasicInfoArea();
                clearContainerDetailArea();

                await InquireExportContainer();

                if (_errorMessages.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
        }

        /// <summary>
        /// クリアボタン(Booking No.)
        /// </summary>
        public async Task ClearBookingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearBookingButton_OnClickAsync));
            try
            {
                ResetInputErrors();
                clearSearchArea1();
                clearSearchArea2();
                clearBasicInfoArea();
                clearContainerDetailArea();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearBookingButton_OnClickAsync));
        }

        /// <summary>
        /// 照会ボタン(Booking No.)
        /// </summary>
        public async Task InquireBookingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireBookingButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ResetInputErrors();

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    //チェック
                    _inputBookingNoBackColor = DefaultColor.ErrorColor;
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("Booking No.が入力されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                clearSearchArea1();
                clearBasicInfoArea();
                clearContainerDetailArea();

                await InquireExportBooking();

                if (_errorMessages.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireBookingButton_OnClickAsync));
        }

        /// <summary>
        /// 選択ボタン
        /// </summary>
        public async Task SelectContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectContainerButton_OnClickAsync));
            try
            {
                if (_selectedExportContainerInfo is null)
                {
                    //チェック
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("コンテナ番号が選択、または特定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (await SelectExportContainer())
                {
                    await loadFlexGridDamage();
                }
                else
                {
                    //クリア処理
                    clearContainerDetailArea();
                    //mswShowEZMsgBoxServerRes(data, action);
                }

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectContainerButton_OnClickAsync));
        }

        /// <summary>
        /// 保存ボタン
        /// </summary>
        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await validateSingleItemSaveAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                //確認画面表示
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async ValueTask validateSingleItemSaveAsync()
        {
            _errorMessages.Clear();
            ResetInputErrors();

            _errorTitle = "バリデーションエラー";
            if (!_container.GrossWeight.HasValue || (_container.GrossWeight < 1 || _container.GrossWeight > 999999))
            {
                _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("G/W(KG)の入力が不正です。");
            }
            if (!_container.CarrierJp.MatchesCommonAlphanumericSpaceFormat(50, true))
            {
                _inputCarrierJpBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("運送業者の入力が不正です。");
            }
            if (!_container.GateRemark.MatchesCommonAlphanumericSpaceFormat(80))
            {
                _inputGateRemarkBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("REMARKS(ゲートイン)の入力が不正です。");
            }
            if (!_container.Seal1.MatchesCommonAlphanumericFormat(15, true))
            {
                _inputSeal1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("SEAL1の入力が不正です。");
            }
            if (!_container.Seal2.MatchesCommonAlphanumericFormat(15))
            {
                _inputSeal2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("SEAL2の入力が不正です。");
            }
            if (!_container.Seal3.MatchesCommonAlphanumericFormat(15))
            {
                _inputSeal3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("SEAL3の入力が不正です。");
            }
            if (!_container.Reseal1.MatchesCommonAlphanumericFormat(15))
            {
                _inputReseal1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("RESEAL1の入力が不正です。");
            }
            if (!_container.Reseal2.MatchesCommonAlphanumericFormat(15))
            {
                _inputReseal2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("RESEAL2の入力が不正です。");
            }
            if (!_container.Reseal3.MatchesCommonAlphanumericFormat(15))
            {
                _inputReseal3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("RESEAL3の入力が不正です。");
            }
            if (_container.OverTop.HasValue && (_container.OverTop < 0 || _container.OverTop > 99999))
            {
                _inputOverTopBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("O/H(cm)の入力が不正です。");
            }
            if (_container.OverWideLeft.HasValue && (_container.OverWideLeft < 0 || _container.OverWideLeft > 99999))
            {
                _inputOverWideLeftBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("O/W(L) (cm)の入力が不正です。");
            }
            if (_container.OverWideRight.HasValue && (_container.OverWideRight < 0 || _container.OverWideRight > 99999))
            {
                _inputOverWideRightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("O/W(R) (cm)の入力が不正です。");
            }
            if (_container.OverLengthFront.HasValue && (_container.OverLengthFront < 0 || _container.OverLengthFront > 99999))
            {
                _inputOverLengthFrontBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("O / L(F)(cm)の入力が不正です。");
            }
            if (_container.OverLengthAfter.HasValue && (_container.OverLengthAfter < 0 || _container.OverLengthAfter > 99999))
            {
                _inputOverLengthAfterBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("O / L(R)(cm)の入力が不正です。");
            }
            if (!_inputUserName.MatchesCommonAlphanumericSpaceFormat(30, true))
            {
                _inputUserNameBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("担当者の入力が不正です。");
            }
            if (!_inputYardLocation.MatchesCommonAlphanumericFormat(12))
            {
                _inputYardLocationBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("Y.LOCの入力が不正です。");
            }
        }

        /// <summary>
        /// EIR再印刷ボタン
        /// </summary>
        public async Task ReprintEirButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReprintEirButton_OnClickAsync));
            try
            {
                //todo: 他画面呼び出し MS129/ShowGateInDetailReprintScreen
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReprintEirButton_OnClickAsync));
        }
        #endregion

        #region 画面クリア

        private void clearSearchArea1()
        {
            _inputContainerNo = "";
        }
        private void clearSearchArea2()
        {
            _inputBookingNo = "";
        }
        private void clearBasicInfoArea()
        {
            _booking = new();
            _shippingLine = new();
            _portSchedule = new();
            _vessel = new();

            _fgExportContainerInfos.Clear();
            _selectedExportContainerInfo = null;
        }
        private void clearContainerDetailArea()
        {
            _container = new();
            _fgExportContainerDamages.Clear();
            _damages.Clear();
            _damage = new();
            _eir = new();
            _ventilationStatus = "";
            _inputYardLocation = "";
        }
        #endregion

        #region 照会
        private async Task InquireExportContainer()
        {
            try
            {
                List<MstContainer> containerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_inputContainerNo);
                //BookingIdと紐付くもののみ
                containerList.RemoveAll(c => !c.BookingId.HasValue || c.BookingId.Value == 0);
                if (containerList.Count == 0)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("データが見つかりません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _booking = await MstBookingQueryService.FetchByBookingIdAsync((int)containerList.First().BookingId);
                if (_booking == null)
                {
                    _booking = new();
                    return;
                }

                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAsync((int)containerList.First().PortScheduleId);
                _shippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_booking.ShippingCd);
                _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_booking.VesselCd);

                await loadFlexGridContainer();

            }
            catch (Exception ex)
            {
                //データが見つかりません。
                clearBasicInfoArea();
            }
        }

        private async Task InquireExportBooking()
        {
            try
            {
                _booking = await MstBookingQueryService.FetchByBookingNosync(_inputBookingNo);
                if (_booking == null)
                {
                    _errorTitle = "バリデーションエラー";
                    _errorMessages.Add("データが見つかりません。");
                    _showsErrorMessageModal = true;
                    _booking = new();
                    return;
                }

                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAsync((int)_booking.PortScheduleId);
                _shippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_booking.ShippingCd);
                _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_booking.VesselCd);

                await loadFlexGridContainer();

                ////手動で再描画
                //this.StateHasChanged();
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                clearBasicInfoArea();
            }
        }
        private async Task loadFlexGridContainer()
        {
            List<MstContainer> containerList;

            if (!string.IsNullOrEmpty(_inputContainerNo))
            {
                containerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_inputContainerNo);
                containerList.RemoveAll(x => x.BookingId != _booking.BookingId);
            }
            else
            {
                containerList = await MstContainerQueryService.FetchInManagementByBookingIdAsync(_booking.BookingId);
            }

            ////本来はReturnPlaceが管理外のものは対象外するのが正しいが、外部インベントリではCODECO連携ができない場合の補助的役割なので返却先のチェックは行わない
            //var terminals = await MsmTerminalQueryService.FetchAllAsync();
            ////ReturnPlaceが管理外のものは対象外
            //containerList.RemoveAll(c => !terminals.Any(t =>
            //    t.OwnershipFlg == 1 && //Managed
            //    t.TerminalType == 1 && //BondedArea
            //    t.TerminalCd == c.ReturnPlaceCd));

            //var workResults = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(containerList.ConvertAll(c => c.ContainerInfoId).ToList(), "VO", "3");

            foreach (var c in containerList)
            {
                var yard = await YotYardQueryService.FetchByContainerInfoIdAsync(c.ContainerInfoId);
                if (yard != null) continue; //非在庫のみ

                FGExportContainerInfo addItem = new()
                {
                    ContainerInfoId = c.ContainerInfoId,
                    ContainerNo = c.ContainerNo,
                    ContainerSize = c.ContainerSize,
                    ContainerType = c.ContainerType,
                    ContainerHeight = c.ContainerHeight,
                    SpecialRemarksCd = c.SpecialRemarksCd,
                    AsDryFlg = c.AsDryFlg.GetValueOrDefault() == 1,
                    DangerFlg = c.DangerFlg.GetValueOrDefault() == 1,
                    CyOpenDate = _portSchedule.CyOpenDate,
                    CreateDt = c.CreateDt,
                    UpdateDt = c.UpdateDt
                };
                _fgExportContainerInfos.Add(addItem);
            }

        }

        #endregion

        #region 選択
        private async Task<bool> SelectExportContainer()
        {
            try
            {
                _container = await MstContainerQueryService.FetchByContainerInfoIdAsync(_selectedExportContainerInfo.ContainerInfoId);
                if (_container == null) throw new StackedMessageExceptionBase("データが見つかりません");
                _damages = await MstDamageQueryService.FetchInByContainerInfoIdAsync(_selectedExportContainerInfo.ContainerInfoId);
                if (_damages.Count > 0)
                {
                    _damage = _damages.FirstOrDefault();
                }
                else
                {
                    _damage = new();
                }
                var ws = await YotWorkScheduleQueryService.FetchInByContainerInfoIdAsync(_selectedExportContainerInfo.ContainerInfoId);
                _eir = new();
                if (ws.Count > 0)
                {
                    //同じContainerInfoIdの作業(＝空VANピック時の作業)があれば、その時のEIR情報を取得
                    _eir = await YotEirQueryService.FetchByEirNoAsync(ws.LastOrDefault().EirNo);
                }

                var commons = await MsmCommonQueryService.FetchVentilationStatusesAsync();
                var common = commons.Find(c => c.CommonCd == _container.VentilatorOpeningDiv?.ToString());
                if (common != null)
                {
                    _ventilationStatus = common.Value2;
                }

                bool warningOccured = _portSchedule.CyOpenDate.HasValue && DateTime.Now.Date < _portSchedule.CyOpenDate.Value.Date;
                bool selectable = _container.PreEmplacementDate.HasValue && DateTime.Now.Date > _container.PreEmplacementDate.Value;

                if (warningOccured && !selectable)
                {
                    // エラー表示
                    throw new StackedMessageExceptionBase("処理日がCYオープン日を超えているため、選択できません。");
                }

                return true;
            }
            catch (StackedMessageExceptionBase e)
            {
                // エラー表示
                _errorTitle = "エラー";
                _errorMessages.Add(e.Message);
                _showsErrorMessageModal = true;
            }
            catch (Exception e)
            {
                throw (e);
            }
            return false;
        }

        private string VentilationStatus
        {
            get
            {
                //return (_container!=null && _container.ContainerInfoId >0)  ? _ventilationStatus : "";
                return _ventilationStatus;
            }
        }

        private async Task loadFlexGridDamage()
        {
            if (await GetFGExportContainerDamage())
            {

            }
            else
            {
                // エラー表示
                _errorTitle = "エラー";
                _errorMessages.Add("データを取得できませんでした。");
                _showsErrorMessageModal = true;
            }
        }

        private async Task<bool> GetFGExportContainerDamage()
        {
            _fgExportContainerDamages.Clear();
            if (_container == null || _container.ContainerInfoId == 0)
            {
                return false;
            }

            _damages = await MstDamageQueryService.FetchInByContainerInfoIdAsync(_container.ContainerInfoId);
            foreach (var dmg in _damages)
            {
                var item = new FGExportContainerDamage()
                {
                    DamageId = dmg.DamageId,
                    ContainerInfoId = dmg.ContainerInfoId,
                    DamagePointDtlCd = dmg.DamagePointDtlCd,
                    DamageSplitCd = dmg.DamageSplitCd,
                    DamagePartsCd = dmg.DamagePartsCd,
                    DamageContentsCd = dmg.DamageContentsCd,
                    DamageRemark = dmg.DamageRemark,
                    //DamageRepairDiv = dmg.DamageRepairDiv,
                    //DamageRepairCostDiv = dmg.DamageRepairCostDiv,
                    //DamagePartsName = "",
                    //DamageContentsName = "",
                    DamageRepairName = DamageRepairDiv.GetName(dmg.DamageRepairDiv),
                    DamageRepairCostName = DamageRepairCostDiv.GetName(dmg.DamageRepairCostDiv),
                    //LastUpdatedByCd = dmg.LastUpdatedByCd,
                    //CreateDt = dmg.CreateDt,
                    //UpdateDt = dmg.UpdateDt
                };
                _fgExportContainerDamages.Add(item);
            }

            return true;
        }

        private static class DamageRepairDiv
        {
            public static string GetName(int? div)
            {
                if (!div.HasValue) return "";

                if (div == 0) return "なし";
                if (div == 1) return "小修理";
                if (div == 2) return "大修理";
                if (div == 3) return "仮修理";
                if (div == 4) return "修理不要";

                return "";
            }
        }

        private static class DamageRepairCostDiv
        {
            public static string GetName(int? div)
            {
                if (!div.HasValue) return "";

                if (div == 0) return "なし";
                if (div == 1) return "荷主負担";
                if (div == 2) return "船社負担";
                if (div == 3) return "港運業者負担";

                return "";
            }
        }

        #endregion

        #region 確認画面イベント
        /// <summary>
        /// 閉じるボタンまたは「いいえ」ボタン
        /// </summary>
        /// <returns></returns>
        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = false;
                _showsErrorMessageModal = false;
                _isSearchProcess = false;
                _errorTitle = "";
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        /// <summary>
        /// 「はい」ボタン
        /// </summary>
        /// <returns></returns>
        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await RegistExport();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                _errorTitle = "登録エラー";
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;

            }
            finally
            {
                _showsConfirmationModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task RegistExport()
        {
            _errorMessages = await GateInWorkCreateTransactionService.CreateWorkExportInAsync(_inputUserName, _container, _inputYardLocation);
            if (_errorMessages.Count == 0)
            {
                //成功時に画面クリア
                clearSearchArea1();
                clearSearchArea2();
                clearBasicInfoArea();
                clearContainerDetailArea();
                ////手動で再描画
                //this.StateHasChanged();

                //Todo: EIR pdf出力？
                //window.open(data.eirUrl, "_blank");
                //メッセージ表示
                //mswShowEZMsgBoxServerRes(data, action);
            }
            else
            {
                // 失敗メッセージを表示
                _errorTitle = "登録エラー";
                _showsErrorMessageModal = true;
            }
        }

        private void ResetInputErrors()
        {
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputBookingNoBackColor = DefaultColor.BackColor;
            _inputUserNameBackColor = DefaultColor.BackColor;
            _inputGrossWeightBackColor = DefaultColor.BackColor;
            _inputGateRemarkBackColor = DefaultColor.BackColor;
            _inputCarrierJpBackColor = DefaultColor.BackColor;
            _inputOverTopBackColor = DefaultColor.BackColor;
            _inputOverWideLeftBackColor = DefaultColor.BackColor;
            _inputOverWideRightBackColor = DefaultColor.BackColor;
            _inputOverLengthFrontBackColor = DefaultColor.BackColor;
            _inputOverLengthAfterBackColor = DefaultColor.BackColor;
            _inputSeal1BackColor = DefaultColor.BackColor;
            _inputSeal2BackColor = DefaultColor.BackColor;
            _inputSeal3BackColor = DefaultColor.BackColor;
            _inputReseal1BackColor = DefaultColor.BackColor;
            _inputReseal2BackColor = DefaultColor.BackColor;
            _inputReseal3BackColor = DefaultColor.BackColor;
            _inputYardLocationBackColor = DefaultColor.BackColor;
        }

        private string GetSelectedRowStyle(FGExportContainerInfo selectedContainer, int rowIndex)
        {
            return _selectedExportContainerInfo == selectedContainer ? ListStyle.Row.Selected : "";
        }

        private void ContainerInfo_RowClick(DataGridRowClickEventArgs<FGExportContainerInfo> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfo_RowClick));
            try
            {
                if (selectRow.Item != null && _selectedExportContainerInfo == selectRow.Item)
                    _selectedExportContainerInfo = null;
                else
                    _selectedExportContainerInfo = selectRow.Item;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfo_RowClick));
        }

        #endregion

    }
}

