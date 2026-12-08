using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using System.Text;

namespace MS_WEB.Pages.MS177
{
    public partial class MS177 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS177;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS177> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<EmptyContainerForCsv> _emptyContainerList = new();
        private List<string> _errorMessageList = new();
        private User _user = new();

        private IEnumerable<int> _selectedContainerSizes = new int[] { };
        private IEnumerable<int> _selectedContainerTypes = new int[] { };

        private string _userName = "";
        private string _operatorCd;
        private string _shippingCd = "";
        private string _reportDateTextColor = DefaultColor.TextColor;
        private DateTime? _reportDate;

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
                _operatorCd = _user.OperatorCode.Value;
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
                _reportDate = DateTime.Now;

                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async Task ExportCsv_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportCsv_OnClickAsync));
            try
            {
                await CreateCsvDataAsync();
                await DownloadCsvFileAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportCsv_OnClickAsync));
        }

        private async ValueTask CreateCsvDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateCsvDataAsync));
            try
            {
                _emptyContainerList = new();

                await LoadEmptyContainerDataAsync();

                CreateHeaderForCsv();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateCsvDataAsync));
        }

        private async ValueTask LoadEmptyContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadEmptyContainerDataAsync));
            try
            {
                var sizes = _selectedContainerSizes.ConvertToContainerSizes();
                var types = _selectedContainerTypes.ConvertToContainerTypes();

                var _mstContainerList = await MstContainerQueryService.FetchEmptyContainersAsync(_operatorCd, _shippingCd, sizes, types);
                var containerInfoIdList = _mstContainerList.CreateContainerInfoIdList();

                var _mstPermissionList = await MstPermissionQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);
                var _mstDamageList = await MstDamageQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);

                foreach (var mstContainer in _mstContainerList)
                {
                    var emptyContainerForCsv = new EmptyContainerForCsv(mstContainer, _mstDamageList, _mstPermissionList);
                    _emptyContainerList.Add(emptyContainerForCsv);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadEmptyContainerDataAsync));
        }

        private void CreateHeaderForCsv()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateHeaderForCsv));
            try
            {
                _emptyContainerList.Insert(0, new EmptyContainerForCsv
                {
                    Now = "出力日",
                    ShippingCd = "船社",
                    ContainerNo = "コンテナNO",
                    YardLocation = "管理LOC",
                    ContainerSize = "SZ",
                    ContainerType = "TP",
                    ContainerHeight = "高さ",
                    DamageRepairDiv = "修理",
                    DamageCleanDiv = "クリーニング",
                    GateInDate = "搬入日"
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateHeaderForCsv));
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadCsvFileAsync));
            try
            {
                using (MemoryStream memoryStream = new())
                {
                    using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                    {
                        foreach (var csvData in _emptyContainerList)
                        {
                            var rowData = "";

                            foreach (var prop in csvData.GetType().GetProperties())
                            {
                                rowData = String.Concat(rowData, $"{prop.GetValue(csvData)},");
                            }

                            fileStream.WriteLine(rowData);
                        }

                        fileStream.Flush();
                        memoryStream.Position = 0;
                        var fileName = "EmptyContainerList.csv";
                        await FileDownloader.DownloadAsync(memoryStream, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadCsvFileAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task ReportDate_OnChangeAsync(ChangeEventArgs e)
        {
            _reportDateTextColor = DefaultColor.DateEmptyTextColor;
            _reportDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _reportDate = Convert.ToDateTime(e.Value);
            _reportDateTextColor = DefaultColor.TextColor;
        }
    }
}
