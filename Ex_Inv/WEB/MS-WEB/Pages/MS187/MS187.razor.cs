using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Shared.Extensions;
using MS_WEB.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS187
{
    public partial class MS187 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS187;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineGroupQueryService MsmShippingLineGroupQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineGroupCommandService MsmShippingLineGroupCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Inject]
        public ILogger<MS187> Logger { get; set; } = null!;

        private string _userName = "";
        private string _mainShippingLineCdBackColor = "";
        private string _subShippingLineCdBackColor = "";

        private bool _showsCreateModal = false;
        private bool _showsCreateConfirmationModal = false;
        private bool _showsCreatedModal = false;
        private bool _showsUpdateModal = false;
        private bool _showsUpdateConfirmationModal = false;
        private bool _showsUpdatedModal = false;
        private bool _showsDeleteConfirmationModal = false;
        private bool _showsDeletedModal = false;
        private bool _showsErrorModal = false;

        private List<string> _errorMessages = new();
        private List<MsmShippingLine> _shippingLineList = new();
        private List<ShippingLineGroupDataForGridView> _shippingLineGroupGridViewList = new();
        private HashSet<ShippingLineGroupDataForGridView> _selectedShippingLineGroupList = new();
        private List<ShippingLineGroupDataForGridView> _deletedShippingLineGroupListForCount = new();

        private User _user = new();
        private ShippingLineGroupDataForGridView _updatedShippingLineGroup = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterData();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
            }
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        public async ValueTask LoadCurrentMasterData()
        {
            await LoadShippingLine();
            await LoadShippingLineGroup();
        }

        public async ValueTask LoadShippingLineGroup()
        {
            _selectedShippingLineGroupList = new();
            var msmShippingLineGroups = await MsmShippingLineGroupQueryService.FetchAllAsync();
            var shippingLineGroupDataForGridViewsList = new List<ShippingLineGroupDataForGridView>();

            foreach (var msmShippingLineGroup in msmShippingLineGroups)
            {
                var shippingLineGroupDataForView = new ShippingLineGroupDataForGridView(msmShippingLineGroup, _shippingLineList);
                shippingLineGroupDataForGridViewsList.Add(shippingLineGroupDataForView);
            }

            _shippingLineGroupGridViewList = shippingLineGroupDataForGridViewsList;
        }

        public async ValueTask LoadShippingLine()
        {
            _shippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
        }

        public async Task ShippingLineGroupLoadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineGroupLoadButton_OnClickAsync));
            try
            {
                await LoadShippingLineGroup();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(ShippingLineGroupLoadButton_OnClickAsync));
            }
        }

        public void OpenCreateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenCreateModalButton_OnClick));
            try
            {
                _updatedShippingLineGroup = new();
                _showsCreateModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenCreateModalButton_OnClick));
            }
        }

        public async Task OpenCreateConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenCreateConfirmationModalButton_OnClickAsync));
            try
            {
                await ValidateShippingLineGroupAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorModal = true;
                    return;
                }

                _showsCreateConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenCreateConfirmationModalButton_OnClickAsync));
            }
        }

        public async Task DoCreateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoCreateButton_OnClickAsync));
            try
            {
                var shippingLineGroupToSave = _updatedShippingLineGroup.ConvertToMsmShippingLineGroup();
                await MsmShippingLineGroupCommandService.SaveAsync(shippingLineGroupToSave, _userName);
                _showsCreateConfirmationModal = false;
                _showsCreatedModal = true;
                await LoadShippingLineGroup();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoCreateButton_OnClickAsync));
            }
        }

        public void OpenUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenUpdateModalButton_OnClick));
            try
            {
                if (!IsSelectingShippingLine())
                {
                    _showsErrorModal = true;
                    return;
                }

                if (!IsSelectingOneShippingLine())
                {
                    _showsErrorModal = true;
                    return;
                }

                _updatedShippingLineGroup = _selectedShippingLineGroupList.Single().Clone();
                _showsUpdateModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenUpdateModalButton_OnClick));
            }
        }

        public async Task OpenUpdateConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenUpdateConfirmationModalButton_OnClickAsync));
            try
            {
                await ValidateShippingLineGroupAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorModal = true;
                    return;
                }

                _showsUpdateConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenUpdateConfirmationModalButton_OnClickAsync));
            }
        }

        public async Task DoUpdateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoUpdateButton_OnClickAsync));
            try
            {
                var shippingLineGroupToUpdate = _updatedShippingLineGroup.ConvertToMsmShippingLineGroup();
                await MsmShippingLineGroupCommandService.SaveAsync(shippingLineGroupToUpdate, _userName);
                _showsUpdateConfirmationModal = false;
                _showsUpdatedModal = true;

                await LoadShippingLineGroup();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoUpdateButton_OnClickAsync));
            }
        }

        public void OpenDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenDeleteConfirmationButton_OnClick));
            try
            {
                if (!IsSelectingShippingLine())
                {
                    _showsErrorModal = true;
                    return;
                }

                _showsDeleteConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenDeleteConfirmationButton_OnClick));
            }
        }

        public async Task DoDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoDeleteButton_OnClickAsync));
            try
            {
                var deleteShippingLineGroupList = _selectedShippingLineGroupList
                    .Select(msmoperator => msmoperator.ConvertToMsmShippingLineGroup())
                    .ToList();

                _deletedShippingLineGroupListForCount = _selectedShippingLineGroupList.ToList();

                await MsmShippingLineGroupCommandService.DeleteAsync(deleteShippingLineGroupList, _userName);

                _showsDeleteConfirmationModal = false;
                _showsDeletedModal = true;

                await LoadShippingLineGroup();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoDeleteButton_OnClickAsync));
            }
        }

        public void CloseCreateModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreateModal_OnClick));
            try
            {
                _showsCreateModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreateModal_OnClick));
            }
        }

        public void CloseCreateConfirmationModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreateConfirmationModal_OnClick));
            try
            {
                _showsCreateConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreateConfirmationModal_OnClick));
            }
        }

        public void CloseCreatedModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreatedModalButton_OnClick));
            try
            {
                _showsCreateModal = false;
                _showsCreatedModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreatedModalButton_OnClick));
            }
        }

        public void CloseUpdateModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdateModal_OnClick));
            try
            {
                _showsUpdateModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdateModal_OnClick));
            }
        }

        public void CloseUpdateConfirmationModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdateConfirmationModal_OnClick));
            try
            {
                _showsUpdateConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdateConfirmationModal_OnClick));
            }
        }

        public void CloseUpdatedModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdatedModalButton_OnClick));
            try
            {
                _showsUpdateModal = false;
                _showsUpdatedModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdatedModalButton_OnClick));
            }
        }

        public void CloseDeleteConfirmationModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDeleteConfirmationModal_OnClick));
            try
            {
                _showsDeleteConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseDeleteConfirmationModal_OnClick));
            }
        }

        public void CloseDeletedModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDeletedModalButton_OnClick));
            try
            {
                _showsDeletedModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseDeletedModalButton_OnClick));
            }
        }

        public void CloseErrorModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseErrorModalButton_OnClick));
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseErrorModalButton_OnClick));
                _errorMessages.Clear();
            }
        }

        public void OpenErrorModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        public void CloseErrorModal()
        {
            _errorMessages.Clear();
            _showsErrorModal = false;
        }

        private async ValueTask ValidateShippingLineGroupAsync()
        {
            if (_updatedShippingLineGroup.MainShippingLineCode is null)
            {
                _errorMessages.Add("「親船社」を選択してください。");
            }

            if (_updatedShippingLineGroup.SubShippingLineCode is null)
            {
                _errorMessages.Add("「子船社」を選択してください。");
            }

            if (await MsmShippingLineGroupQueryService.HasSameShippingLineGroupAsync(_updatedShippingLineGroup.ConvertToMsmShippingLineGroup()))
            {
                _errorMessages.Add("既に同じ船社グループが登録されています。");
            }
        }

        private bool IsSelectingOneShippingLine()
        {
            if (_selectedShippingLineGroupList.Count > 1)
            {
                _errorMessages.Add("複数の船社グループを同時に編集することはできません。");
                return false;
            }
            return true;
        }

        private bool IsSelectingShippingLine()
        {
            if (_selectedShippingLineGroupList.Count == 0)
            {
                _errorMessages.Add("船社グループを選択してください。");
                return false;
            }
            return true;
        }

        private string CurrentSelectedShippingLineGroupDataCountLabel
            => $"選択中：{_selectedShippingLineGroupList.Count}/{_shippingLineGroupGridViewList.Count}";

        private string GetSelectedShippingLineGroupDataRowStyle(ShippingLineGroupDataForGridView shippingLineGroupData, int rowIndex)
        {
            return _selectedShippingLineGroupList.Contains(shippingLineGroupData) ? ListStyle.Row.Selected : "";
        }
        private bool CheckShippingLineGroupsSelected()
        {
            return _selectedShippingLineGroupList?.Any(x => x is not null) ?? false;
        }
    }
}