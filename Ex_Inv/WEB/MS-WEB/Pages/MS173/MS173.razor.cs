using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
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
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public FileUploader FileUploader { get; set; } = null!;
        [Inject]
        public ILogger<MS173> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private int _naccsType = 3;

        private List<NaccsEdiDataForGridView> _editedNaccsList = new();
        private HashSet<NaccsEdiDataForGridView> _selectedNaccsEdiList = new();
        private List<MstNacc> _mstNaccsList = new();
        private List<MsmCommon> _msmCommonNaccsTypeNameList = new();
        private List<string> _errorMessageList = new();

        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private string _userName = "";
        private string _operatorCd;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private DateTime _processTimeFrom;
        private DateTime _processTimeTo;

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
                _mstNaccsList = await MstNaccsQueryService.FetchByProcessTimeFromAndToAsync(_processTimeFrom, _processTimeTo);
                _mstNaccsList = _mstNaccsList.Where(n => n.NaccsType == _naccsType)
                    .OrderByDescending(n => n.ProcessTime)
                    .ThenByDescending(n => n.NaccsId)
                    .ToList();

                if (_mstNaccsList == null || _mstNaccsList.Count == 0)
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
                _selectedNaccsEdiList.Clear();
                _editedNaccsList.Clear();
                foreach (var naccs in _mstNaccsList)
                {
                    NaccsEdiDataForGridView editedNaccs = new NaccsEdiDataForGridView(naccs);

                    editedNaccs.NaccsTypeName = _msmCommonNaccsTypeNameList.FindNaccsTypeNameByNaccsType(editedNaccs.NaccsType.ToString());
                    editedNaccs.LastUpdatedByCd = _userName;

                    _editedNaccsList.Add(editedNaccs);
                }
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
                _naccsType = int.TryParse(e?.Value?.ToString(), out var value) ? value : 3;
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

        private async Task ResendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResendButton_OnClickAsync));
            try
            {
                await ValidateNaccsAsync();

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
                    NaccsType = _naccsType,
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
                await ValidateNaccsAsync();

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
                    await MstNaccsCommandService.DeleteAsync(_selectedNaccsEdiList.ToList());
                else if (_crudMode == CrudMode.Update)
                    await MstNaccsCommandService.UpdateAsync(_selectedNaccsEdiList.ToList());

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

        private async ValueTask ValidateNaccsAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateNaccsAsync));
            try
            {
                _errorMessageList.Clear();

                foreach (var naccsEdi in _selectedNaccsEdiList)
                {
                    if (!await MstNaccsQueryService.HasSameNaccsAsync(naccsEdi.NaccsId, naccsEdi.UpdateDt))
                    {
                        _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateNaccsAsync));
        }

        private bool IsSelectingNaccs()
        {
            return _selectedNaccsEdiList.Count > 0;
        }

        private string CurrentSelectedDataCountLabel
            => $"選択中：{_selectedNaccsEdiList.Count}/{_editedNaccsList.Count}";

        private string GetSelectedNaccsEdiDataForGridViewRowStyle(NaccsEdiDataForGridView naccsEdiDataForGridView, int rowIndex)
        {
            return _selectedNaccsEdiList.Contains(naccsEdiDataForGridView)? ListStyle.Row.Selected:"";
        }
    }
}
