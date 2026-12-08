namespace MS_WEB.Pages.N4091
{
    public class EdiImiDataModel
    {
        public bool IsValid { get; set; }
        public bool IsImi { get; set; }
        public string FileName { get; set; }       
        public List<EdiImiModel> lstEdiImiModels { get; set; }
        
    }
}
