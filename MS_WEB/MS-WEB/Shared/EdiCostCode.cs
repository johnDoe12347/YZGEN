namespace MS_WEB.Shared
{
    public class EdiCostCode
    {
        public static IReadOnlyList<string> _terminalChargeImportCodes = new List<string>()
        { 
            "V2A00301",
            "V2A00302",
            "V2A00401",
            "V2A00402"
        };

        public static IReadOnlyList<string> _terminalChargeExportCodes = new List<string>()
        {
            "V2A00101",
            "V2A00102",
            "V2A00201",
            "V2A00202"
        };

        public static readonly string _pti = "V2DA0602";

        public static readonly string _preCool = "V2DA0603";

        public static readonly string _stowage = "V2BA0701";

        public static readonly string _refMonitoring = "V2BA0601";

        public static readonly string _truckFull= "V3A003";

        public static readonly string _truckEmpty = "V3A004";
    }
}
