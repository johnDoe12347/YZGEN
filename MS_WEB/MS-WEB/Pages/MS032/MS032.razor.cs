using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components.Web;
using SkiaSharp;

namespace MS_WEB.Pages.MS032
{
    public partial class MS032 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS032;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmDamageTypesQueryService MsmDamageTypesQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemageDetailsQueryService MstContainerDemageDetailsQueryService { get; set; } = null!;
        [Inject]
        public IContainerDamageTransactionService ContainerDamageTransactionService { get; set; } = null!;
        [Inject]
        public IMstEirQueryService MstEirQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS032> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestContainerInfoId { get; set; }
        [Parameter]
        public int EirId { get; set; }
        [Parameter]
        public bool IsDisabledItem { get; set; } = false;
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<MsmCommon> _msmDamagePointList = new();
        private List<MsmDamage> _msmDamagePartList = new();
        private List<MsmDamage> _msmDamageContentsList = new();
        private List<MstDamage> _mstDamageList = new();
        private List<DamageDataForGridView> _editedDamageDataList = new();
        private List<DamageDataForGridView> _selectedDamageDataList = new();
        private List<MsmDamageType> _msmDamageTypeList = new();
        private List<MstContainerDamageDetail> _mstContainerDamageDetailList = new();
        private List<DamageDataForImage> _damageDataForImageList = new List<DamageDataForImage> { new DamageDataForImage(), new DamageDataForImage(), new DamageDataForImage(),
                     new DamageDataForImage(), new DamageDataForImage(), new DamageDataForImage(), new DamageDataForImage()};
        private List<List<string>> ImageList = new List<List<string>>()
        {
            new List<string> {"imgleft.png", "L" },
            new List<string> { "imgright.png", "R" },
            new List<string> { "imgfrontend.png", "F" },
            new List<string> { "imginside.png", "I" },
            new List<string> { "imgtoproof.png", "T" },
            new List<string> { "imgbottomfloor.png", "B" },
            new List<string> { "imgrear.png", "D" },
        };
        private List<string> _errorMessageList = new();

        private MstContainer _mstContainer = new();
        private MstContainerDamage _mstContainerDamage = new();
        private MstContainerDamage _mstOriginalContainerDamage = new();
        private MsmVessel _msmVessel = new();
        private MsmShippingLine _msmShippingLine = new();
        private DamageDataForGridView _editedDamageData = new();
        private User _user = new();
        private DamageDataForRectangle _selectedRectangle = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsRemoveSelectedRecordModal = false;
        private bool _showsClearListModal = false;
        private bool _isDisabled = false;
        private string _userName = "";
        private string _operatorCd;
        private string _damageType;
        private string _damagePointBackColor = DefaultColor.BackColor;
        private string _damagePartsCdBackColor = DefaultColor.BackColor;
        private string _damageContentsCdBackColor = DefaultColor.BackColor;
        private string _damageSplitCdBackColor = DefaultColor.BackColor;
        private string _containerNoBackColor = DefaultColor.DisabledColor;
        private string _selectedImage;
        private int _damageLevelId = 3;

        private ElementReference _focusConfirmationModalYesButton;
        private ElementReference _focusConfirmationModalNoButton;

        private List<ElementReference> _focusConfirmationModalButtonGroup = new();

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
                _msmDamageTypeList = await MsmDamageTypesQueryService.FetchAllAsync();
                _damageLevelId = 3;
                _mstContainerDamageDetailList = new();

                if (RequestContainerInfoId > 0)
                {
                    _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(RequestContainerInfoId);
                    _mstContainerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAsync(_mstContainer.ContainerNo);
                }

                if (EirId > 0)
                {
                    _isDisabled = true;
                    IsDisabledItem = true;
                    var mstEir = await MstEirQueryService.FetchByEirIdAsync(EirId);
                    _mstContainer.ContainerNo = mstEir.ContainerNo;
                    _mstContainer.ContainerSize = mstEir.ContainerSize;
                    _mstContainer.ContainerType = mstEir.ContainerType;
                    _mstContainer.ContainerHeight = mstEir.ContainerHeight;
                    _mstContainerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAndCreatedDateAsync(mstEir.ContainerNo, mstEir.CreatedDt);
                }

                if (_mstContainerDamage != null)
                {
                    _mstOriginalContainerDamage = _mstContainerDamage;
                    _damageLevelId = _mstContainerDamage.DamageLevelId;
                    _mstContainerDamageDetailList = await MstContainerDemageDetailsQueryService.FetchAllContainerListByContainerNoAsync(_mstContainerDamage.Id);
                }

                CreateInitialImage();

                switch (_mstContainer.ContainerSize)
                {
                    case "20":
                        _containerNoBackColor = DefaultColor.ContainerSize20BackColor;
                        break;

                    case "40":
                        _containerNoBackColor = DefaultColor.ContainerSize40BackColor;
                        break;

                    default:
                        _containerNoBackColor = DefaultColor.DisabledColor;
                        break;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void CreateInitialImage()
        {
            for (int i = 0; i < 7; i++)
            {
                _damageDataForImageList[i].ImageName = ImageList[i][0];
                _damageDataForImageList[i].ContainerNo = _mstContainer.ContainerNo;

                if (_mstContainerDamage != null)
                {
                    _damageDataForImageList[i].ContainerDamageId = _mstContainerDamage.Id;
                    _damageDataForImageList[i].DamageLevelId = _mstContainerDamage.DamageLevelId;
                }

                _damageDataForImageList[i].DamageSurfaceCode = ImageList[i][1];
                _damageDataForImageList[i].DamageDataForRectangleList = new();

                foreach (var containerDamageDetail in _mstContainerDamageDetailList)
                {
                    if (containerDamageDetail.DamageSurfaceCode == _damageDataForImageList[i].DamageSurfaceCode)
                    {
                        var contaierRectangle = new DamageDataForRectangle(containerDamageDetail);
                        _damageDataForImageList[i].DamageDataForRectangleList.Add(contaierRectangle);
                    }
                }
            }

            UpdateImage();
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _damageDataForImageList.ForEach(d => d.DamageLevelId = _damageLevelId);

                var mstContainerDamage = _damageDataForImageList.FirstOrDefault().ConvertToMstContainerDamage(_userName);
                var mstContainerDamageDetailList = _damageDataForImageList
                    .SelectMany(d => d.DamageDataForRectangleList, (d, r) => new MstContainerDamageDetail
                    {
                        DamageSurfaceCode = d.DamageSurfaceCode,
                        DamageTypeId = r.DamageTypeId,
                        XCoordinate = r.XCoordinate,
                        YCoordinate = r.YCoordinate,
                        Label = r.DeleteFlg == 1 ? r.OriginalLabel : r.NewLabel,
                        DeleteFlg = r.DeleteFlg,
                        Remarks = r.Remarks,
                        LastUpdatedByCd = _userName,
                        CreateDt = DateTime.Now
                    })
                    .ToList();

                if (!mstContainerDamageDetailList.Any(contianer => contianer.DeleteFlg == 0))
                    mstContainerDamage.DeleteFlg = 1;

                _mstOriginalContainerDamage.UpdateDt = DateTime.Now;
                _mstOriginalContainerDamage.DeleteFlg = 1;
                if (_mstOriginalContainerDamage.Id > 0)
                    await ContainerDamageTransactionService.UpdateAsync(mstContainerDamage, mstContainerDamageDetailList, _mstOriginalContainerDamage);
                else
                    await ContainerDamageTransactionService.SaveAsync(mstContainerDamage, mstContainerDamageDetailList);

                await LoadCurrentMasterDataAsync();

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessageList.Clear();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseConfirmationModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsRemoveSelectedRecordModal = false;
                    _showsClearListModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseConfirmationModalButton_OnClickAsync));
        }

        private async Task YesRemoveSelectedRecordButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesRemoveSelectedRecordButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (_selectedDamageDataList.Count > 0)
                        _editedDamageDataList.Remove(_selectedDamageDataList[0]);

                    _selectedDamageDataList = new();

                    _showsRemoveSelectedRecordModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesRemoveSelectedRecordButton_OnClickAsync));
        }

        private async Task YesClearListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesClearListButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedDamageDataList.Clear();
                    _selectedDamageDataList = new();
                    _showsClearListModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesClearListButton_OnClickAsync));
        }

        private async Task CloseSaveModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSaveModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSaveModalButton_OnClickAsync));
        }

        private async Task RemoveDamage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveDamage_OnClickAsync));
            try
            {
                if (!_selectedDamageDataList.Any())
                {
                    _errorMessageList.Add("「ダメージ」が選択されていません。");
                    return;
                }

                _showsRemoveSelectedRecordModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RemoveDamage_OnClickAsync));
        }

        private async Task ClickOnImage_OnClickAsync(MouseEventArgs e, string imageName, string surfaceCode)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedImage = imageName;

                int clickX = (int)e.OffsetX;
                int clickY = (int)e.OffsetY;
                switch (surfaceCode)
                {
                    case "L":
                        _damageDataForImageList[0] = DrawRectangleOnImage(_damageDataForImageList[0], clickX, clickY, surfaceCode);
                        break;
                    case "R":
                        _damageDataForImageList[1] = DrawRectangleOnImage(_damageDataForImageList[1], clickX, clickY, surfaceCode);
                        break;
                    case "F":
                        _damageDataForImageList[2] = DrawRectangleOnImage(_damageDataForImageList[2], clickX, clickY, surfaceCode);
                        break;
                    case "I":
                        _damageDataForImageList[3] = DrawRectangleOnImage(_damageDataForImageList[3], clickX, clickY, surfaceCode);
                        break;
                    case "T":
                        _damageDataForImageList[4] = DrawRectangleOnImage(_damageDataForImageList[4], clickX, clickY, surfaceCode);
                        break;
                    case "B":
                        _damageDataForImageList[5] = DrawRectangleOnImage(_damageDataForImageList[5], clickX, clickY, surfaceCode);
                        break;
                    case "D":
                        _damageDataForImageList[6] = DrawRectangleOnImage(_damageDataForImageList[6], clickX, clickY, surfaceCode);
                        break;
                    default:
                        break;
                }

                if (_errorMessageList.Any())
                    return;

                UpdateImage();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task RemoveAllRectangle_OnCLickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _damageDataForImageList.ForEach(d => d.DamageDataForRectangleList = d.DamageDataForRectangleList.Where(c => c.Id > 0).ToList());
                _damageDataForImageList.ForEach(d => d.DamageDataForRectangleList.ForEach(r => r.DeleteFlg = 1));
                UpdateImage();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task RemoveSelectedRectangle_OnCLickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var selectedRectangle = _damageDataForImageList
                    .SelectMany(p => p.DamageDataForRectangleList)
                    .FirstOrDefault(c => c.IsSelected);

                if (selectedRectangle == null)
                    return;

                foreach (var damageImage in _damageDataForImageList)
                {
                    var rectangleToRemove = damageImage.DamageDataForRectangleList.FirstOrDefault(d => d.IsSelected);

                    if (rectangleToRemove != null)
                    {
                        if (rectangleToRemove.Id > 0)
                            rectangleToRemove.DeleteFlg = 1;
                        else
                            damageImage.DamageDataForRectangleList.Remove(rectangleToRemove);
                    }

                    foreach (var damageDataForRectangle in damageImage.DamageDataForRectangleList)
                    {
                        if (damageDataForRectangle.NewLabel.StartsWith(selectedRectangle.NewLabel.Substring(0, selectedRectangle.NewLabel.Length - 1))
                            && int.TryParse(damageDataForRectangle.NewLabel.Substring(selectedRectangle.NewLabel.Length - 1), out int number)
                            && number > int.Parse(selectedRectangle.NewLabel.Substring(selectedRectangle.NewLabel.Length - 1)))
                        {
                            damageDataForRectangle.NewLabel = $"{selectedRectangle.NewLabel.Substring(0, selectedRectangle.NewLabel.Length - 1)}{number - 1}";
                        }
                    }
                }

                UpdateImage();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SaveBtn_OnCLickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = true;
                await FocusConfirmationModalButtonAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelBtn_OnCLickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    if (_errorMessageList.Any())
                        _errorMessageList.Clear();
                });

                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();

                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private DamageDataForImage DrawRectangleOnImage(DamageDataForImage damageDataForImage, int clickX, int clickY, string surfaceCode)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                damageDataForImage.DamageSurfaceCode = surfaceCode;
                damageDataForImage.DamageLevelId = _damageLevelId;

                var selectedRectangle = damageDataForImage.DamageDataForRectangleList?.FirstOrDefault(r =>
                clickX >= r.XCoordinate && clickX <= r.XCoordinate + r.Width &&
                clickY >= r.YCoordinate && clickY <= r.YCoordinate + r.Height
                );

                _damageDataForImageList.ForEach(d => d.DamageDataForRectangleList.ForEach(r => r.IsSelected = false));

                if (selectedRectangle != null)
                {
                    selectedRectangle.IsSelected = true;
                    StateHasChanged();
                    return damageDataForImage;
                }

                if (string.IsNullOrWhiteSpace(_damageType))
                {
                    _errorMessageList.Add("ダメージタイプを選択してください。");
                    return damageDataForImage;
                }

                int totalRectangleCount = _damageDataForImageList
                    .SelectMany(d => d.DamageDataForRectangleList)
                    .Count(r => r.DeleteFlg == 0);

                if (totalRectangleCount > 8)
                {
                    _errorMessageList.Add("選択できるダメージ箇所は最大9箇所です。");
                    return damageDataForImage;
                }

                var existLabelList = _damageDataForImageList
                    .SelectMany(d => d.DamageDataForRectangleList)  // Flatten all ChildLists
                    .Where(d => !string.IsNullOrWhiteSpace(d.NewLabel)
                        && d.NewLabel.StartsWith(_damageType)
                        && d.DeleteFlg == 0)
                    .ToList();

                var label = "";

                if (existLabelList.Any())
                {
                    int maxNumber = existLabelList
                        .Select(x => int.TryParse(x.NewLabel.Substring(_damageType.Length, 1), out int num) ? num : 0)
                        .Max();

                    label = $"{_damageType}{maxNumber + 1}";
                }
                else
                {
                    label = _damageType + "1";
                }

                var newRect = new DamageDataForRectangle
                {
                    Id = 0,
                    DamageTypeId = _msmDamageTypeList.FindByDamageType(_damageType),
                    XCoordinate = clickX - 28,
                    YCoordinate = clickY - 15,
                    Width = 60,
                    Height = 30,
                    NewLabel = label,
                    Remarks = ""
                };

                damageDataForImage.DamageDataForRectangleList.Add(newRect);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);

            return damageDataForImage;
        }

        private void UpdateImage()
        {
            var imageFilePath = "wwwroot/images/damages";

            Logger.WriteMethodStarted(_userName);
            try
            {
                foreach (var damageDataForImage in _damageDataForImageList)
                {

                    string imagePath = Path.Combine(imageFilePath, damageDataForImage.ImageName);
                    using var inputStream = File.OpenRead(imagePath);
                    using var originalBitmap = SKBitmap.Decode(inputStream);
                    using var surface = SKSurface.Create(new SKImageInfo(originalBitmap.Width, originalBitmap.Height));
                    SKCanvas canvas = surface.Canvas;
                    canvas.DrawBitmap(originalBitmap, 0, 0);

                    int imageWidth = originalBitmap.Width;
                    int imageHeight = originalBitmap.Height;

                    using var textPaint = new SKPaint
                    {
                        Color = SKColors.Red,
                        IsAntialias = true,
                        TextSize = 15

                    };

                    foreach (var rect in damageDataForImage.DamageDataForRectangleList)
                    {
                        if (rect.DeleteFlg == 1)
                            continue;

                        using var fillPaint = new SKPaint
                        {
                            Color = SKColors.White,
                            Style = SKPaintStyle.Fill
                        };

                        using var rectBorderPaint = new SKPaint
                        {
                            Color = rect.IsSelected ? SKColors.Blue : SKColors.Red,
                            Style = SKPaintStyle.Stroke,
                            StrokeWidth = rect.IsSelected ? 5 : 2,
                        };

                        if (rect.XCoordinate + rect.Width > imageWidth)
                        {
                            rect.XCoordinate = imageWidth - rect.Width - 2;
                        }
                        if (rect.YCoordinate + rect.Height > imageHeight)
                        {
                            rect.YCoordinate = imageHeight - rect.Height - 2;
                        }

                        if (rect.XCoordinate < 0) rect.XCoordinate = 0;
                        if (rect.YCoordinate < 0) rect.YCoordinate = 0;

                        canvas.DrawRect(rect.XCoordinate, rect.YCoordinate, rect.Width, rect.Height, fillPaint);
                        canvas.DrawRect(rect.XCoordinate, rect.YCoordinate, rect.Width, rect.Height, rectBorderPaint);
                        canvas.DrawText(rect.NewLabel, new SKPoint(rect.XCoordinate + 18, rect.YCoordinate + 22), textPaint);
                    }

                    using var image = surface.Snapshot();
                    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                    using var outputStream = new MemoryStream();
                    data.SaveTo(outputStream);

                    damageDataForImage.ImageData = $"data:image/png;base64,{Convert.ToBase64String(outputStream.ToArray())}";
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DamageTypeRadioButton_OnChangeAsync(ChangeEventArgs e)
        {
            _damageType = e.Value.ToString();
        }

        private async Task DamageLevelRadioButton_OnChangeAsync(ChangeEventArgs e)
        {
            _damageLevelId = Convert.ToInt32(e.Value.ToString());
        }

        private async Task FocusConfirmationModalButtonAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusConfirmationModalButtonGroup = new() { _focusConfirmationModalYesButton, _focusConfirmationModalNoButton };
            await _focusConfirmationModalYesButton.FocusAsync();
        }
    }
}
