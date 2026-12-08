using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.User.OperatorCodes;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MS_WEB.Pages.N4091
{
    public partial class N4091 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangesQueryService { get; set; } = null!;
        [Inject]
        public IMstEdiMonitorCommandService MstEdiMonitorsCommandService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IEdiMfrTransactionService EdiMfrTransactionService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4091> Logger { get; set; } = null!;
        [Parameter]
        public MstPortschedule SelectedPortSchedule { get; set; }
        [Parameter]
        public string SelectedImpVoyageNo { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private IN4091EdiFileReader _ediFileReader = new N4091EdiFileReader();
        private User _user = new();

        private List<string> _errorMessageList = new();
        private List<string> _errorMessages = new();
        private List<MstContainer> _lstMstContainer = new();
        private List<MsmContainer> _lstMsmContainer = new();
        private List<TextFileData> _files = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MsmShippingLine> _msmShippingLines = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _MFRReadingFileName = "";

        private bool _showsMFRReadingModel = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsMfrReadingLoadingIcon = false;
        private bool _disabledBtnMFRReading = false;
        private bool _isReloadBlData = false;
        private int _selectedFileType = 1;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
            _mstPortSchedules = await CreatePortSchedulesAsync();
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
        }

        private async Task SelectFolderAndReadFiles()
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectFolderAndReadFiles));
            try
            {
                ShowLoadingIcon();
                _disabledBtnMFRReading = true;
                var isValidFile = true;
                var result = await JS.InvokeAsync<FolderReadResult>("selectFolderAndReadTextFiles");
                var files = result.FileContents;
                _MFRReadingFileName = result.FolderPath;

                if (!files.Any())
                {
                    return;
                }

                StateHasChanged();
                await Task.Delay(300);

                foreach (var file in files)
                {
                    file.ContentArray = file.Content?.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                }

                _files = files;

                var errorFileModel = new ErrorFileModel();
                var selectedMsmVessel = _msmVessels.FirstOrDefault(x => x.VesselCd == SelectedPortSchedule.VesselCd);
                var errorFileName = string.Empty;

                if (_selectedFileType == 1)
                {
                    var lstEdiImiDataModel = new List<EdiImiDataModel>();
                    if (_ediFileReader.ReadEdiFileFromFolderForImi(_files, ref errorFileModel, ref lstEdiImiDataModel, SelectedImpVoyageNo, selectedMsmVessel.CallSign))
                    {
                        _errorMessages = errorFileModel.Errormessage;
                        foreach (var ediImiDataModel in lstEdiImiDataModel)
                        {
                            var isValidBlinImifile = false;
                            foreach (var ediImiInfo in ediImiDataModel.lstEdiImiModels)
                            {
                                if (await ValidatEdiImiModel(ediImiInfo))
                                {
                                    isValidBlinImifile = true;
                                    var successMsg = "NACCI電文[IMIファイル]が正常に取り込まれました。";
                                    await SaveEdiMonitorAsync(ediImiDataModel.FileName, successMsg, false);
                                    _isReloadBlData = true;
                                }
                                else
                                {
                                    if (!isValidBlinImifile)
                                    {
                                        _errorMessages.Add(ediImiInfo.FileName + " - " + ediImiInfo.BlNo);
                                        isValidFile = false;
                                    }
                                }
                            }
                        }

                        if (!isValidFile || _errorMessages.Any())
                        {
                            _showsMFRReadingModel = false;
                            return;
                        }
                        else
                        {
                            OpenSuccessMessageModal();
                        }
                    }
                    else
                    {
                        _errorMessages = errorFileModel.Errormessage;
                        _showsMFRReadingModel = false;
                        return;
                    }
                }
                else
                {
                    var lstEdiMfrModeles = new List<EdiMfrModel>();
                    if (_ediFileReader.ReadEdiFileFromFolder(_files, ref errorFileModel, ref lstEdiMfrModeles, SelectedImpVoyageNo, selectedMsmVessel.CallSign))
                    {
                        _errorMessages = errorFileModel.Errormessage;
                        foreach (var ediMfrModel in lstEdiMfrModeles)
                        {
                            if (await ValidatEdiMfrModel(ediMfrModel))
                            {
                                var successMsg = "NACCI電文[MFRファイル]が正常に取り込まれました。";
                                await SaveEdiMonitorAsync(ediMfrModel.FileName, successMsg, false);
                                _isReloadBlData = true;
                            }
                            else
                            {
                                _errorMessages.Add(ediMfrModel.FileName);
                                isValidFile = false;
                            }
                        }

                        if (!isValidFile || _errorMessages.Any())
                        {
                            _showsMFRReadingModel = false;
                            return;
                        }
                        else
                        {
                            OpenSuccessMessageModal();
                        }
                    }
                    else
                    {
                        _errorMessages = errorFileModel.Errormessage;
                        _showsMFRReadingModel = false;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _disabledBtnMFRReading = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectFolderAndReadFiles));
        }

        private async Task<bool> ValidatEdiMfrModel(EdiMfrModel ediMfrInfo)
        {
            var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            if (string.IsNullOrEmpty(msmOperator.OperatorNmJpn))
            {
                var errorMsg = $"入港予定に本船[{_operatorCd}]が存在しません。";
                await SaveEdiMonitorAsync(ediMfrInfo.FileName, errorMsg, true);
                return false;
            }
            ediMfrInfo.Operator_Nm_Jpn = msmOperator.OperatorNmJpn;

            var msmVessel = _msmVessels.FirstOrDefault(x => x.CallSign == ediMfrInfo.CallSign);
            if (msmVessel == null)
            {
                var errorMsg = $"入港予定に本船[{ediMfrInfo.CallSign}]/VOY[{ediMfrInfo.VoyageNo}]が存在しません。";
                await SaveEdiMonitorAsync(ediMfrInfo.FileName, errorMsg, true);
                return false;
            }

            ediMfrInfo.Vessel_Cd = msmVessel.VesselCd;
            ediMfrInfo.Vessel_Nm_En = msmVessel.VesselNmEng;
            ediMfrInfo.Vessel_Nm_Jpn = msmVessel.VesselNmJpn;

            var mstPortschedules = _mstPortSchedules.FindByVesselCdAndImportVoyageAndOperatorCd(msmVessel.VesselCd, ediMfrInfo.VoyageNo);
            var mstPortschedule = new MstPortschedule();

            if (User.CannotQueryAcrossOperators(_operatorCd))
                mstPortschedule = mstPortschedules.Where(x => x.OperatorCd == _operatorCd).FirstOrDefault();
            else
                mstPortschedule = mstPortschedules.FirstOrDefault();

            if (mstPortschedule == null || mstPortschedule.PortScheduleId == 0)
            {
                var errorMsg = $"入港予定に本船[{msmVessel.VesselCd}]/VOY[{ediMfrInfo.VoyageNo}]が存在しません。";
                await SaveEdiMonitorAsync(ediMfrInfo.FileName, errorMsg, true);
                return false;
            }

            ediMfrInfo.PortScheduleId = mstPortschedule.PortScheduleId;

            var msmShippingLine = _msmShippingLines.FirstOrDefault(x => x.NaccsCd == ediMfrInfo.NaccsCd);
            if (msmShippingLine == null)
            {
                var errorMsg = $"船社マスターにSCACコード[{ediMfrInfo.NaccsCd}]が登録されていません。";
                await SaveEdiMonitorAsync(ediMfrInfo.FileName, errorMsg, true);
                return false;
            }

            ediMfrInfo.ShippingCd = msmShippingLine.ShippingCd;
            ediMfrInfo.Shipping_NM_En = msmShippingLine.ShippingNmEng;
            ediMfrInfo.Shipping_NM_Jpn = msmShippingLine.ShippingNmJpn;

            if (string.IsNullOrEmpty(ediMfrInfo.BlNo))
            {
                var emptyCode = ediMfrInfo.NaccsCd + "EMPTY";
                var lastValue = await MstBlQueryService.FetchBlByEmptyCodeCdAsync(emptyCode);
                ediMfrInfo.BlNo = GetNextBlNo(lastValue, emptyCode);
            }

            if (!await ValidatePort(ediMfrInfo.Pod, ediMfrInfo)) return false;

            if (!string.IsNullOrEmpty(ediMfrInfo.Pol))
            {
                if (!await ValidatePort(ediMfrInfo.Pol, ediMfrInfo)) return false;
            }

            if (!string.IsNullOrEmpty(ediMfrInfo.FinalDestinationCode))
            {
                if (!await ValidatePort(ediMfrInfo.FinalDestinationCode, ediMfrInfo)) return false;
            }

            if (!string.IsNullOrEmpty(ediMfrInfo.BlPot))
            {
                if (!await ValidatePort(ediMfrInfo.BlPot, ediMfrInfo)) return false;
            }

            var mstBlForEdiMFr = await MstBlQueryService.FetchSplitedBlListByPortScheduleIdAndBlNoAndShippingCdAsync(ediMfrInfo.PortScheduleId, ediMfrInfo.BlNo, ediMfrInfo.ShippingCd, _operatorCd);
            if (mstBlForEdiMFr != null)
                ediMfrInfo.BlId = mstBlForEdiMFr.BlId;

            return await SaveBlandContainer(ediMfrInfo, mstPortschedule);
        }

        private async Task<bool> SaveBlandContainer(EdiMfrModel ediMfrInfo, MstPortschedule mstPortschedule)
        {
            try
            {
                mstPortschedule.PodBranchNo = ediMfrInfo.PodBranchNo;

                MstBl blInfo = new MstBl();
                blInfo.BlId = ediMfrInfo.BlId;
                blInfo.PortScheduleId = ediMfrInfo.PortScheduleId;
                blInfo.OperatorCd = _operatorCd;
                blInfo.OperatorNmJpn = ediMfrInfo.Operator_Nm_Jpn;
                blInfo.VesselCd = ediMfrInfo.Vessel_Cd?.Length > 5 ? ediMfrInfo.Vessel_Cd.Substring(0, 5) : ediMfrInfo.Vessel_Cd;
                blInfo.VesselNmEng = ediMfrInfo.Vessel_Nm_En;
                blInfo.VesselNmJpn = ediMfrInfo.Vessel_Nm_Jpn;
                blInfo.VoyageNo = ediMfrInfo.VoyageNo;
                blInfo.ShippingCd = ediMfrInfo.ShippingCd;
                blInfo.ShippingNmEng = ediMfrInfo.Shipping_NM_En;
                blInfo.ShippingNmJpn = ediMfrInfo.Shipping_NM_Jpn;
                blInfo.Pod = ediMfrInfo.Pod;
                blInfo.NaccsOpCd = ediMfrInfo.NaccsOperatorCd;
                blInfo.BlNo = ediMfrInfo.BlNo;
                blInfo.Pol = ediMfrInfo.Pol;
                blInfo.FinalDestinationCd = ediMfrInfo.FinalDestinationCode;
                blInfo.FinalDestinationNm = ediMfrInfo.FinalDestinationName;
                blInfo.Pot = ediMfrInfo.BlPot;
                blInfo.ShipperNm = ediMfrInfo.ShipperName;
                blInfo.ShipperAddr = ediMfrInfo.ShipperAddress;
                blInfo.ConsigneeNm = ediMfrInfo.ConsigneeName;
                blInfo.ConsigneeAddr = ediMfrInfo.ConsigneeAddress;
                blInfo.NotifyPartyNm = ediMfrInfo.NotifyPartyName;
                blInfo.NotifyParty1Nm = ediMfrInfo.NotifyParty1Name;
                blInfo.NotifyPartyAddr = ediMfrInfo.NotifyPartyAddress;
                blInfo.NotifyParty1Addr = ediMfrInfo.NotifyParty1Address;
                blInfo.CommodityNmEng = ediMfrInfo.CommodityNmEng;
                blInfo.CommodityNmJpn = ediMfrInfo.CommodityNmJp;
                blInfo.HsCd = ediMfrInfo.HSCode;
                blInfo.Marks = ediMfrInfo.MarkingNumber;
                blInfo.Quantity = ediMfrInfo.Quantity;
                blInfo.PackageCd = ediMfrInfo.PackageUnitCode?.Length > 2 ? ediMfrInfo.PackageUnitCode.Substring(0, 2) : ediMfrInfo.PackageUnitCode;
                blInfo.GrossWeight = ediMfrInfo.GrossWeight;
                blInfo.GrossWeightUnit = ediMfrInfo.GrossWeightUnitCode;
                blInfo.CargoWeight = ediMfrInfo.CargoWeight;
                blInfo.CargoWeightUnit = ediMfrInfo.CargoWeightUnitCode;
                blInfo.Measurement = ediMfrInfo.Measurement;
                blInfo.MeasurementUnit = ediMfrInfo.MeasurementUnitCode;
                blInfo.SpecialRemarksCd = ediMfrInfo.SpecialCargoCode;
                blInfo.TempDsFlg = ediMfrInfo.TempDsFlg;
                blInfo.TempDsReasonCd = ediMfrInfo.TempDsReasonCd;
                blInfo.TempDsTo = string.IsNullOrEmpty(ediMfrInfo.TempDsTo.Trim()) ? null :
                    DateTime.Now.AddDays(Convert.ToInt32(ediMfrInfo.TempDsTo.Trim()));
                blInfo.TransportFrom = string.IsNullOrEmpty(ediMfrInfo.TransportFrom.Trim()) ? null :
                    DateTime.ParseExact(ediMfrInfo.TransportFrom.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture);
                blInfo.TransportTo = string.IsNullOrEmpty(ediMfrInfo.TransportTo.Trim()) ? null :
                    DateTime.ParseExact(ediMfrInfo.TransportTo.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture);
                blInfo.TransportCd = ediMfrInfo.TransportCd;
                blInfo.PlaceOfArrivalCd = ediMfrInfo.DeliveryPlaceCode;
                blInfo.PlaceOfArrivalNm = ediMfrInfo.DeliveryPlaceName;
                blInfo.OtherLawCd1 = ediMfrInfo.BlortherLawCD_1;
                blInfo.OtherLawCd2 = ediMfrInfo.BlortherLawCD_2;
                blInfo.OtherLawCd3 = ediMfrInfo.BlortherLawCD_3;
                blInfo.OtherLawCd4 = ediMfrInfo.BlortherLawCD_4;
                blInfo.OtherLawCd5 = ediMfrInfo.BlortherLawCD_5;
                blInfo.Article = ediMfrInfo.Article;
                blInfo.LastUpdatedByCd = _operatorCd;

                if (!await ValidateAndBindContainerList(ediMfrInfo))
                    return false;

                if (ediMfrInfo.Containers.Count > 0)
                {
                    blInfo.DsServiceCd = ediMfrInfo.Containers[0]?.DsServiceCd;
                    blInfo.FreightformCd = ediMfrInfo.Containers[0]?.FreightFormCd;
                }

                await EdiMfrTransactionService.SaveBlAndContainersInfo(mstPortschedule, blInfo, _lstMsmContainer, _lstMstContainer, ediMfrInfo.FileName);

                return true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
                return false;
            }
        }

        private async Task<bool> ValidatePort(string portCode, EdiMfrModel ediMfrInfo)
        {
            var msmPort = await MsmPortQueryService.FetchByUnLoCodeAsync(portCode);
            if (msmPort == null)
            {
                var errorMsg = $"港マスターに[{portCode}]が登録されていません。";
                await SaveEdiMonitorAsync(ediMfrInfo.FileName, errorMsg, true);
                return false;
            }
            return true;
        }

        private async ValueTask<bool> ValidateAndBindContainerList(EdiMfrModel ediMfrModel)
        {
            try
            {
                _lstMsmContainer.Clear();
                _lstMstContainer.Clear();

                var dumyContainerNo = await MstContainerQueryService.FetchLastestDumyContainerNoAsyn() ?? "";
                var maxExistingNumber = 1;
                var nextNumber = 1;

                if (!string.IsNullOrWhiteSpace(dumyContainerNo))
                {
                    Match match = Regex.Match(dumyContainerNo, @"(\D+)(\d+)");
                    maxExistingNumber = int.Parse(match.Groups[2].Value);
                    nextNumber = maxExistingNumber + 1;
                }

                foreach (var containerInfo in ediMfrModel.Containers)
                {
                    if (!await ValidateFreightForm(containerInfo, ediMfrModel.FileName)) continue;

                    if (containerInfo.FreightFormCd == "F" && !await ValidateSealNumbers(containerInfo, ediMfrModel.FileName)) continue;

                    var naccsContainerSize = containerInfo.ContainerSizeHeight.Substring(0, 1);
                    var naccsContainerHeight = containerInfo.ContainerSizeHeight.Substring(1, 1);

                    if (!await ValidateContainerField(containerInfo.DsServiceCd, new[] { "51", "52", "53" }, "コンテナ条約適用識別", containerInfo, ediMfrModel.FileName)) continue;
                    if (!await ValidateContainerField(containerInfo.ContainerOwnerShipCd, new[] { "1", "2", "3", "4", "5" }, "コンテナ所有形態コード", containerInfo, ediMfrModel.FileName)) continue;
                    if (!await ValidateContainerField(containerInfo.VanningForm, new[] { "1", "4", "16" }, "バンニング形態コード", containerInfo, ediMfrModel.FileName)) continue;
                    if (!await ValidateContainerField(containerInfo.ContainerApplicableTreatyCd, new[] { "1", "2", "3" }, "コンテナ条約適用識別", containerInfo, ediMfrModel.FileName)) continue;

                    var naccsContainerData = await MsmNaccsTypeChangesQueryService.FetchBySizeHeightAndTypeAsync(naccsContainerSize, naccsContainerHeight, containerInfo.ContainerType);
                    if (naccsContainerData == null)
                    {
                        var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：NSCCSタイプ変換マスターに該当するサイズコード[{containerInfo.ContainerSizeHeight}]とタイプコード[{containerInfo.ContainerType}]が登録されていません。";
                        await SaveEdiMonitorAsync(ediMfrModel.FileName, errorMsg, true);
                        continue;
                    }

                    if (!string.IsNullOrEmpty(containerInfo.ContainerNo))
                    {
                        var containerMaster = new MsmContainer
                        {
                            ContainerNo = containerInfo.ContainerNo,
                            ContainerSizeCd = naccsContainerData.AomiContainerSizeCd,
                            ContainerTypeCd = naccsContainerData.AomiContainerTypeCd,
                            ContainerHeightCd = naccsContainerData.AomiContainerHeightCd,
                            ContainerOwnershipCd = containerInfo.ContainerOwnerShipCd?.Length > 1 ? containerInfo.ContainerOwnerShipCd.Substring(0, 1) : containerInfo.ContainerOwnerShipCd,
                            VanningForm = containerInfo.VanningForm?.Length > 2 ? containerInfo.VanningForm.Substring(0, 2) : containerInfo.VanningForm,
                            ContainerApplicableTreatyCd = containerInfo.ContainerApplicableTreatyCd?.Length > 1 ? containerInfo.ContainerApplicableTreatyCd.Substring(0, 1) : containerInfo.ContainerApplicableTreatyCd,
                            LastUpdatedByCd = _operatorCd
                        };
                        _lstMsmContainer.Add(containerMaster);
                    }

                    var container = new MstContainer
                    {
                        ShippingCd = ediMfrModel.ShippingCd,
                        ShippingNmJpn = ediMfrModel.Shipping_NM_Jpn,
                        VesselCd = ediMfrModel.Vessel_Cd,
                        VesselNmJpn = ediMfrModel.Vessel_Nm_Jpn,
                        PortScheduleId = ediMfrModel.PortScheduleId,
                        VoyageNo = ediMfrModel.VoyageNo,
                        Pol = ediMfrModel.Pol,
                        Pot = ediMfrModel.BlPot,
                        Pod = ediMfrModel.Pod,
                        FinalDestinationCd = ediMfrModel.FinalDestinationCode,
                        DestNm = ediMfrModel.FinalDestinationName,
                        PlaceOfArrivalCd = ediMfrModel.DeliveryPlaceCode,
                        PlaceOfArrivalNm = ediMfrModel.DeliveryPlaceName,
                        ContainerNo = AssignContainerNumbers(containerInfo.ContainerNo, ref nextNumber),
                        Seal1 = containerInfo.Seal1,
                        Seal2 = containerInfo.Seal2,
                        Seal3 = containerInfo.Seal3,
                        Seal4 = containerInfo.Seal4,
                        Seal5 = containerInfo.Seal5,
                        Seal6 = containerInfo.Seal6,
                        FreightformCd = containerInfo.FreightFormCd,
                        ContainerSize = naccsContainerData.AomiContainerSizeCd,
                        ContainerType = naccsContainerData.AomiContainerTypeCd,
                        ContainerHeight = naccsContainerData.AomiContainerHeightCd,
                        DsServiceCd = containerInfo.DsServiceCd,
                        ImpOrExp = 1,
                        LastUpdatedByCd = _operatorCd
                    };
                    _lstMstContainer.Add(container);
                }

                return true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
                return false;
            }
        }

        private async Task<bool> ValidateFreightForm(EdiMfrContainer containerInfo, string fileName)
        {
            if (string.IsNullOrEmpty(containerInfo.FreightFormCd) || (containerInfo.FreightFormCd != "4" && containerInfo.FreightFormCd != "5"))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：空／実入りコンテナ表示[{containerInfo.FreightFormCd}]が正しくありません";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            containerInfo.FreightFormCd = containerInfo.FreightFormCd == "5" ? "F" : "E";
            return true;
        }

        private async Task<bool> ValidateSealNumbers(EdiMfrContainer containerInfo, string fileName)
        {
            if (string.IsNullOrEmpty(containerInfo.Seal1) && string.IsNullOrEmpty(containerInfo.Seal2) &&
                string.IsNullOrEmpty(containerInfo.Seal3) && string.IsNullOrEmpty(containerInfo.Seal4) &&
                string.IsNullOrEmpty(containerInfo.Seal5))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：シール番号が登録されていません。";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            return true;
        }

        private async Task<bool> ValidateContainerField(string value, string[] validValues, string fieldName, EdiMfrContainer containerInfo, string fileName)
        {
            if (!string.IsNullOrEmpty(value) && !validValues.Contains(value))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：{fieldName}[{value}]が正しくありません。";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            return true;
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void OpenSuccessMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                });
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                });
                if (_isReloadBlData)
                    await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SaveEdiMonitorAsync(string fileName, string errorMsg, bool IsError)
        {
            var ediMonitor = new MstEdiMonitor
            {
                EdiType = "NACCS",
                ReceiveFile = fileName,
                Error = IsError,
                Message = errorMsg,
                OperatorCd = _operatorCd,
                ProcessTime = DateTime.Now,
                DisplayFlg = 1
            };
            await MstEdiMonitorsCommandService.SaveAsync(ediMonitor);
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchImportPortscheduleAsync(_operatorCd);
            return portSchedules.FindByEtaFrontRear3MonthsBetween();
        }

        private void ShowLoadingIcon() => _showsMfrReadingLoadingIcon = true;

        private void HideLoadingIcon() => _showsMfrReadingLoadingIcon = false;

        public string GetNextBlNo(string? lastValue, string prefix)
        {
            if (lastValue == null)
            {
                return prefix + "001";
            }
            Match match = Regex.Match(lastValue, @"(\D+)(\d+)");
            if (match.Success)
            {
                var number = int.Parse(match.Groups[2].Value) + 1;

                return $"{prefix}{number:D3}";
            }
            else
            {
                return prefix + "001";
            }
        }

        public string AssignContainerNumbers(string containerNo, ref int nextNumber)
        {
            var prefix = "DUMY";
            var maxDigits = 7;

            if (string.IsNullOrWhiteSpace(containerNo))
            {
                containerNo = $"{prefix}{nextNumber.ToString($"D{maxDigits}")}";
                nextNumber++;
            }
            return containerNo;
        }

        private async Task<bool> ValidatEdiImiModel(EdiImiModel ediImiInfo)
        {
            var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            if (string.IsNullOrEmpty(msmOperator.OperatorNmJpn))
            {
                var errorMsg = $"入港予定に本船[{_operatorCd}]が存在しません。";
                await SaveEdiMonitorAsync(ediImiInfo.FileName, errorMsg, true);
                return false;
            }
            ediImiInfo.Operator_Nm_Jpn = msmOperator.OperatorNmJpn;

            var msmVessel = _msmVessels.FirstOrDefault(x => x.CallSign == ediImiInfo.CallSign);
            if (msmVessel == null)
            {
                var errorMsg = $"入港予定に本船[{ediImiInfo.CallSign}]/VOY[{ediImiInfo.VoyageNo}]が存在しません。";
                await SaveEdiMonitorAsync(ediImiInfo.FileName, errorMsg, true);
                return false;
            }

            ediImiInfo.Vessel_Cd = msmVessel.VesselCd;
            ediImiInfo.Vessel_Nm_En = msmVessel.VesselNmEng;
            ediImiInfo.Vessel_Nm_Jpn = msmVessel.VesselNmJpn;

            var mstPortschedules = _mstPortSchedules.FindByVesselCdAndImportVoyageAndOperatorCd(msmVessel.VesselCd, ediImiInfo.VoyageNo);
            var mstPortschedule = new MstPortschedule();

            if (User.CannotQueryAcrossOperators(_operatorCd))
                mstPortschedule = mstPortschedules.Where(x => x.OperatorCd == _operatorCd).FirstOrDefault();
            else
                mstPortschedule = mstPortschedules.FirstOrDefault();

            if (mstPortschedule == null || mstPortschedule.PortScheduleId == 0)
            {
                return false;
            }

            ediImiInfo.PortScheduleId = mstPortschedule.PortScheduleId;

            var msmShippingLine = _msmShippingLines.FirstOrDefault(x => x.NaccsCd == ediImiInfo.NaccsCd);
            if (msmShippingLine == null)
            {
                return false;
            }

            ediImiInfo.ShippingCd = msmShippingLine.ShippingCd;
            ediImiInfo.Shipping_NM_En = msmShippingLine.ShippingNmEng;
            ediImiInfo.Shipping_NM_Jpn = msmShippingLine.ShippingNmJpn;

            if (string.IsNullOrEmpty(ediImiInfo.BlNo))
            {
                var emptyCode = ediImiInfo.NaccsCd + "EMPTY";
                var lastValue = await MstBlQueryService.FetchBlByEmptyCodeCdAsync(emptyCode);
                ediImiInfo.BlNo = GetNextBlNo(lastValue, emptyCode);
            }

            if (!await ValidatePortForImi(ediImiInfo.Pod, ediImiInfo)) return false;

            if (!string.IsNullOrEmpty(ediImiInfo.Pol))
            {
                if (!await ValidatePortForImi(ediImiInfo.Pol, ediImiInfo)) return false;
            }

            if (!string.IsNullOrEmpty(ediImiInfo.FinalDestinationCode))
            {
                if (!await ValidatePortForImi(ediImiInfo.FinalDestinationCode, ediImiInfo)) return false;
            }

            if (!string.IsNullOrEmpty(ediImiInfo.BlPot))
            {
                if (!await ValidatePortForImi(ediImiInfo.BlPot, ediImiInfo)) return false;
            }

            var mstBlForEdiMFr = await MstBlQueryService.FetchSplitedBlListByPortScheduleIdAndBlNoAndShippingCdAsync(ediImiInfo.PortScheduleId, ediImiInfo.BlNo, ediImiInfo.ShippingCd, _operatorCd);
            if (mstBlForEdiMFr != null)
                ediImiInfo.BlId = mstBlForEdiMFr.BlId;

            return await SaveBlandContainerForImi(ediImiInfo, mstPortschedule);
        }

        private async Task<bool> SaveBlandContainerForImi(EdiImiModel ediImiInfo, MstPortschedule mstPortschedule)
        {
            try
            {
                mstPortschedule.PodBranchNo = ediImiInfo.PodBranchNo;

                MstBl blInfo = new MstBl();
                blInfo.BlId = ediImiInfo.BlId;
                blInfo.PortScheduleId = ediImiInfo.PortScheduleId;
                blInfo.OperatorCd = _operatorCd;
                blInfo.OperatorNmJpn = ediImiInfo.Operator_Nm_Jpn;
                blInfo.VesselCd = ediImiInfo.Vessel_Cd?.Length > 5 ? ediImiInfo.Vessel_Cd.Substring(0, 5) : ediImiInfo.Vessel_Cd;
                blInfo.VesselNmEng = ediImiInfo.Vessel_Nm_En;
                blInfo.VesselNmJpn = ediImiInfo.Vessel_Nm_Jpn;
                blInfo.VoyageNo = ediImiInfo.VoyageNo;
                blInfo.ShippingCd = ediImiInfo.ShippingCd;
                blInfo.ShippingNmEng = ediImiInfo.Shipping_NM_En;
                blInfo.ShippingNmJpn = ediImiInfo.Shipping_NM_Jpn;
                blInfo.Pod = ediImiInfo.Pod;
                blInfo.NaccsOpCd = ediImiInfo.NaccsOperatorCd;
                blInfo.BlNo = ediImiInfo.BlNo;
                blInfo.Pol = ediImiInfo.Pol;
                blInfo.FinalDestinationCd = ediImiInfo.FinalDestinationCode;
                blInfo.FinalDestinationNm = ediImiInfo.FinalDestinationName;
                blInfo.Pot = ediImiInfo.BlPot;
                blInfo.ShipperNm = ediImiInfo.ShipperName;
                blInfo.ShipperAddr = ediImiInfo.ShipperAddress;
                blInfo.ConsigneeNm = ediImiInfo.ConsigneeName;
                blInfo.ConsigneeAddr = ediImiInfo.ConsigneeAddress;
                blInfo.NotifyPartyNm = ediImiInfo.NotifyPartyName;
                blInfo.NotifyParty1Nm = ediImiInfo.NotifyParty1Name;
                blInfo.NotifyPartyAddr = ediImiInfo.NotifyPartyAddress;
                blInfo.NotifyParty1Addr = ediImiInfo.NotifyParty1Address;
                blInfo.CommodityNmEng = ediImiInfo.CommodityNmEng;
                blInfo.CommodityNmJpn = ediImiInfo.CommodityNmJp;
                blInfo.HsCd = ediImiInfo.HSCode;
                blInfo.Marks = ediImiInfo.MarkingNumber;
                blInfo.Quantity = ediImiInfo.Quantity;
                blInfo.PackageCd = ediImiInfo.PackageUnitCode?.Length > 2 ? ediImiInfo.PackageUnitCode.Substring(0, 2) : ediImiInfo.PackageUnitCode;
                blInfo.GrossWeight = ediImiInfo.GrossWeight;
                blInfo.GrossWeightUnit = ediImiInfo.GrossWeightUnitCode;
                blInfo.CargoWeight = ediImiInfo.CargoWeight;
                blInfo.CargoWeightUnit = ediImiInfo.CargoWeightUnitCode;
                blInfo.Measurement = ediImiInfo.Measurement;
                blInfo.MeasurementUnit = ediImiInfo.MeasurementUnitCode;
                blInfo.SpecialRemarksCd = ediImiInfo.SpecialCargoCode;
                blInfo.TempDsFlg = ediImiInfo.TempDsFlg;
                blInfo.TempDsReasonCd = ediImiInfo.TempDsReasonCd;
                blInfo.TempDsTo = string.IsNullOrEmpty(ediImiInfo.TempDsTo.Trim()) ? null :
                    DateTime.Now.AddDays(Convert.ToInt32(ediImiInfo.TempDsTo.Trim()));
                blInfo.TransportFrom = string.IsNullOrEmpty(ediImiInfo.TransportFrom.Trim()) ? null :
                    DateTime.ParseExact(ediImiInfo.TransportFrom.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture);
                blInfo.TransportTo = string.IsNullOrEmpty(ediImiInfo.TransportTo.Trim()) ? null :
                    DateTime.ParseExact(ediImiInfo.TransportTo.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture);
                blInfo.TransportCd = ediImiInfo.TransportCd;
                blInfo.PlaceOfArrivalCd = ediImiInfo.DeliveryPlaceCode;
                blInfo.PlaceOfArrivalNm = ediImiInfo.DeliveryPlaceName;
                blInfo.OtherLawCd1 = ediImiInfo.BlortherLawCD_1;
                blInfo.OtherLawCd2 = ediImiInfo.BlortherLawCD_2;
                blInfo.OtherLawCd3 = ediImiInfo.BlortherLawCD_3;
                blInfo.OtherLawCd4 = ediImiInfo.BlortherLawCD_4;
                blInfo.OtherLawCd5 = ediImiInfo.BlortherLawCD_5;
                blInfo.Article = ediImiInfo.Article;
                blInfo.LastUpdatedByCd = _operatorCd;

                if (!await ValidateAndBindContainerListForImi(ediImiInfo))
                    return false;

                if (ediImiInfo.Containers.Count > 0)
                {
                    blInfo.DsServiceCd = ediImiInfo.Containers[0]?.DsServiceCd;
                    blInfo.FreightformCd = ediImiInfo.Containers[0]?.FreightFormCd;
                }

                await EdiMfrTransactionService.SaveBlAndContainersInfo(mstPortschedule, blInfo, _lstMsmContainer, _lstMstContainer, ediImiInfo.FileName);

                return true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
                return false;
            }
        }

        private async Task<bool> ValidatePortForImi(string portCode, EdiImiModel ediImiInfo)
        {

            var msmPort = await MsmPortQueryService.FetchByUnLoCodeAsync(portCode);
            if (msmPort == null)
            {
                var errorMsg = $"港マスターに[{portCode}]が登録されていません。";
                await SaveEdiMonitorAsync(ediImiInfo.FileName, errorMsg, true);
                return false;
            }
            return true;
        }

        private async ValueTask<bool> ValidateAndBindContainerListForImi(EdiImiModel ediImiModel)
        {
            try
            {
                _lstMsmContainer.Clear();
                _lstMstContainer.Clear();

                var dumyContainerNo = await MstContainerQueryService.FetchLastestDumyContainerNoAsyn() ?? "";
                var maxExistingNumber = 1;
                var nextNumber = 1;

                if (!string.IsNullOrWhiteSpace(dumyContainerNo))
                {
                    Match match = Regex.Match(dumyContainerNo, @"(\D+)(\d+)");
                    maxExistingNumber = int.Parse(match.Groups[2].Value);
                    nextNumber = maxExistingNumber + 1;
                }

                foreach (var containerInfo in ediImiModel.Containers)
                {
                    if (!await ValidateFreightFormForImi(containerInfo, ediImiModel.FileName)) continue;

                    if (containerInfo.FreightFormCd == "F" && !await ValidateSealNumbersForImi(containerInfo, ediImiModel.FileName)) continue;

                    var naccsContainerSize = containerInfo.ContainerSizeHeight.Substring(0, 1);
                    var naccsContainerHeight = containerInfo.ContainerSizeHeight.Substring(1, 1);

                    if (!await ValidateContainerFieldForImi(containerInfo.DsServiceCd, new[] { "51", "52", "53" }, "コンテナ条約適用識別", containerInfo, ediImiModel.FileName)) continue;
                    if (!await ValidateContainerFieldForImi(containerInfo.ContainerOwnerShipCd, new[] { "1", "2", "3", "4", "5" }, "コンテナ所有形態コード", containerInfo, ediImiModel.FileName)) continue;
                    if (!await ValidateContainerFieldForImi(containerInfo.VanningForm, new[] { "1", "4", "16" }, "バンニング形態コード", containerInfo, ediImiModel.FileName)) continue;
                    if (!await ValidateContainerFieldForImi(containerInfo.ContainerApplicableTreatyCd, new[] { "1", "2", "3" }, "コンテナ条約適用識別", containerInfo, ediImiModel.FileName)) continue;

                    var naccsContainerData = await MsmNaccsTypeChangesQueryService.FetchBySizeHeightAndTypeAsync(naccsContainerSize, naccsContainerHeight, containerInfo.ContainerType);
                    if (naccsContainerData == null)
                    {
                        var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：NSCCSタイプ変換マスターに該当するサイズコード[{containerInfo.ContainerSizeHeight}]とタイプコード[{containerInfo.ContainerType}]が登録されていません。";
                        await SaveEdiMonitorAsync(ediImiModel.FileName, errorMsg, true);
                        continue;
                    }

                    if (!string.IsNullOrEmpty(containerInfo.ContainerNo))
                    {
                        var containerMaster = new MsmContainer
                        {
                            ContainerNo = containerInfo.ContainerNo,
                            ContainerSizeCd = naccsContainerData.AomiContainerSizeCd,
                            ContainerTypeCd = naccsContainerData.AomiContainerTypeCd,
                            ContainerHeightCd = naccsContainerData.AomiContainerHeightCd,
                            ContainerOwnershipCd = containerInfo.ContainerOwnerShipCd?.Length > 1 ? containerInfo.ContainerOwnerShipCd.Substring(0, 1) : containerInfo.ContainerOwnerShipCd,
                            VanningForm = containerInfo.VanningForm?.Length > 2 ? containerInfo.VanningForm.Substring(0, 2) : containerInfo.VanningForm,
                            ContainerApplicableTreatyCd = containerInfo.ContainerApplicableTreatyCd?.Length > 1 ? containerInfo.ContainerApplicableTreatyCd.Substring(0, 1) : containerInfo.ContainerApplicableTreatyCd,
                            LastUpdatedByCd = _operatorCd
                        };
                        _lstMsmContainer.Add(containerMaster);
                    }

                    var container = new MstContainer
                    {
                        ShippingCd = ediImiModel.ShippingCd,
                        ShippingNmJpn = ediImiModel.Shipping_NM_Jpn,
                        VesselCd = ediImiModel.Vessel_Cd,
                        VesselNmJpn = ediImiModel.Vessel_Nm_Jpn,
                        PortScheduleId = ediImiModel.PortScheduleId,
                        VoyageNo = ediImiModel.VoyageNo,
                        Pol = ediImiModel.Pol,
                        Pot = ediImiModel.BlPot,
                        Pod = ediImiModel.Pod,
                        FinalDestinationCd = ediImiModel.FinalDestinationCode,
                        DestNm = ediImiModel.FinalDestinationName,
                        PlaceOfArrivalCd = ediImiModel.DeliveryPlaceCode,
                        PlaceOfArrivalNm = ediImiModel.DeliveryPlaceName,
                        ContainerNo = AssignContainerNumbers(containerInfo.ContainerNo, ref nextNumber),
                        Seal1 = containerInfo.Seal1,
                        Seal2 = containerInfo.Seal2,
                        Seal3 = containerInfo.Seal3,
                        Seal4 = containerInfo.Seal4,
                        Seal5 = containerInfo.Seal5,
                        Seal6 = containerInfo.Seal6,
                        FreightformCd = containerInfo.FreightFormCd,
                        ContainerSize = naccsContainerData.AomiContainerSizeCd,
                        ContainerType = naccsContainerData.AomiContainerTypeCd,
                        ContainerHeight = naccsContainerData.AomiContainerHeightCd,
                        DsServiceCd = containerInfo.DsServiceCd,
                        ImpOrExp = 1,
                        LastUpdatedByCd = _operatorCd
                    };
                    _lstMstContainer.Add(container);
                }

                return true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
                return false;
            }
        }

        private async Task<bool> ValidateFreightFormForImi(EdiImiContainer containerInfo, string fileName)
        {
            if (string.IsNullOrEmpty(containerInfo.FreightFormCd) || (containerInfo.FreightFormCd != "4" && containerInfo.FreightFormCd != "5"))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：空／実入りコンテナ表示[{containerInfo.FreightFormCd}]が正しくありません";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            containerInfo.FreightFormCd = containerInfo.FreightFormCd == "5" ? "F" : "E";
            return true;
        }

        private async Task<bool> ValidateSealNumbersForImi(EdiImiContainer containerInfo, string fileName)
        {
            if (string.IsNullOrEmpty(containerInfo.Seal1) && string.IsNullOrEmpty(containerInfo.Seal2) &&
                string.IsNullOrEmpty(containerInfo.Seal3) && string.IsNullOrEmpty(containerInfo.Seal4) &&
                string.IsNullOrEmpty(containerInfo.Seal5))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：シール番号が登録されていません。";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            return true;
        }

        private async Task<bool> ValidateContainerFieldForImi(string value, string[] validValues, string fieldName, EdiImiContainer containerInfo, string fileName)
        {
            if (!string.IsNullOrEmpty(value) && !validValues.Contains(value))
            {
                var errorMsg = $"コンテナ番号[{containerInfo.ContainerNo}]：{fieldName}[{value}]が正しくありません。";
                await SaveEdiMonitorAsync(fileName, errorMsg, true);
                return false;
            }
            return true;
        }
    }
}
