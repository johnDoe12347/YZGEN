using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS183
{
    public partial class MS183 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS183;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS183> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private List<MsmShippingLine> _shippingCdList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<MstPermission> _mstPermissionList = new();
        private List<ReexportPeriodDataForGridView> _reexportPeriodGridViewDataList = new();
        private HashSet<ReexportPeriodDataForGridView> _selectedReexportPeriodList = new();
        private List<ContainerInformation> _containerInformationList = new();
        private List<string> _errorMessageList = new();
        private List<string> _checkDigitErrorContainerNumbers = new();

        private IMs183ExcelReader _excelReader = new Ms183ExcelReader();
        private IMs183ExcelWriter _excelWriter = new Ms183ExcelWriter();
        private User _user = new();
        private ReexportPeriodExtension _reexportPeriodInformation = new();

        private DateTime? _reexportDeadlineTo = null;
        private DateTime? _reexportPeriodFrom = null;
        private DateTime? _reexportPeriodTo = null;

        private string _shippingCd = "";
        private string _userName = "";
        private string _inputAddressBackColor;
        private string _inputNameBackColor;
        private string _inputExportPlanLocationBackColor;
        private string _inputExportPlanDateBackColor;
        private string _inputExtensionPeriodFromDateBackColor;
        private string _inputExtensionPeriodToDateBackColor;
        private string _inputOltPermissionNo;
        private string _inputReasonForExtensionBackColor;

        private int _outPutForm;

        private bool _showsOutputApplicationFormModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _isSearchProcess = false;
        private bool _showsLoadingIcon = false;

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

        private async ValueTask LoadMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadMasterDataAsync));
            try
            {
                _shippingCdList = await MsmShippingLineQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterDataAsync));
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ShowLoadingIcon();

                _containerInformationList.Clear();
                ClearContainerList();

                if (_errorMessageList.Any())
                    return;

                await CreateDisplayData();

                if (_errorMessageList.Any())
                    return;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                List<ReexportPeriodDataForGridView> reexportPeriodDataForGridViewList = new List<ReexportPeriodDataForGridView>();

                var permissionList = await MstPermissionQueryService.FetchByReexportPeriodAsync(_reexportDeadlineTo);

                if (!permissionList.Any())
                {
                    _errorMessageList.Add("データが見つかりません。(許可情報)");
                    Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
                    return;
                }

                var containerInfoIdList = permissionList
                    .Select(permission => permission.ContainerInfoId.ToString())
                    .ToList();

                var containerList = await MstContainerQueryService.FetchByContainerInfoIdListAndIsSocAndOperatorCdAsync(containerInfoIdList, _shippingCd, _user.OperatorCode.Value);
                containerList = GetManagedContainer(containerList);
                if (!containerList.Any())
                {
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
                    return;
                }

                List<ReexportPeriodDataForGridView> reexportPeriodDataForGridView = new();
                int rowNumber = 0;

                //_isSocがtrueの場合には、trueのデータのみ取得し、falseの場合は無差別にデータを取得する
                foreach (var mstPermission in permissionList)
                {
                    var mstContainer = containerList.FindByContainerInfoId(Convert.ToInt32(mstPermission.ContainerInfoId));

                    if (mstContainer == null)
                        continue;

                    rowNumber = rowNumber + 1;
                    var containerDataForView = new ReexportPeriodDataForGridView(mstContainer, mstPermission, rowNumber);
                    reexportPeriodDataForGridViewList.Add(containerDataForView);
                }

                _reexportPeriodGridViewDataList = reexportPeriodDataForGridViewList;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                _reexportPeriodGridViewDataList = new();
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private List<MstContainer> GetManagedContainer(List<MstContainer> containers)
            => containers.Where(c => InventoryStatus.IsManage(c.InventoryStatus))
                .ToList();

        //再輸出期間延長承認申請書出力画面の出力ボタン
        private async Task ExecuteChangeReexportPeriodButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExecuteChangeReexportPeriodButton_OnClick));
            try
            {
                ValidateReexportPeriodInformation();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExecuteChangeReexportPeriodButton_OnClick));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                if (_outPutForm == 0)
                    ExecuteChangeReexportPeriod();
                else
                    ExecutePdfChangeReexportPeriod();

                CommitReexportPeriod();
                await MstPermissionCommandService.MS183UpdateAsync(_selectedReexportPeriodList.ToList(), _userName);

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

        private async Task CloseDialog()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialog));
            try
            {
                await Task.Run(() =>
                {
                    _showsSavedMessageModal = false;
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

        private void CommitReexportPeriod()
        {
            foreach (var reexportPeriod in _selectedReexportPeriodList)
            {
                reexportPeriod.ReexportPeriodFrom = _reexportPeriodInformation.ExtensionPeriodFrom?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                reexportPeriod.ReexportPeriodTo = _reexportPeriodInformation.ExtensionPeriodTo?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            }
        }

        private async void ExecutePdfChangeReexportPeriod()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExecutePdfChangeReexportPeriod));
            try
            {

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExecutePdfChangeReexportPeriod));
        }

        private async Task ReadExcelButton_OnClickAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcelButton_OnClickAsync));
            try
            {
                _reexportPeriodGridViewDataList.Clear();
                _selectedReexportPeriodList.Clear();
                await ReadExcelAsync(e.File);
            }
            catch (FileFormatException ex)
            {
                _errorMessageList.Add(ex.Message);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessageList.Add(ex.Message);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("読み込んだファイルと一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcelButton_OnClickAsync));
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            _containerInformationList = await _excelReader.ReadAllAsync(file);

            if (!_containerInformationList.Any())
            {
                _errorMessageList.Add("コンテナ情報が設定されていません。");
                return;
            }

            ValidateCheckDigit();
            await LoadContainerInfosAsync();
        }

        private async ValueTask LoadContainerInfosAsync()
        {
            int rowNumber = 0;
            foreach (var container in _containerInformationList)
            {
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(container.ContainerNo);
                if (msmContainer == null) continue;

                var mstContainer = await MstContainerQueryService.FetchManageContainerByContainerNoAsync(msmContainer.ContainerNo);
                if (mstContainer == null) continue;

                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                rowNumber = rowNumber + 1;
                _reexportPeriodGridViewDataList.Add(new ReexportPeriodDataForGridView(msmContainer, mstContainer, mstPermission, container, rowNumber));
            }

            if (!_reexportPeriodGridViewDataList.Any())
                throw new DataNotFoundException();

            await MstPermissionCommandService.MS183UpdateAsync(_reexportPeriodGridViewDataList, _userName);
        }

        private async Task ClearContainerListButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearContainerListButton_OnClick));
            try
            {
                ClearContainerList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerListButton_OnClick));
        }

        private async Task OpenOutputApplicationFormModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenOutputApplicationFormModalButton_OnClick));
            try
            {
                if (!IsSelectedReexportPeriod())
                {
                    _errorMessageList.Add("行が選択されていません。");
                    return;
                }

                var msmShippingLine = new MsmShippingLine();

                if (IsSamedShippingCd())
                    msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_selectedReexportPeriodList.First().ShippingCd);

                if (msmShippingLine == null)
                {
                    _errorMessageList.Add("船社「" + _selectedReexportPeriodList.First().ShippingCd + "」を船社マスタ登録してください。");
                    return;
                }

                ResetInputError();

                var selectedReexportPeriod = _selectedReexportPeriodList.Any(x => string.IsNullOrWhiteSpace(x.ReexportPeriodTo));
                DateTime? reExportPeriodFrom = null;
                DateTime? reExportPeriodTo = null;

                if (!selectedReexportPeriod)
                {
                    var nowExportPeriodTo = DateTime.Parse(_selectedReexportPeriodList.OrderByDescending(x => x.ReexportPeriodTo).First().ReexportPeriodTo);
                    reExportPeriodFrom = nowExportPeriodTo.AddDays(1); //今の期間Toの翌日が次の期間From
                    reExportPeriodTo = nowExportPeriodTo.AddYears(1); //一年延長する
                }

                _reexportPeriodInformation = new()
                {
                    Address = msmShippingLine.AdminAddress,
                    Name = msmShippingLine.NmOfRepresentative,
                    ExportPlanDate = reExportPeriodTo,
                    ExportPlanLocation = "JPUKB",
                    ExtensionPeriodFrom = reExportPeriodFrom,
                    ExtensionPeriodTo = reExportPeriodTo
                };

                OpenOutputApplicationFormModal();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OpenOutputApplicationFormModalButton_OnClick));
        }

        private bool IsSamedShippingCd()
        {
            return _selectedReexportPeriodList.DistinctBy(x => x.ShippingCd).Count() == 1;
        }

        private async Task CancelOutputApplicationFormButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CancelOutputApplicationFormButton_OnClick));
            try
            {
                CloseOutputApplicationFormModal();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CancelOutputApplicationFormButton_OnClick));
        }

        private async ValueTask SetUserInfomationAsync()
        {

            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await AuthenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        ////＜ボタン押下処理＞
        //private async ValueTask SearchReexportContainersAsync()
        //{
        //    ValidateForSearch();
        //    //①対象コンテナリストをクリアする
        //    ClearReexportPeriodAsync();
        //    //②検索条件に一致するコンテナ情報を対象コンテナリストに一覧表示する
        //    await SetReexportContainerListAsync();
        //}

        private async void ExecuteChangeReexportPeriod()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExecuteChangeReexportPeriod));
            try
            {
                var templateAbsoluteFilePath = "";
                var exportFileName = "";
                var reexportNoAttachmentFile = "再輸出期間延長申請書_NoAttachedSheet.xlsx";
                var reexportWithAttachmentFile = "再輸出期間延長申請書_WithAttachedSheet.xlsx";

                var templateFilePath = "wwwroot/template/";

                if (IsSelectingReexportPeriod())
                {
                    templateAbsoluteFilePath = Path.Combine(templateFilePath, reexportNoAttachmentFile);
                    exportFileName = reexportNoAttachmentFile;
                }
                else
                {
                    templateAbsoluteFilePath = Path.Combine(templateFilePath, reexportWithAttachmentFile);
                    exportFileName = reexportWithAttachmentFile;
                }

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var reexportDataList = CreateExportData();

                var exportStream = await _excelWriter.ExcelWriter(excelWorkbook, _reexportPeriodInformation, reexportDataList);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, exportFileName);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExecuteChangeReexportPeriod));
        }

        private bool IsSelectingReexportPeriod()
        {
            return _selectedReexportPeriodList?.Count(x => x is not null) == 1;
        }

        private bool IsSelectedReexportPeriod()
        {
            return _selectedReexportPeriodList?.Any(x => x is not null) ?? false;
        }

        private void ClearContainerList()
        {
            _reexportPeriodGridViewDataList = new();
            _selectedReexportPeriodList = new();
        }

        private void OpenOutputApplicationFormModal()
        {
            _showsOutputApplicationFormModal = true;
        }

        private void CloseOutputApplicationFormModal()
        {
            _showsOutputApplicationFormModal = false;
        }

        private void ValidateReexportPeriodInformation()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateReexportPeriodInformation));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                if (_reexportPeriodInformation.ExportPlanDate == null)
                {
                    _errorMessageList.Add("「輸出予定年月日」を入力してください。");
                    _inputExportPlanDateBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_reexportPeriodInformation.ExportPlanLocation))
                {
                    _errorMessageList.Add("「輸出予定地」を入力してください。");
                    _inputExportPlanLocationBackColor = DefaultColor.ErrorColor;
                }

                if (_reexportPeriodInformation.ExtensionPeriodFrom == null)
                {
                    _errorMessageList.Add("「延長期間From」を入力してください。");
                    _inputExtensionPeriodFromDateBackColor = DefaultColor.ErrorColor;
                }

                if (_reexportPeriodInformation.ExtensionPeriodTo == null)
                {
                    _errorMessageList.Add("「延長期間To」を入力してください。");
                    _inputExtensionPeriodToDateBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_reexportPeriodInformation.ReasonForExtension))
                {
                    _errorMessageList.Add("「延長理由」を入力してください。");
                    _inputReasonForExtensionBackColor = DefaultColor.ErrorColor;
                }

                if (_reexportPeriodInformation.ExtensionPeriodFrom > _reexportPeriodInformation.ExtensionPeriodTo)
                {
                    _errorMessageList.Add("FromとToの日付が逆転しています。");
                    _inputExtensionPeriodFromDateBackColor = DefaultColor.ErrorColor;
                    _inputExtensionPeriodToDateBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateReexportPeriodInformation));
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputAddressBackColor = DefaultColor.BackColor;
                _inputNameBackColor = DefaultColor.BackColor;
                _inputExportPlanLocationBackColor = DefaultColor.BackColor;
                _inputExportPlanDateBackColor = DefaultColor.BackColor;
                _inputExtensionPeriodFromDateBackColor = DefaultColor.BackColor;
                _inputExtensionPeriodToDateBackColor = DefaultColor.BackColor;
                _inputReasonForExtensionBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }

        private List<ReexportExcelData> CreateExportData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateExportData));
            var reexportDataList = new List<ReexportExcelData>();
            try
            {
                var rowNo = 1;

                foreach (var reexportPeriod in _selectedReexportPeriodList)
                {
                    var reexportData = new ReexportExcelData(reexportPeriod, _reexportPeriodInformation, rowNo);
                    reexportDataList.Add(reexportData);
                    rowNo++;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateExportData));
            return reexportDataList;
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _isSearchProcess = false;
                    _errorMessageList.Clear();
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private void ValidateCheckDigit()
        {
            _checkDigitErrorContainerNumbers = new();

            foreach (var container in _containerInformationList)
            {
                try
                {
                    if (!container.ContainerNo.MatchesCheckDigitFormat())
                        _checkDigitErrorContainerNumbers.Add(container.ContainerNo);
                }
                catch (ArgumentException ex)
                {
                    _checkDigitErrorContainerNumbers.Add(container.ContainerNo);
                }
            }

            if (_checkDigitErrorContainerNumbers.Any())
                throw new ArgumentException();
        }

        private async ValueTask ContinueExcelLoadingAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await LoadContainerInfosAsync();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("読み込んだファイルと一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string CurrentSelectedReexportPeriodDataCountLabel
            => $"選択中：{_selectedReexportPeriodList.Count}/{_reexportPeriodGridViewDataList.Count}";

        private string GetSelectedReexportPeriodDataRowStyle(ReexportPeriodDataForGridView reexportPeriodData, int rowIndex)
        {
            return _selectedReexportPeriodList.Contains(reexportPeriodData) ? ListStyle.Row.Selected : "";
        }
    }
}
