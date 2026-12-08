using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Pages.MS006
{
    public partial class MS006 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS006;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IBlSplitSaveTransactionService BlSplitTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS006> Logger { get; set; } = null!;
        [Parameter]
        public int BlId { get; set; }
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsBlSplitModal
        {
            get => _showsBlSplitModal;
            set
            {
                if (_showsBlSplitModal == value) return;
                _showsBlSplitModal = value;
                ShowsBlSplitModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsBlSplitModalChanged { get; set; }

        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private BlSplitForView _originalBlItem = new();
        private List<BlSplitForView> _inputBlSplitList = new();
        private List<MsmCommon> _packageCds = new();
        private bool _showsBlSplitModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _firstRender = true;
        private HashSet<string> _errorMessageList = new();
        private int _customTabIndex = 10;

        protected override async Task OnParametersSetAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (_showsBlSplitModal && _firstRender)
                {
                    _firstRender = false;
                    await CreateDisplayAsync();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask CreateDisplayAsync()
        {
            _originalBlItem = new();

            var mstBl = await MstBlQueryService.FetchByBlIdAsync(BlId);
            _packageCds = await MsmCommonQueryService.FetchPackageCdsAsync();
            var packageCdName = _packageCds.FindByPackageCd(mstBl.PackageCd)?.Value1 ?? "";
            _originalBlItem = new BlSplitForView(mstBl, packageCdName);

            int splitPanelCount = 2;
            for (var i = 1; i <= splitPanelCount; i++)
                CreateBlSplitList(i);
        }

        private void CreateBlSplitList(int itemNo)
        {
            BlSplitForView blSplitItem = new();
            blSplitItem.PanelNo = itemNo;
            blSplitItem.BlNo = _originalBlItem.BlNo + "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Substring((itemNo - 1) % 26, 1);
            blSplitItem.MeasurementUnit = _originalBlItem.MeasurementUnit;
            blSplitItem.MeasurementUnitName = _originalBlItem.MeasurementUnitName;
            blSplitItem.PackageCd = _originalBlItem.PackageCd;
            blSplitItem.PackageCdName = _originalBlItem.PackageCdName;
            blSplitItem.IsCWDisabledItem = !_originalBlItem.CargoWeight.HasValue;
            blSplitItem.IsMeasurementDisabledItem = !_originalBlItem.Measurement.HasValue;
            blSplitItem.IsQuantityDisabledItem = !_originalBlItem.Quantity.HasValue;

            CheckBlSplitDisableColor(blSplitItem);

            _inputBlSplitList.Add(blSplitItem);
        }

        public string CreateBlSplitNo(int blSplitNo)
        {
            if (blSplitNo < 10)
                return "0" + blSplitNo.ToString();

            return blSplitNo.ToString();
        }

        public void AddSplitPanelAreaButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                var splitPanelCount = _inputBlSplitList.Count;
                splitPanelCount++;
                CreateBlSplitList(splitPanelCount);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void DeleteSplitPanelAreaButton_OnClick(int areaNo)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _inputBlSplitList.RemoveAll(x => x.PanelNo == areaNo);

                var firstId = 1;
                foreach (var blSplitItem in _inputBlSplitList)
                {
                    blSplitItem.PanelNo = firstId;
                    firstId++;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void AddContainerButton_OnClick(BlSplitForView splitedBl)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (_originalBlItem.SelectedContainerItem is not ContainerForView selectedContainerItem)
                    return;

                if (!ExistsContainerItem(splitedBl, selectedContainerItem))
                {
                    CreateContainerSplitInformation(splitedBl, selectedContainerItem);
                    splitedBl.SelectedContainerItem = selectedContainerItem;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void DeleteContainerButton_OnClick(BlSplitForView splitedBl)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                if (splitedBl.SelectedContainerItem is not ContainerForView selectedContainerItem)
                    return;

                if (ExistsContainerItem(splitedBl, selectedContainerItem))
                {
                    DeleteContainerSplitInformation(splitedBl, selectedContainerItem);
                    splitedBl.SelectedContainerItem = null;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private bool ExistsContainerItem(BlSplitForView inputBlSplitItem, ContainerForView selectedContainerItem)
        {
            return inputBlSplitItem.ContainerList.Any(x => x.ContainerInfoId == selectedContainerItem.ContainerInfoId);
        }

        private void CreateContainerSplitInformation(BlSplitForView inputBlSplitItem, ContainerForView selectedContainerItem)
        {
            inputBlSplitItem.ContainerList.Add(selectedContainerItem);
        }

        private void DeleteContainerSplitInformation(BlSplitForView inputBlSplitItem, ContainerForView selectedContainerItem)
        {
            inputBlSplitItem.ContainerList.Remove(selectedContainerItem);
        }

        private static async ValueTask BlNumber_OnKeyDown(BlSplitForView sender, KeyboardEventArgs e)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await sender.FocusCargoWeight.FocusAsync();
        }

        private static async ValueTask CargoWeight_OnKeyDown(BlSplitForView sender, KeyboardEventArgs e)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await sender.FocusMeasurement.FocusAsync();
        }

        private static async ValueTask Measurement_OnKeyDown(BlSplitForView sender, KeyboardEventArgs e)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await sender.FocusQuantity.FocusAsync();
        }

        private async ValueTask Quantity_OnKeyDown(BlSplitForView sender, KeyboardEventArgs e)
        {
            if (sender.PanelNo >= _inputBlSplitList.Count)
                return;

            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await _inputBlSplitList[sender.PanelNo].FocusBlNumber.FocusAsync();
        }

        public async ValueTask SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ResetErrors();

                await ValidateBlExistenceAsync();
                ValidateBlSplitList();
                ValidateContainerSplitList();
                ValidateUnits();
                ValidateValues();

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

        private async ValueTask ValidateBlExistenceAsync()
        {
            var bls = await MstBlQueryService.FetchByPortScheduleIdAsync(_originalBlItem.PortScheduleId);
            var existBlNumbers = bls
                .Select(p => p.BlNo)
                .Distinct();

            foreach (var inputItem in _inputBlSplitList)
            {
                if (existBlNumbers.Contains(inputItem.BlNo))
                {
                    inputItem.BlNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add($"B/L&nbsp;[{inputItem.BlNo}]&nbsp;は同一本船/VOY内にすでに存在します。");
                }
            }

            if (_errorMessageList.Any())
                throw new InvalidOperationException();

            if (_inputBlSplitList.DistinctBy(b => b.BlNo).Count() < _inputBlSplitList.Count)
            {
                _errorMessageList.Add("重複している「B/L No.」を変更してください。");
            }

            if (_errorMessageList.Any())
                throw new InvalidOperationException();
        }

        private void ValidateBlSplitList()
        {
            foreach (var inputItem in _inputBlSplitList)
            {
                if (!inputItem.BlNo?.MatchesBlNoFormat() ?? false)
                {
                    inputItem.BlNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「B/L No.」は半角英数字（大文字、スペースを許可）35桁以下で入力してください。");
                }

                if (!inputItem.IsCWDisabledItem && !inputItem.CargoWeight.MatchesCargoWeight())
                {
                    inputItem.CargoWeigthBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「C/W」は0.001以上999999.999以下の数値(半角)で入力してください。");
                }

                if (!inputItem.IsMeasurementDisabledItem)
                {
                    if (!inputItem.Measurement.MatchesMeasurement())
                    {
                        inputItem.MeasurementBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「容積」は0.001以上999999.999以下の数値(半角)で入力してください。");
                    }

                    if (inputItem.MeasurementUnit == null)
                    {
                        inputItem.MeasurementUnitBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「容積単位」を選択してください。");
                    }
                }

                if (!inputItem.IsQuantityDisabledItem)
                {
                    if (!inputItem.Quantity.MatchesRequiredQuantityFormat())
                    {
                        inputItem.QuantityBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「数量」は0以上9999999999以下の整数(半角)で入力してください。");
                    }

                    if (inputItem.PackageCd == null)
                    {
                        inputItem.PackageCdBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("「数量単位」を選択してください。");
                    }
                }
            }

            if (_errorMessageList.Any())
                throw new InvalidOperationException();
        }

        private void ValidateContainerSplitList()
        {
            var splitContainerList = CombineContianerSplitList();
            SerchIncludingAllContainer(splitContainerList);
            SerchIncludingContainerForAllSplitPanel(splitContainerList);
        }

        private List<ContainerForView> CombineContianerSplitList()
        {
            return _inputBlSplitList
                    .SelectMany(x => x.ContainerList)
                    .DistinctBy(containerList => containerList.ContainerInfoId)
                    .ToList();
        }

        private void SerchIncludingAllContainer(List<ContainerForView> splitContainerList)
        {
            var splitContainerInfoIdList = splitContainerList.Select(x => x.ContainerInfoId);
            bool isAllContainerIncluding = _originalBlItem.ContainerList.All(x => splitContainerInfoIdList.Contains(x.ContainerInfoId));

            if (isAllContainerIncluding)
                return;

            _errorMessageList.Add("全ての「コンテナ」を選択してください。");
            throw new InvalidOperationException();
        }

        private void SerchIncludingContainerForAllSplitPanel(List<ContainerForView> splitContainerList)
        {
            foreach (var inputBlItem in _inputBlSplitList)
            {
                if (inputBlItem.ContainerList.Count != 0)
                    continue;

                _errorMessageList.Add("全てのエリアに「コンテナ」を追加してください。");
                throw new InvalidOperationException();
            }
        }

        private void ValidateUnits()
        {
            ValidateMeasurementUnit();
            ValidatePackageCd();

            if (_errorMessageList.Any())
                throw new InvalidOperationException();
        }

        private void ValidateMeasurementUnit()
        {
            var inputMeasurementUnitList = _inputBlSplitList.Select(x => x.MeasurementUnit).ToList();
            bool isMatchMeasurementUnit = inputMeasurementUnitList.All(x => x == _originalBlItem.MeasurementUnit);

            if (isMatchMeasurementUnit)
                return;

            foreach (var blSplitItem in _inputBlSplitList)
            {
                if (blSplitItem.MeasurementUnit == _originalBlItem.MeasurementUnit)
                    continue;

                blSplitItem.MeasurementUnitBackColor = DefaultColor.ErrorColor;
            }

            _errorMessageList.Add("・「容積単位」が分割前の「容積単位」と一致しません。");
            _errorMessageList.Add("正しい「容積単位」を選択してください。");
        }

        private void ValidatePackageCd()
        {
            var inputPackageCdList = _inputBlSplitList.Select(x => x.PackageCd).ToList();
            bool isMatchPackageCd = inputPackageCdList.All(x => x == _originalBlItem.PackageCd);

            if (isMatchPackageCd)
                return;

            foreach (var blSplitItem in _inputBlSplitList)
            {
                if (blSplitItem.PackageCd == _originalBlItem.PackageCd)
                    continue;

                blSplitItem.PackageCdBackColor = DefaultColor.ErrorColor;
            }

            _errorMessageList.Add("・「数量単位」が分割前の「数量単位」と一致しません。");
            _errorMessageList.Add("正しい「数量単位」を選択してください。");
        }

        private void ValidateValues()
        {
            if (!_inputBlSplitList.All(b => b.CargoWeight == null))
                ValidateCargoWeightTotal();

            if (!_inputBlSplitList.All(b => b.Measurement == null))
                ValidateMeasurementTotal();

            if (!_inputBlSplitList.All(b => b.Quantity == null))
                ValidateQuantityTotal();

            if (_errorMessageList.Any())
                throw new InvalidOperationException();
        }

        private void ValidateCargoWeightTotal()
        {
            var total = _inputBlSplitList.Sum(bl => bl.CargoWeight);
            if (total == _originalBlItem.CargoWeight)
                return;

            _inputBlSplitList.ForEach(x => x.CargoWeigthBackColor = DefaultColor.ErrorColor);

            _errorMessageList.Add("・「C/W」の合計が分割前の「C/W」と一致しません。");
            _errorMessageList.Add("「C/W」の数値を調整してください。");
        }

        private void ValidateMeasurementTotal()
        {
            var total = _inputBlSplitList.Sum(bl => bl.Measurement);
            if (total == _originalBlItem.Measurement)
                return;

            _inputBlSplitList.ForEach(x => x.MeasurementBackColor = DefaultColor.ErrorColor);

            _errorMessageList.Add("・「容積」の合計が分割前の「容積」と一致しません。");
            _errorMessageList.Add("「容積」の数値を調整してください。");
        }

        private void ValidateQuantityTotal()
        {
            var total = _inputBlSplitList.Sum(bl => bl.Quantity);
            if (total == _originalBlItem.Quantity)
                return;

            _inputBlSplitList.ForEach(x => x.QuantityBackColor = DefaultColor.ErrorColor);

            _errorMessageList.Add("・「数量」の合計が分割前の「数量」と一致しません。");
            _errorMessageList.Add("「数量」の数値を調整してください。");
        }

        private void ResetErrors()
        {
            foreach (var inputItem in _inputBlSplitList)
            {
                ResetInputErrors(inputItem);
                CheckBlSplitDisableColor(inputItem);
            }
        }

        private void ResetInputErrors(BlSplitForView inputItem)
        {
            inputItem.BlNoBackColor = DefaultColor.BackColor;
            inputItem.CargoWeigthBackColor = DefaultColor.BackColor;
            inputItem.MeasurementBackColor = DefaultColor.BackColor;
            inputItem.MeasurementUnitBackColor = DefaultColor.BackColor;
            inputItem.QuantityBackColor = DefaultColor.BackColor;
            inputItem.PackageCdBackColor = DefaultColor.BackColor;
        }

        private async Task CreateBlSplitButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                try
                {
                    await CreateBls();
                }
                finally
                {
                    CloseConfirmationModal();
                }
                _showsSavedMessageModal = true;
            }
            catch (Exception ex) when (ex is DataNotFoundException || ex is InvalidOperationException)
            {
                _showsAnotherUserErrorMessageModal = true;
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CreateBls()
        {
            var updateMstBlList = ConvertToMstBl();
            var originalBl = _originalBlItem.ConvertToMstBl();
            originalBl.BlId = _originalBlItem.BlId;
            await BlSplitTransactionService.SaveAsync(updateMstBlList, originalBl, User.Name);
        }

        private List<MstBl> ConvertToMstBl()
        {
            List<MstBl> updateMstBlList = new();

            foreach (var blSplitItem in _inputBlSplitList)
            {
                MstBl mstBlItem = new();
                mstBlItem = blSplitItem.ConvertToMstBl();
                mstBlItem.LastUpdatedByCd = Id.Value;
                mstBlItem.UpdateDt = DateTime.Now;

                updateMstBlList.Add(mstBlItem);
            }

            return updateMstBlList;
        }

        private void CloseConfirmationModalButton_OnClick()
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
                CloseConfirmationModal();
                _showsSavedMessageModal = false;
                CloseBlSplitModal();
                await OnSaved!.InvokeAsync(BlId);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseBlSplitModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseBlSplitModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void MeasurementUnitDropDownList_OnChange(ChangeEventArgs e, int blSplitNo)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                foreach (var splitedItem in _inputBlSplitList)
                {
                    if (splitedItem.PanelNo != blSplitNo)
                        continue;

                    splitedItem.MeasurementUnitName = MeasurementUnitRange.Parse(e.Value.ToString()).UnitName;
                    splitedItem.MeasurementUnit = e.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void PackageSelectBox_OnChange(ChangeEventArgs e, int blSplitNo)
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                foreach (var splitedItem in _inputBlSplitList)
                {
                    if (splitedItem.PanelNo != blSplitNo)
                        continue;

                    splitedItem.PackageCd = e.Value?.ToString() ?? "";
                    splitedItem.PackageCdName = _packageCds.FindByPackageCd(splitedItem.PackageCd)?.Value1 ?? "";
                }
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

        private void CloseBlSplitModal()
        {
            ShowsBlSplitModal = false;
            _firstRender = true;
            _inputBlSplitList = new();
            _originalBlItem.SelectedContainerItem = new();
            ResetErrors();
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

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private string SelectedRowClassFunc(ContainerForView containerItem, int rowNumber)
        {
            return _originalBlItem.SelectedContainerItem == containerItem ? ListStyle.Row.Selected : "";
        }

        private string SelectedSplitBlRowStyle(BlSplitForView blItem, ContainerForView containerItem)
        {
            return blItem.SelectedContainerItem == containerItem ? ListStyle.Row.Selected : "";
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _showsErrorMessageModal = false;
                _showsConfirmationModal = false;
                _showsAnotherUserErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await CreateDisplayAsync();
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void CheckBlSplitDisableColor(BlSplitForView blSplitItem)
        {
            if (blSplitItem.IsCWDisabledItem)
                blSplitItem.CargoWeigthBackColor = DefaultColor.DisabledColor;

            if (blSplitItem.IsMeasurementDisabledItem)
            {
                blSplitItem.MeasurementBackColor = DefaultColor.DisabledColor;
                blSplitItem.MeasurementUnitBackColor = DefaultColor.DisabledColor;
            }

            if (blSplitItem.IsQuantityDisabledItem)
            {
                blSplitItem.QuantityBackColor = DefaultColor.DisabledColor;
                blSplitItem.PackageCdBackColor = DefaultColor.DisabledColor;
            }
        }
    }
}
