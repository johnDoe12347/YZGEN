using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS007
{
    public partial class MS007 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS007;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public ILogger<MS007> Logger { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IBlCombineTransactionService BlCombineTransactionService { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; } = new();
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsBlCombineModal
        {
            get => _showsBlCombineModal;
            set
            {
                if (_showsBlCombineModal == value) return;
                _showsBlCombineModal = value;
                ShowsBlCombineModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsBlCombineModalChanged { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<BlListForView> _combinableBlList = new();
        private BlListForView _selectedBlItem = new();
        private List<BlListForView> _blListToCombine = new();
        private BlForGridView _originalBlInformation = new();
        private List<string> _errorMessageList = new();
        private bool _showsBlCombineModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _firstRender = true;

        protected override async Task OnParametersSetAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (_showsBlCombineModal && _firstRender)
                {
                    _firstRender = false;
                    await CreateCombinableBlList();
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CreateCombinableBlList()
        {
            var mstblList = await MstBlQueryService.FetchSplitedBlListByPortScheduleIdAsync(PortScheduleId);

            if (mstblList.Count == 0)
            {
                _errorMessageList.Add("結合可能なBLがありません。");
                throw new InvalidOperationException();
            }

            foreach (var mstBl in mstblList)
            {
                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBl.ShippingCd);
                var combineableBlItem = new BlListForView(mstBl, msmShippingLine);

                _combinableBlList.Add(combineableBlItem);
            }
        }

        private void CombinationButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (_blListToCombine.Count == 0)
                {
                    _errorMessageList.Add("「結合可能なBL」からBLを選択してください。");
                    throw new InvalidOperationException();
                }

                _showsConfirmationModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CreateBlCombinationButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                var blIdListToCombine = _blListToCombine.Select(x=>x.BlId).ToList();
                await BlCombineTransactionService.SaveAsync(_originalBlInformation.BlId, blIdListToCombine, User.Name);

                CloseConfirmationModal();
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseComfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _showsSavedMessageModal = false;
                CloseBlCombinationModal();
                await OnSaved!.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseBlCombinationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseBlCombinationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }

        private void CloseBlCombinationModal()
        {
            ShowsBlCombineModal = false;
            _firstRender = true;
            _combinableBlList = new();
            _blListToCombine = new();
            _originalBlInformation = new();
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _errorMessageList.Clear();
                _showsErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private string SelectedRowStyleFunc(BlListForView blItem, int rowNo) =>
            _selectedBlItem == blItem ? ListStyle.Row.Selected : "";


        private async Task CombinableBlList_RowClickAsync(DataGridRowClickEventArgs<BlListForView> rowItemOfCombinableBlList)
        {
            _selectedBlItem = rowItemOfCombinableBlList.Item;
            var originalBlid = rowItemOfCombinableBlList.Item.OriginalBlId;

            CreateBlToCombinateList(originalBlid);
            await CreateOriginalBlInformation(originalBlid);
        }

        private void CreateBlToCombinateList(int originalBlid)
        {
            _blListToCombine = _combinableBlList.Where(x => x.OriginalBlId == originalBlid).ToList();
        }

        private async Task CreateOriginalBlInformation(int originalBlid)
        {
            var originalBlItem = await MstBlQueryService.FetchOriginalBlByBlIdAsync(originalBlid);
            var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(originalBlItem.ShippingCd);
            var _packageCds = await MsmCommonQueryService.FetchPackageCdsAsync();

            _originalBlInformation = new BlForGridView(originalBlItem, msmShippingLine, _packageCds);
        }

        private Func<BlListForView, string> _shippingCdCellStyleFunc => bl =>
             $"color: {bl.ShippingCdTextColor}; background-color: {bl.ShippingCdBackColor};";
    }
}