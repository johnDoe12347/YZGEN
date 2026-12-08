namespace MS_WEB.Pages.N4091
{
    public interface IN4091EdiFileReader
    {
        public bool ReadEdiFileFromFolder(List<TextFileData> lstFiles, ref ErrorFileModel errorFileModel, ref List<EdiMfrModel> lstEdiMfrModels, string selectedImpVoyageNo, string callSign);
        public bool ReadEdiFileFromFolderForImi(List<TextFileData> lstFiles, ref ErrorFileModel errorFileModel, ref List<EdiImiDataModel> lstEdiImiDataModel, string selectedImpVoyageNo, string callSign);

    }

}
