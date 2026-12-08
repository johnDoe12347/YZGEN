using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MS_WEB.Pages.N4091
{
    public class N4091EdiFileReader : IN4091EdiFileReader
    {
        private string _selectedImpVoyageNo = "";
        private string _selectedcallSign = "";
        private List<string> _selectedFiles = new();

        public bool ReadEdiFileFromFolder(List<TextFileData>? files, ref ErrorFileModel errorFileModel, ref List<EdiMfrModel> lstEdiMfrModels,
            string selectedImpVoyageNo, string callSign)
        {
            List<string> lstMfrErrorMsg = new List<string>();
            if (files.Any())
            {
                _selectedImpVoyageNo = selectedImpVoyageNo;
                _selectedcallSign = callSign;
                _selectedFiles.Clear();

                foreach (var file in files)
                {
                    var ediMfr = new EdiMfrModel();
                    if (ConvertIntoEdiMfrModel(file.ContentArray, ref ediMfr, file.Name))
                    {
                        lstEdiMfrModels.Add(ediMfr);
                    }
                    else
                    {
                        lstMfrErrorMsg.Add(file.Name);
                    }
                }

                errorFileModel.Errormessage = lstMfrErrorMsg;

                if (lstEdiMfrModels.Any())
                    return true;
            }
            return false;
        }

        public bool ConvertIntoEdiMfrModel(string[] rcvFileLineList, ref EdiMfrModel ediMfr, string fileName)
        {
            try
            {
                if (rcvFileLineList == null || rcvFileLineList.Length == 0)
                    return false;

                var mfr = rcvFileLineList[0];
                if (string.IsNullOrEmpty(mfr) || mfr.Substring(3, 3) != "MFR")
                    return false;

                if (_selectedcallSign != rcvFileLineList[6].Trim() || _selectedImpVoyageNo != rcvFileLineList[8].Trim())
                    return false;

                ediMfr = new EdiMfrModel();

                ediMfr.IsMFR = mfr.Substring(3, 3) == "MFR";//rcvFileLineList[0].Trim() == "MFR";
                ediMfr.FileName = fileName;
                ediMfr.CallSign = rcvFileLineList[6].Trim();
                ediMfr.VoyageNo = rcvFileLineList[8].Trim();
                ediMfr.NaccsCd = rcvFileLineList[9].Trim();
                ediMfr.Pod = rcvFileLineList[10].Trim();
                ediMfr.PodBranchNo = rcvFileLineList[11].Trim();
                ediMfr.NaccsOperatorCd = rcvFileLineList[13].Trim();
                ediMfr.BlNo = rcvFileLineList[14].Trim();
                ediMfr.Pol = rcvFileLineList[15].Trim();
                ediMfr.FinalDestinationCode = rcvFileLineList[16].Trim();
                ediMfr.FinalDestinationName = rcvFileLineList[17].Trim();
                ediMfr.BlPot = rcvFileLineList[18].Trim();
                ediMfr.ShipperCode = rcvFileLineList[20].Trim();
                ediMfr.ShipperName = rcvFileLineList[21].Trim();
                ediMfr.ShipperAddress = rcvFileLineList[22].Trim();
                ediMfr.ConsigneeCode = rcvFileLineList[30].Trim();
                ediMfr.ConsigneeName = rcvFileLineList[31].Trim();
                ediMfr.ConsigneeAddress = rcvFileLineList[32].Trim();
                ediMfr.NotifyPartyName = rcvFileLineList[41].Trim();
                ediMfr.NotifyPartyAddress = rcvFileLineList[42].Trim();
                ediMfr.NotifyParty1Name = rcvFileLineList[51].Trim();
                ediMfr.NotifyParty1Address = rcvFileLineList[52].Trim();
                ediMfr.CommodityNmEng = rcvFileLineList[60].Trim();
                ediMfr.CommodityNmJp = rcvFileLineList[60].Trim();
                ediMfr.HSCode = rcvFileLineList[61].Trim();
                ediMfr.MarkingNumber = rcvFileLineList[62].Trim();
                ediMfr.Quantity = string.IsNullOrWhiteSpace(rcvFileLineList[63].Trim()) ? null : int.Parse(rcvFileLineList[63].Trim());
                ediMfr.PackageUnitCode = rcvFileLineList[64].Trim();
                ediMfr.GrossWeight = string.IsNullOrWhiteSpace(rcvFileLineList[65].Trim()) ? null : decimal.Parse(rcvFileLineList[65].Trim());
                ediMfr.GrossWeightUnitCode = rcvFileLineList[66].Trim();
                ediMfr.CargoWeight = string.IsNullOrWhiteSpace(rcvFileLineList[67].Trim()) ? null : decimal.Parse(rcvFileLineList[67].Trim());
                ediMfr.CargoWeightUnitCode = rcvFileLineList[68].Trim();
                ediMfr.Measurement = string.IsNullOrWhiteSpace(rcvFileLineList[69].Trim()) ? null : decimal.Parse(rcvFileLineList[69].Trim());
                ediMfr.MeasurementUnitCode = rcvFileLineList[70].Trim();
                ediMfr.SpecialCargoCode = rcvFileLineList[72].Trim();
                ediMfr.TempDsFlg = rcvFileLineList[78].Trim();
                ediMfr.TempDsReasonCd = rcvFileLineList[79].Trim();
                ediMfr.TempDsTo = rcvFileLineList[80].Trim();
                ediMfr.TransportFrom = rcvFileLineList[81].Trim();
                ediMfr.TransportTo = rcvFileLineList[82].Trim();
                ediMfr.TransportCd = rcvFileLineList[83].Trim();
                ediMfr.DeliveryPlaceCode = rcvFileLineList[84].Trim();
                ediMfr.DeliveryPlaceName = rcvFileLineList[85].Trim();
                ediMfr.BlortherLawCD_1 = rcvFileLineList[86].Trim();
                ediMfr.BlortherLawCD_2 = rcvFileLineList[87].Trim();
                ediMfr.BlortherLawCD_3 = rcvFileLineList[88].Trim();
                ediMfr.BlortherLawCD_4 = rcvFileLineList[89].Trim();
                ediMfr.BlortherLawCD_5 = rcvFileLineList[90].Trim();
                ediMfr.Article = rcvFileLineList[91].Trim();

                var containerStartIndex = 92;
                const int linesPerContainer = 15;
                bool isEOF = false;

                while (!isEOF && containerStartIndex + 13 < rcvFileLineList.Length)
                {
                    var container = new EdiMfrContainer
                    {
                        ContainerNo = rcvFileLineList[containerStartIndex].Trim(),
                        Seal1 = rcvFileLineList[containerStartIndex + 1].Trim(),
                        Seal2 = rcvFileLineList[containerStartIndex + 2].Trim(),
                        Seal3 = rcvFileLineList[containerStartIndex + 3].Trim(),
                        Seal4 = rcvFileLineList[containerStartIndex + 4].Trim(),
                        Seal5 = rcvFileLineList[containerStartIndex + 5].Trim(),
                        Seal6 = rcvFileLineList[containerStartIndex + 6].Trim(),
                        FreightFormCd = rcvFileLineList[containerStartIndex + 7].Trim(),
                        ContainerSizeHeight = rcvFileLineList[containerStartIndex + 8].Trim(),
                        ContainerType = rcvFileLineList[containerStartIndex + 9].Trim(),
                        DsServiceCd = rcvFileLineList[containerStartIndex + 10].Trim(),
                        ContainerOwnerShipCd = rcvFileLineList[containerStartIndex + 11].Trim(),
                        VanningForm = rcvFileLineList[containerStartIndex + 12].Trim(),
                        ContainerApplicableTreatyCd = rcvFileLineList[containerStartIndex + 13].Trim()
                    };

                    int eofLineIndex = containerStartIndex + 14;
                    if (eofLineIndex < rcvFileLineList.Length)
                    {
                        string eofValue = rcvFileLineList[eofLineIndex].Trim();
                        container.EOF = eofValue;

                        if (eofValue == "/EOF")
                            isEOF = true;
                    }
                    else
                    {
                        isEOF = true;
                    }

                    ediMfr.Containers.Add(container);
                    containerStartIndex += linesPerContainer;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ReadEdiFileFromFolderForImi(List<TextFileData>? files, ref ErrorFileModel errorFileModel, ref List<EdiImiDataModel> lstEdiImiDataModel,
           string selectedImpVoyageNo, string callSign)
        {
            List<string> lstediImiErrorMsg = new List<string>();
            if (files.Any())
            {
                _selectedImpVoyageNo = selectedImpVoyageNo;
                _selectedcallSign = callSign;
                _selectedFiles.Clear();

                foreach (var file in files)
                {
                    var ediImiDataModel = ConvertIntoEdiImiModels(file.ContentArray, file.Name);
                    if (ediImiDataModel.IsValid)
                    {
                        lstEdiImiDataModel.Add(ediImiDataModel);
                    }
                    else
                    {
                        lstediImiErrorMsg.Add(file.Name);
                    }
                }

                errorFileModel.Errormessage = lstediImiErrorMsg;

                if (lstEdiImiDataModel.Any())
                    return true;
            }
            return false;
        }

        public EdiImiDataModel ConvertIntoEdiImiModels(string[] rcvFileLineList, string fileName)
        {
            var ediImiData = new EdiImiDataModel();
            try
            {
                ediImiData.IsValid = true;
                ediImiData.IsImi = true;
                ediImiData.FileName = fileName;

                if (rcvFileLineList == null || rcvFileLineList.Length == 0)
                {
                    ediImiData.IsValid = false;
                    return ediImiData;
                }

                List<EdiImiModel> ediImiList = new List<EdiImiModel>();

                var imi = rcvFileLineList[0];
                if (string.IsNullOrEmpty(imi) || !imi.Contains("IMI  SAS087"))
                {
                    ediImiData.IsValid = false;
                    return ediImiData;
                }

                if (_selectedcallSign != rcvFileLineList[3].Trim() ||
                    _selectedImpVoyageNo != rcvFileLineList[9].Trim())
                {
                    ediImiData.IsValid = false;
                    return ediImiData;
                }

                string CallSign = rcvFileLineList[3].Trim();
                string Pod = rcvFileLineList[5].Trim();
                string PodBranchNo = rcvFileLineList[6].Trim();
                string NaccsOperatorCd = rcvFileLineList[7].Trim();
                string VoyageNo = rcvFileLineList[9].Trim();
                int blIndex = 12;
                while (blIndex < rcvFileLineList.Length)
                {
                    if (blIndex + 79 > rcvFileLineList.Length)
                        break;

                    var ediImi = new EdiImiModel();

                    ediImi.FileName = fileName;
                    ediImi.CallSign = CallSign;
                    ediImi.Pod = Pod;
                    ediImi.NaccsOperatorCd = NaccsOperatorCd;
                    ediImi.VoyageNo = VoyageNo;
                    ediImi.BlNo = rcvFileLineList[blIndex].Trim();
                    ediImi.NaccsCd = rcvFileLineList[blIndex + 1].Trim();
                    ediImi.PodBranchNo = PodBranchNo;
                    ediImi.Pol = rcvFileLineList[blIndex + 2].Trim();
                    ediImi.FinalDestinationCode = rcvFileLineList[blIndex + 3].Trim();
                    ediImi.FinalDestinationName = rcvFileLineList[blIndex + 4].Trim();
                    ediImi.BlPot = rcvFileLineList[blIndex + 5].Trim();
                    ediImi.ShipperCode = rcvFileLineList[blIndex + 7].Trim();
                    ediImi.ShipperName = rcvFileLineList[blIndex + 8].Trim();
                    ediImi.ShipperAddress = rcvFileLineList[blIndex + 9].Trim();
                    ediImi.ConsigneeCode = rcvFileLineList[blIndex + 17].Trim();
                    ediImi.ConsigneeName = rcvFileLineList[blIndex + 18].Trim();
                    ediImi.ConsigneeAddress = rcvFileLineList[blIndex + 19].Trim();
                    ediImi.NotifyPartyName = rcvFileLineList[blIndex + 28].Trim();
                    ediImi.NotifyPartyAddress = rcvFileLineList[blIndex + 29].Trim();
                    ediImi.NotifyParty1Name = rcvFileLineList[blIndex + 38].Trim();
                    ediImi.NotifyParty1Address = rcvFileLineList[blIndex + 39].Trim();
                    ediImi.CommodityNmEng = rcvFileLineList[blIndex + 47].Trim();
                    ediImi.CommodityNmJp = rcvFileLineList[blIndex + 47].Trim();
                    ediImi.HSCode = rcvFileLineList[blIndex + 48].Trim();
                    ediImi.MarkingNumber = rcvFileLineList[blIndex + 49].Trim();

                    // ✅ FIXED: Validate before parsing (prevents "Input string is not in a correct format")
                    if (int.TryParse(rcvFileLineList[blIndex + 50]?.Trim(), out int quantity))
                        ediImi.Quantity = quantity;

                    ediImi.PackageUnitCode = rcvFileLineList[blIndex + 51].Trim();

                    if (decimal.TryParse(rcvFileLineList[blIndex + 52]?.Trim(), out decimal grossWeight))
                        ediImi.GrossWeight = grossWeight;

                    ediImi.GrossWeightUnitCode = rcvFileLineList[blIndex + 53].Trim();

                    if (decimal.TryParse(rcvFileLineList[blIndex + 54]?.Trim(), out decimal cargoWeight))
                        ediImi.CargoWeight = cargoWeight;

                    ediImi.CargoWeightUnitCode = rcvFileLineList[blIndex + 55].Trim();

                    if (decimal.TryParse(rcvFileLineList[blIndex + 56]?.Trim(), out decimal measurement))
                        ediImi.Measurement = measurement;

                    ediImi.MeasurementUnitCode = rcvFileLineList[blIndex + 57].Trim();
                    ediImi.SpecialCargoCode = rcvFileLineList[blIndex + 59].Trim();
                    ediImi.TempDsFlg = rcvFileLineList[blIndex + 65].Trim();
                    ediImi.TempDsReasonCd = rcvFileLineList[blIndex + 66].Trim();
                    ediImi.TempDsTo = rcvFileLineList[blIndex + 67].Trim();
                    ediImi.TransportFrom = rcvFileLineList[blIndex + 68].Trim();
                    ediImi.TransportTo = rcvFileLineList[blIndex + 69].Trim();
                    ediImi.TransportCd = rcvFileLineList[blIndex + 70].Trim();
                    ediImi.DeliveryPlaceCode = rcvFileLineList[blIndex + 71].Trim();
                    ediImi.DeliveryPlaceName = rcvFileLineList[blIndex + 72].Trim();
                    ediImi.BlortherLawCD_1 = rcvFileLineList[blIndex + 73].Trim();
                    ediImi.BlortherLawCD_2 = rcvFileLineList[blIndex + 74].Trim();
                    ediImi.BlortherLawCD_3 = rcvFileLineList[blIndex + 75].Trim();
                    ediImi.BlortherLawCD_4 = rcvFileLineList[blIndex + 76].Trim();
                    ediImi.BlortherLawCD_5 = rcvFileLineList[blIndex + 77].Trim();
                    ediImi.Article = rcvFileLineList[blIndex + 78].Trim();
                    ediImi.Containers = new List<EdiImiContainer>();

                    // Move to the container section
                    int containerStartIndex = blIndex + 79;
                    while (containerStartIndex < rcvFileLineList.Length)
                    {
                        if (string.IsNullOrWhiteSpace(rcvFileLineList[containerStartIndex]) || rcvFileLineList[containerStartIndex] == "/EOF")
                            break;

                        var container = new EdiImiContainer
                        {
                            ContainerNo = rcvFileLineList[containerStartIndex].Trim(),
                            Seal1 = rcvFileLineList[containerStartIndex + 1].Trim(),
                            Seal2 = rcvFileLineList[containerStartIndex + 2].Trim(),
                            Seal3 = rcvFileLineList[containerStartIndex + 3].Trim(),
                            Seal4 = rcvFileLineList[containerStartIndex + 4].Trim(),
                            Seal5 = rcvFileLineList[containerStartIndex + 5].Trim(),
                            Seal6 = rcvFileLineList[containerStartIndex + 6].Trim(),
                            FreightFormCd = rcvFileLineList[containerStartIndex + 7].Trim(),
                            ContainerSizeHeight = rcvFileLineList[containerStartIndex + 8].Trim(),
                            ContainerType = rcvFileLineList[containerStartIndex + 9].Trim(),
                            DsServiceCd = rcvFileLineList[containerStartIndex + 10].Trim(),
                            ContainerOwnerShipCd = rcvFileLineList[containerStartIndex + 11].Trim(),
                            VanningForm = rcvFileLineList[containerStartIndex + 12].Trim(),
                            ContainerApplicableTreatyCd = rcvFileLineList[containerStartIndex + 13].Trim(),
                        };

                        ediImi.Containers.Add(container);
                        containerStartIndex += 15;
                    }
                    ediImiList.Add(ediImi);
                    blIndex += 3079;
                }

                ediImiData.lstEdiImiModels = ediImiList;
                return ediImiData;
            }
            catch
            {
                ediImiData.IsValid = false;
                return ediImiData;
            }
        }
    }
}
