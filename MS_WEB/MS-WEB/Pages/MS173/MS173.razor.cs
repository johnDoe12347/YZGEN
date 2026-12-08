using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using System.Text;

namespace MS_WEB.Pages.MS173
{
    public partial class MS173 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS173;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstNaccsQueryService MstNaccsQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstNaccsCommandService MstNaccsCommandService { get; set; } = null!;
        [Inject]
        public IMstEdiMonitorCommandService MstEdiMonitorCommmandService { get; set; } = null!;
        [Inject]
        public IMstEdiMonitorService MstEdiMonitorService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public FileUploader FileUploader { get; set; } = null!;
        [Inject]
        public ILogger<MS173> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private int _searchMode = 3;

        private List<NaccsEdiDataForGridView> _editedNaccsList = new();
        private HashSet<NaccsEdiDataForGridView> _selectedNaccsEdiList = new();
        private List<MstNacc> _mstNaccsList = new();
        private List<MsmCommon> _msmCommonNaccsTypeNameList = new();
        private List<MstEdiMonitor> _mstEdiMonitorList = new();
        private List<string> _errorMessageList = new();

        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private string _userName = "";
        private string _operatorCd;
        private string _processTimeFromTextColor = DefaultColor.TextColor;
        private string _processTimeFromBackColor = DefaultColor.BackColor;
        private string _processTimeToTextColor = DefaultColor.TextColor;
        private string _processTimeToBackColor = DefaultColor.BackColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private DateTime? _processTimeFrom;
        private DateTime? _processTimeTo;

        private NaccsUploader _naccsUploader;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                _naccsUploader = new(FileUploader);
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await PrepareProcessTimeFromAndTo();
                await LoadLatestNaccsDataAsync();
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

        private async ValueTask PrepareProcessTimeFromAndTo()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareProcessTimeFromAndTo));
            try
            {
                int _minuteOneDayOrSecond = -1;
                int _plusOneDay = 1;

                _processTimeFrom = DateTime.Now.Date.AddDays(_minuteOneDayOrSecond);
                _processTimeTo = DateTime.Now.Date.AddDays(_plusOneDay).AddSeconds(_minuteOneDayOrSecond);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareProcessTimeFromAndTo));
        }

        private async ValueTask LoadLatestNaccsDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestNaccsDataAsync));
            try
            {
                //_mstNaccsList = await MstNaccsQueryService.FetchByProcessTimeFromAndToAsync(_processTimeFrom, _processTimeTo);
                //_mstNaccsList = _mstNaccsList.Where(n => n.NaccsType == _naccsType)
                //    .OrderByDescending(n => n.ProcessTime)
                //    .ThenByDescending(n => n.NaccsId)
                //    .ToList();
                _selectedNaccsEdiList.Clear();

                var ediType = "";

                if (_searchMode == 3)
                    ediType = "EDI";
                else if (_searchMode == 4)
                    ediType = "NACCS";
                else
                    ediType = "Colins";

                _mstEdiMonitorList = await MstEdiMonitorService.FetchByEdiTypeOperatorCdProcessTimeFromAndToAsync(ediType, _operatorCd, _processTimeFrom, _processTimeTo);

                _editedNaccsList.Clear();

                if (_mstEdiMonitorList == null || _mstEdiMonitorList.Count == 0)
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                }
                else
                {
                    _msmCommonNaccsTypeNameList = await MsmCommonQueryService.FetchNaccsTypeNamesAsync();
                    CreateDataForView();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestNaccsDataAsync));
        }

        private void CreateDataForView()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDataForView));
            try
            {
                //_selectedNaccsEdiList.Clear();

                foreach (var ediMonitor in _mstEdiMonitorList)
                {
                    NaccsEdiDataForGridView editedNaccs = new NaccsEdiDataForGridView(ediMonitor);

                    _editedNaccsList.Add(editedNaccs);
                }

                //foreach (var naccs in _mstNaccsList)
                //{
                //    NaccsEdiDataForGridView editedNaccs = new NaccsEdiDataForGridView(naccs);

                //    editedNaccs.NaccsTypeName = _msmCommonNaccsTypeNameList.FindNaccsTypeNameByNaccsType(editedNaccs.NaccsType.ToString());
                //    editedNaccs.LastUpdatedByCd = _userName;

                //    _editedNaccsList.Add(editedNaccs);
                //}
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDataForView));
        }

        private async Task SwitchNaccsEdi_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _searchMode = int.TryParse(e?.Value?.ToString(), out var value) ? value : 3;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                ValidateForProcessTime();

                if (_errorMessageList.Any())
                    return;

                _crudMode = CrudMode.Read;

                await LoadLatestNaccsDataAsync();

                if (_errorMessageList.Any())
                    return;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private void ValidateForProcessTime()
        {
            _processTimeFromBackColor = DefaultColor.BackColor;
            _processTimeToBackColor = DefaultColor.BackColor;

            if (_processTimeFrom == null)
            {
                _processTimeFromBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("[処理日時 From] を入力してください。");
            }

            if (_processTimeTo == null)
            {
                _processTimeToBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("[処理日時 To] を入力してください。");
            }

            if (_processTimeTo < _processTimeFrom)
            {
                _processTimeToBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("日付項目 [処理日時 To] が正しくありません。");
            }
        }

        private async Task ResendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResendButton_OnClickAsync));
            try
            {
                if (_errorMessageList.Any())
                    return;

                _crudMode = CrudMode.Update;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResendButton_OnClickAsync));
        }

        private async Task DownloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadButton_OnClickAsync));
            try
            {
                if (!_selectedNaccsEdiList.Any())
                    return;

                var path = _selectedNaccsEdiList.First().NaccsReceiveFile;
                await DownloadFileAsync(path);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadButton_OnClickAsync));
        }

        private async Task UploadButton_OnClickAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(UploadButton_OnClickAsync));
            try
            {
                var naccs = new MstNacc()
                {
                    NaccsType = _searchMode,
                    NaccsFolder = "RC2", // Terminal
                };
                await _naccsUploader.UploadAsync(e.File, naccs);
                //await CreateDataAsync(naccs);

                await LoadLatestNaccsDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(UploadButton_OnClickAsync));
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));
            try
            {
                if (_errorMessageList.Any())
                    return;

                _crudMode = CrudMode.Delete;
                _showsConfirmationModal = true;

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                {
                    await MstNaccsCommandService.DeleteAsync(_selectedNaccsEdiList.ToList());
                    await MstEdiMonitorCommmandService.DeleteAsync(_selectedNaccsEdiList.ToList());
                }
                else if (_crudMode == CrudMode.Update)
                {
                    await MstNaccsCommandService.UpdateAsync(_selectedNaccsEdiList.ToList());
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
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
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

                await LoadLatestNaccsDataAsync();
                await CloseDialog();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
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
                    _crudMode = CrudMode.Read;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialog));
        }

        private async ValueTask DownloadFileAsync(string path)
        {
            var encoding = Encoding.UTF8;
            //var encoding = Encoding.GetEncoding("Shift_JIS");

            using StreamReader streamReader = new(path, encoding);
            string text = streamReader.ReadToEnd();

            byte[] buffer = encoding.GetBytes(text);
            using MemoryStream memoryStream = new(buffer);
            await FileDownloader.DownloadAsync(memoryStream, Path.GetFileName(path));
        }

        private async ValueTask CreateDataAsync(MstNacc naccs)
        {
            await MstNaccsCommandService.CreateAsync(new() { naccs });
        }

        private string GetDownloadFileName()
        {
            return @"edi.txt";
        }

        private bool IsSelectingNaccs()
        {
            return _selectedNaccsEdiList.Count > 0;
        }

        private string CurrentSelectedDataCountLabel
            => $"選択中：{_selectedNaccsEdiList.Count}/{_editedNaccsList.Count}";

        private string GetSelectedNaccsEdiDataForGridViewRowStyle(NaccsEdiDataForGridView naccsEdiDataForGridView, int rowIndex)
        {
            return _selectedNaccsEdiList.Contains(naccsEdiDataForGridView) ? ListStyle.Row.Selected : "";
        }

        private async Task ProcessTimeFrom_OnChangeAsync(ChangeEventArgs e)
        {
            _processTimeFromTextColor = DefaultColor.DateEmptyTextColor;
            _processTimeFrom = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _processTimeFrom = Convert.ToDateTime(e.Value);
            _processTimeFromTextColor = DefaultColor.TextColor;
        }

        private async Task ProcessTimeTo_OnChangeAsync(ChangeEventArgs e)
        {
            _processTimeToTextColor = DefaultColor.DateEmptyTextColor;
            _processTimeTo = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _processTimeTo = Convert.ToDateTime(e.Value);
            _processTimeToTextColor = DefaultColor.TextColor;
        }
    }
}
