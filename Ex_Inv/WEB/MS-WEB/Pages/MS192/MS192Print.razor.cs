using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Components.TableComponent;
using MS_WEB.Shared.Extensions;
using System.Globalization;

namespace MS_WEB.Pages.MS192
{
    public partial class MS192Print : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS192Print> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public HashSet<ContainerList> ContainerList
        {
            get => _containerList;
            set
            {
                _containerList = value;
                var chunkSize = 30;
                _containerListChunks = _containerList.Select((v, i) => new { v, i })
                    .GroupBy(x => x.i / chunkSize)
                    .Select(g => g.Select(x => x.v).ToList())
                    .ToList();
            }
        }
        [Parameter]
        public AdminChangeRequest AdminChangeRequest { get; set; } = null!;
        [Parameter]
        public bool HideConsignee { get; set; } = false;
        [Parameter]
        public int DisplayPage
        {
            get => _displayPage;
            set
            {
                if (HidesAttachedSheet())
                    return;

                _displayPage = Math.Max(1, Math.Min(2, value));
            }
        }
        [Parameter]
        public EventCallback<int> DisplayPageChanged { get; set; }
        [Parameter]
        public EventCallback OnClose { get; set; }

        private int _displayPage = 1;

        private string _userName = "";
        private User _user = new();
        private DateTime _printingDate = DateTime.Now;
        private CultureInfo _culture = new("ja-JP", false);
        private List<string> _errorMessageList = new();

        private int _rowNumber = 1;
        private HashSet<ContainerList> _containerList = null!;
        private List<List<ContainerList>> _containerListChunks = null!;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                var japaneseCalendar = new JapaneseCalendar();
                _culture.DateTimeFormat.Calendar = japaneseCalendar;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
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

        private void CloseButton_OnClick()
        {
            if (OnClose.HasDelegate)
                OnClose.InvokeAsync();
        }

        private void OpenErrorModal(Exception ex)
        {
            _errorMessageList.Add(ex.Message);
        }

        private void CloseErrorModalButton_OnClick()
        {
            _errorMessageList.Clear();
            // TODO: この画面を閉じる
        }

        private bool ShowsAttachedSheet()
        {
            return !HidesAttachedSheet();
        }

        private bool HidesAttachedSheet()
        {
            return ContainerList.Count == 1;
        }

        private bool ShowsErrorModal()
        {
            return _errorMessageList.Any();
        }
    }
}
