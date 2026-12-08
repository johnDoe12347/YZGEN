namespace MS_WEB.Pages.MS025
{
    internal record CSVPortscheduleList(
        string DownloadDate,
        string Period,
        string Status,
        string OperatorCd,
        string VesselCd,
        string CallSign,
        string ImpVoyageNo,
        string ExpVoyageNo,
        string Eta,
        string BerthCd,
        string Etd,
        string Imp40e,
        string Imp40f,
        string Imp20e,
        string Imp20f,
        string Exp40e,
        string Exp40f,
        string Exp20e,
        string Exp20f,
        string Total,
        string Remarks)
    {
        internal static CSVPortscheduleList GenerateHeader =>
            new(DownloadDate: "出力日",
                Period: "期間",
                Status: "ステータス",
                OperatorCd: "港運業者",
                VesselCd: "本船",
                CallSign: "CallSign",
                ImpVoyageNo: "輸入VOY",
                ExpVoyageNo: "輸出VOY",
                Eta: "ETA",
                BerthCd: "バース",
                Etd: "ETD",
                Imp40e: "陸場-40E",
                Imp40f: "陸場-40F",
                Imp20e: "陸場-20E",
                Imp20f: "陸場-20F",
                Exp40e: "船積-40E",
                Exp40f: "船積-40F",
                Exp20e: "船積-20E",
                Exp20f: "船積-20F",
                Total: "G-TTL",
                Remarks: "Remarks");
    }
}
