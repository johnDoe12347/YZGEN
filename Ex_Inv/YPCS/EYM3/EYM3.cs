
/// <summary>
/// ゲート搬出入実績_データ抽出(三井倉庫用)
/// </summary>
/// <remarks>

/// 2020/01/22 新規作成

/// </remarks>
/// 

    static class EYM3
    {

         /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="CmdArgs"></param>
        /// <remarks></remarks>
        /// 
        public static void Main(string[] CmdArgs)
        {
        SendProcEYM3 sendProc = new SendProcEYM3();

        // ゲート搬出入実績_データ抽出
        sendProc.Main(CmdArgs);

        }
    }
