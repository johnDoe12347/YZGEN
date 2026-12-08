

/// <summary>
/// EYM4_本船揚積実績抽出
/// </summary>
static class EYM4
    {

         /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="CmdArgs"></param>
        /// <remarks></remarks>
        /// 
        public static void Main(string[] CmdArgs)
        {
        SendProcEYM4 sendProc = new SendProcEYM4();

       
        sendProc.Main(CmdArgs);

        }
    }
