using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS192
{
    public partial class MS192 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS192;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmCustomsOfficeQueryService MsmCustomsOfficeQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalsQueryService MsmTerminalsQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsvAdminchangeNotificationNoSeq MsvAdminchangeNotificationNoSeq { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS192> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private readonly List<string> _statusList = new List<string> { "管理内", "管理切れ" };

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmTerminal> _msmTerminals = new();
        private List<MsmCustomsOffice> _msmCustomsOffices = new();
        private List<ContainerList> _containerList = new();
        private HashSet<ContainerList> _selectedContainerList = new();
        private List<string> _errorMessageList = new();

        private IMs192ExcelReader _excelReader = new Ms192ExcelReader();
        private IMs192ExcelWriter _excelWriter = new Ms192ExcelWriter();
        private AdminChangeRequest _adminChangeRequest = new AdminChangeRequest();
        private User _user = new();

        private string _userName = "";
        private string _containerNo = "";
        private string _shippingCd = "";
        MsmShippingLine? _selectedShippingLine;
        private string _pod = "";
        private string _shippingNmEng = "";
        private string _status = "";
        private string _nextTerminalCd = "";
        private string _inputContainerNoBackColor;
        private string _inputShippingCdBackColor;
        private string _inputStatusBackColor;
        private string _carryOutFromDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _carryOutToDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;

        private DateTime? _carryOutFromDate;
        private DateTime? _carryOutToDate;
        private DateTime? _deliveryDate;

        private int _outPutForm;
        private int _pdfDisplayPage = 1;
        private int _pdfPageCount = 1;

        private bool _showInputDeliveryDateModal = false;
        private bool _showOutputModal = false;
        private bool _showsPdfModal = false;
        private bool _isSearchProcess = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsLoadingIcon = false;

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
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
                _msmTerminals = await MsmTerminalsQueryService.FetchAllAsync();
                _msmCustomsOffices = await MsmCustomsOfficeQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async Task StatusSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(StatusSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _inputStatusBackColor = DefaultColor.BackColor;
                _status = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(StatusSelectBox_OnChange));
        }

        private async Task ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _shippingCd = e.Value.ToString();

                _selectedShippingLine = _msmShippingLineList.FindByShippingCd(_shippingCd);

                if (_selectedShippingLine != null)
                    _shippingNmEng = _selectedShippingLine.ShippingNmEng;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChange));
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ShowLoadingIcon();

                ValidateForSearch();

                if (_errorMessageList.Any())
                    return;

                await SearchContainerList(_carryOutFromDate, _carryOutToDate, _containerNo, _status, _shippingCd, _pod, _nextTerminalCd);

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
            }

            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private void ValidateForSearch()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateForSearch));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                if (_carryOutFromDate == null)
                    _errorMessageList.Add("「搬出日(From)」が選択されていません。");

                if (_carryOutToDate == null)
                    _errorMessageList.Add("「搬出日(To)」が選択されていません。");

                if (string.IsNullOrWhiteSpace(_containerNo) && string.IsNullOrWhiteSpace(_status))
                {
                    _errorMessageList.Add("「コンテナ番号」または「ステータス」が入力されていません。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _inputStatusBackColor = DefaultColor.ErrorColor;
                }

                if (!string.IsNullOrWhiteSpace(_status) && string.IsNullOrWhiteSpace(_shippingCd))
                {
                    _errorMessageList.Add("「船社」が選択されていません。");
                    _inputShippingCdBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateForSearch));
        }

        private async ValueTask SearchContainerList(DateTime? carryOutFromDate, DateTime? carryOutToDate, string containerNo, string status, string shippingCd, string pod, string nextTerminalCd)
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchContainerList));
            try
            {
                var operationCd = "IO";

                _containerList.Clear();
                _selectedContainerList = new();

                var yotWorkResult = await YotWorkResultQueryService.FetchBetweenByWorkEndDt(carryOutFromDate, carryOutToDate);

                if (!string.IsNullOrWhiteSpace(_containerNo))
                    yotWorkResult = yotWorkResult.Where(x => x.ContainerNo == _containerNo).ToList();

                if (_status.Equals("管理内"))
                    yotWorkResult = yotWorkResult.Where(x => x.OperationCd != operationCd).ToList();

                if (_status.Equals("管理切れ"))
                    yotWorkResult = yotWorkResult.Where(x => x.OperationCd == operationCd).ToList();

                List<int> containerInfoIds = new List<int>();

                if (!string.IsNullOrWhiteSpace(nextTerminalCd))
                {
                    yotWorkResult.RemoveAll(x => x.NextTerminalCd != nextTerminalCd);
                }

                foreach (var item in yotWorkResult)
                {
                    var containerInfoId = item.ContainerInfoId;
                    containerInfoIds.Add(Convert.ToInt32(containerInfoId));
                }

                if (!yotWorkResult.Any())
                {
                    _errorMessageList.Add("データが見つかりません。");
                    return;
                }

                var mstContainerList = await MstContainerQueryService.FetchByShippingCdAndContainerInfoIdAndPodAsync(_shippingCd, containerInfoIds, pod);

                if (!mstContainerList.Any())
                {
                    _errorMessageList.Add("データが見つかりません。");
                    return;
                }

                int rowNumber = 0;
                foreach (var mstContainer in mstContainerList)
                {
                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var workResult = yotWorkResult.Where(c => c.ContainerInfoId == mstContainer.ContainerInfoId)
                        .OrderByDescending(x => x.WorkEndDt)
                        .FirstOrDefault();
                    var mstBls = mstContainer.Bls;
                    var mstBl = new MstBl();
                    var msmShippingLine = _msmShippingLineList.FindByShippingCd(mstContainer.ShippingCd);

                    if (mstPermission == null)
                        mstPermission = new MstPermission();

                    if (workResult == null)
                        workResult = new YotWorkResult();

                    if (mstBls.Any())
                        mstBl = mstBls.FirstOrDefault();

                    rowNumber = rowNumber + 1;
                    _containerList.Add(new ContainerList(mstContainer, mstPermission, workResult, mstBl, msmShippingLine, rowNumber, _msmCustomsOffices));
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SearchContainerList));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _isSearchProcess = false;
                    _deliveryDate = null;
                    _showsSavedMessageModal = false;
                    _showsConfirmationModal = false;
                    _errorMessageList.Clear();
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

        private async Task OutputButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OutputButton_OnClickAsync));
            try
            {
                if (!IsSelectedContainer())
                    _errorMessageList.Add("行が選択されていません。");
                else
                    ValidateDeliveryDate();

                if (_errorMessageList.Any())
                    return;

                ResetInputError();

                await ShowOutputModal();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OutputButton_OnClickAsync));
        }

        private void ValidateDeliveryDate()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateDeliveryDate));
            try
            {
                var isEmptyDateExist = _selectedContainerList.Any(c => c.DeliveryDate == "");

                if (isEmptyDateExist)
                    _errorMessageList.Add("「引渡日」が入力されていません。");
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateDeliveryDate));
        }

        private async Task InputDeliveryDateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InputDeliveryDateButton_OnClickAsync));
            try
            {
                if (!IsSelectedContainer())
                {
                    _errorMessageList.Add("行が選択されていません。");
                    return;
                }

                _showInputDeliveryDateModal = true;
                _deliveryDate = null;
                var tmp = _selectedContainerList.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.WorkEndDate)).WorkEndDate;
                DateTime deliveryDate;
                if (DateTime.TryParse(tmp, out deliveryDate))
                {
                    _deliveryDate = deliveryDate;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InputDeliveryDateButton_OnClickAsync));
        }

        private async Task InputBulkDeliveryDateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InputBulkDeliveryDateButton_OnClickAsync));
            try
            {
                if (!IsSelectedContainer())
                {
                    _errorMessageList.Add("行が選択されていません。");
                    return;
                }

                _selectedContainerList.ToList().ForEach(container => container.DeliveryDate = container.WorkEndDate);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InputBulkDeliveryDateButton_OnClickAsync));
        }

        private async Task CancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CancelButton_OnClickAsync));
            try
            {
                _showInputDeliveryDateModal = false;
                _deliveryDate = null;
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CancelButton_OnClickAsync));
        }

        private bool IsSelectedContainer()
        {
            return _selectedContainerList?.Any(x => x is not null) ?? false;
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputStatusBackColor = DefaultColor.BackColor;
                _inputShippingCdBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }

        private async Task ShowOutputModal()
        {
            _adminChangeRequest = new();
            _adminChangeRequest.Address = _selectedShippingLine?.AdminAddress ?? "";
            _adminChangeRequest.Name = _selectedShippingLine?.NmOfRepresentative ?? "";
            _adminChangeRequest.NotificationNo = await GetNotificationNo();

            _showOutputModal = true;
        }

        private async Task<string> GetNotificationNo()
        {
            var ret = _selectedShippingLine?.ShippingCd ?? "";
            if (ret.Length > 3)
            {
                ret = ret.Substring(0, 3);
            }
            var seq = await MsvAdminchangeNotificationNoSeq.GetSequenceAsync();
            ret += seq.ToString("0000");
            return ret;
        }

        private async Task OkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OkButton_OnClickAsync));
            try
            {
                if (_deliveryDate == null)
                {
                    _errorMessageList.Add("「引渡日」が選択されていません。");
                    return;
                }

                foreach (var item in _selectedContainerList)
                {
                    item.DeliveryDate = _deliveryDate.Value.ToString("yyyy/MM/dd");
                }

                _showInputDeliveryDateModal = false;
                _deliveryDate = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OkButton_OnClickAsync));
        }

        private async Task ExportButton_OnClickAsyn()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportButton_OnClickAsyn));
            try
            {
                var radioValue = _outPutForm;

                if (_errorMessageList.Any())
                    return;

                _showOutputModal = false;
                if (_outPutForm == 0)
                    ExportExcelFile();
                else
                    ExportPdfFile();

                await SaveOutPutDate();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportButton_OnClickAsyn));
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                ValidateForSave();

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

        private void ValidateForSave()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateForSave));
            try
            {
                _errorMessageList.Clear();

                if (!_containerList.Any())
                    _errorMessageList.Add("Container情報が存在しません。");

                if (!IsSelectedContainer())
                    _errorMessageList.Add("行が選択されていません。");

                var containerToSave = _selectedContainerList.FirstOrDefault(r => string.IsNullOrWhiteSpace(r.ContainerNo));

                if (containerToSave != null)
                {
                    _errorMessageList.Add("コンテナ番号が入力されていない");
                    return;
                }

                var isNullDeliveryDate = 0;

                foreach (var container in _containerList)
                {
                    if (string.IsNullOrWhiteSpace(container.DeliveryDate))
                    {
                        isNullDeliveryDate++;
                        continue;
                    }
                }

                if (_containerList.Count == isNullDeliveryDate)
                {
                    _errorMessageList.Add("「引渡日」が設定されていません。");
                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateForSave));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                foreach (var container in _containerList)
                {
                    if (!string.IsNullOrWhiteSpace(container.DeliveryDate))
                        await MstPermissionCommandService.MS192UpdateAsync(container, _userName);
                }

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

        private async ValueTask CountDownPdfPageAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _pdfDisplayPage = Math.Max(1, Math.Min(_selectedContainerList.Count, _pdfDisplayPage - 1));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CountUpPdfPageAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _pdfDisplayPage = Math.Max(1, Math.Min(_selectedContainerList.Count, _pdfDisplayPage + 1));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async void ExportExcelFile()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportExcelFile));
            try
            {
                var templateAbsoluteFilePath = "";
                var exportFileName = "";
                var adminChangeNoAttachmentFile = "管理者変更報告書_NoAttachedSheet.xlsx";
                var adminChangeWithAttachmentFile = "管理者変更報告書_WithAttachedSheet.xlsx";

                var templateFilePath = "wwwroot/template/";

                if (IsSelectingOneContainer())
                {
                    templateAbsoluteFilePath = Path.Combine(templateFilePath, adminChangeNoAttachmentFile);
                    exportFileName = adminChangeNoAttachmentFile;
                }
                else
                {
                    templateAbsoluteFilePath = Path.Combine(templateFilePath, adminChangeWithAttachmentFile);
                    exportFileName = adminChangeWithAttachmentFile;
                }

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportExcelDataList = CreateExportExcelData();

                var exportStream = await _excelWriter.ExcelWriter(excelWorkbook, _adminChangeRequest, exportExcelDataList);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, exportFileName);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportExcelFile));
        }

        private async void ExportPdfFile()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportPdfFile));
            try
            {
                _pdfPageCount = Math.Max(1, Math.Min(2, _selectedContainerList.Count));
                _showsPdfModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportPdfFile));
        }

        private async Task SaveOutPutDate()
        {
            var outPutdate = DateTime.Now;
            foreach (var item in _selectedContainerList)
            {
                await MstContainerCommandService.SaveContainerAdminchangeNotificationNoAsync(
                    item.ContainerInfoId, _adminChangeRequest.NotificationNo, outPutdate, _user);

                item.NotificationNo = _adminChangeRequest.NotificationNo;
                item.OutputDate = outPutdate.ToString("yyyy/MM/dd");
            }
        }

        private void ClosePdf()
        {
            _showsPdfModal = false;
        }

        private List<ExportExcelData> CreateExportExcelData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateExportExcelData));
            var exportDataList = new List<ExportExcelData>();
            try
            {
                var rowNo = 1;

                foreach (var selectedContainer in _selectedContainerList)
                {
                    var exportData = new ExportExcelData(selectedContainer, rowNo, _adminChangeRequest.MemoFlg);
                    exportDataList.Add(exportData);
                    rowNo++;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateExportExcelData));
            return exportDataList;
        }

        private bool IsSelectingOneContainer()
        {
            return _selectedContainerList?.Count(x => x is not null) == 1;
        }

        private bool HidePdf() => !ShowPdf();

        private bool ShowPdf() => _showsPdfModal == true;

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedContainerList.Count}/{_containerList.Count}";

        private string GetSelectedRowStyle(ContainerList importContainer, int rowIndex)
        {
            return _selectedContainerList.Contains(importContainer) ? ListStyle.Row.Selected : "";
        }

        private async Task CarryOutFromDate_OnChangeAsync(ChangeEventArgs e)
        {
            _carryOutFromDateTextColor = DefaultColor.DateEmptyTextColor;
            _carryOutFromDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _carryOutFromDate = Convert.ToDateTime(e.Value);
            _carryOutFromDateTextColor = DefaultColor.TextColor;
        }

        private async Task CarryOutToDate_OnChangeAsync(ChangeEventArgs e)
        {
            _carryOutToDateTextColor = DefaultColor.DateEmptyTextColor;
            _carryOutToDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _carryOutToDate = Convert.ToDateTime(e.Value);
            _carryOutToDateTextColor = DefaultColor.TextColor;
        }

        private async Task DeliveryDate_OnChangeAsync(ChangeEventArgs e)
        {
            _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;
            _deliveryDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _deliveryDate = Convert.ToDateTime(e.Value);
            _deliveryDateTextColor = DefaultColor.TextColor;
        }
    }
}
