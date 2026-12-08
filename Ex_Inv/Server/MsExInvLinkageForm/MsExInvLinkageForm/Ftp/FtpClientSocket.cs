using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    /// <summary>
    /// FTPクライアントSocket
    /// </summary>
    public class FtpClientSocket
    {

        //イベント宣言
        public delegate void ReplyEventHandlerEventHandler(object sender, ReplyEventArgs e);
        public event ReplyEventHandlerEventHandler ReplyEventHandler;

        #region -- Private Fields --
        private string _FtpServer = "";
        private int _Port = 0;
        private string _UserID = "";
        private string _UserPsswd = "";
        private Socket _ClientSocket;

        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILog _log = Log.Instance(Log.LogType.Ftp);
        #endregion

        #region -- Property --
        public string FtpServer
        {
            get
            {
                return _FtpServer;
            }
            set
            {
                _FtpServer = value;
            }
        }

        public string UserID
        {
            get
            {
                return _UserID;
            }
            set
            {
                _UserID = value;
            }
        }

        public string Password
        {
            get
            {
                return _UserPsswd;
            }
            set
            {
                _UserPsswd = value;
            }
        }
        #endregion

        #region -- Constructor --
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FtpClientSocket(string server, string user, string pass)
        {

            _FtpServer = server;
            _UserID = user;
            _UserPsswd = pass;

            _Port = 21;
        }
        #endregion

        #region -- イベント呼出し --
        /// <summary>
        /// 応答メッセージ送信
        /// </summary>
        protected virtual void OnReply(ReplyEventArgs e)
        {
            try
            {
                if (e != null)
                {
                    _log.Info($"FTP Reply Command:{e.Reply.cmd} Code:{e.Reply.code} Message:{e.Reply.msg}");
                }

                ReplyEventHandler?.Invoke(this, e);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        #endregion

        #region ▼ FTP処理
        /// <summary>
        /// FTP切断
        /// </summary>
        public void Disconnect()
        {
            try
            {
                if ((_ClientSocket != null))
                {

                    var reply = ExecCmd("QUIT" + Environment.NewLine);
                    _ClientSocket.Shutdown(SocketShutdown.Both);
                    _ClientSocket.Close();
                    _ClientSocket = null;
                }

            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;
            }
        }

        /// <summary>
        /// FTP接続
        /// </summary>
        public bool Connect()
        {
            try
            {
                if ((FtpServer.Length == 0 || UserID.Length == 0 || Password.Length == 0))
                {
                    return false;
                }

                IPAddress ipAddr = null;
                if (!IPAddress.TryParse(FtpServer, out ipAddr))
                {
                    return false;
                }
                var ipServer = new IPEndPoint(ipAddr, _Port);
                var reply = new CommandReply();

                //ソケット生成
                _ClientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                _log.Info("FTP Connect");

                //指定のホストの指定のポートに接続
                _ClientSocket.Connect(ipServer);

                byte[] recvData = new byte[256];
                recvData.Initialize();
                _ClientSocket.ReceiveTimeout = 5000;
                _ClientSocket.Receive(recvData);
                var responseData = Encoding.ASCII.GetString(recvData);

                //独自に設定
                reply.cmd = "CONNECT";
                reply.code = responseData.Substring(0, 3);
                reply.msg = responseData.Substring(4, responseData.IndexOf(Environment.NewLine) - 4);
                OnReply(new ReplyEventArgs(reply));

                //user command
                reply = ExecCmd("USER " + UserID + Environment.NewLine);

                //passed Command
                reply = ExecCmd("PASS " + Password + Environment.NewLine);

                return true;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;
            }
        }

        /// <summary>
        /// FTPフォルダを移動
        /// </summary>
        public void ChangeDirectory(string fileFolderPath)
        {
            try
            {
                if ((fileFolderPath.Length == 0))
                {
                    //ルートフォルダなので不要
                    return;
                }

                CommandReply reply = null;

                //気休めだけれどほんのちょっと待つ
                System.Threading.Thread.Sleep(100);

                //FTPフォルダを移動
                reply = ExecCmd("CWD " + fileFolderPath + Environment.NewLine);

                //FTPフォルダを移動直後、パッシブ（PASV）モードの開始をした時に
                //IPアドレスが正常に取得できないケースがあるので、ここでちょっとだけ待つ

                //何もしない。サーバの稼動を確認するために実行される。常に正常終了する
                reply = ExecCmd("NOOP" + Environment.NewLine);

                //最大10回まで試行する
                for (int i = 0; i < 10; i++)
                {
                    //FTPサーバリターンコードを確認
                    if (reply.code == "200")
                    {
                        //200:コマンドOK
                        break;
                    }

                    //NOOP コマンド再送
                    reply = ExecCmd("NOOP" + Environment.NewLine);

                    //0.5秒待機
                    _log.Info("0.5秒待機します。");
                    System.Threading.Thread.Sleep(500);
                }

            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;
            }
        }

        /// <summary>
        /// FTPファイル削除
        /// </summary>
        public void RemoveFile(string file)
        {
            try
            {
                //ファイルの削除
                ExecCmd("DELE " + file + Environment.NewLine);

            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;
            }
        }

        /// <summary>
        /// FTPファイルダウンロード
        /// </summary>
        public void Download(string serverFile, string clientFile)
        {

            Socket dataSocket = null;
            CommandReply reply = null;
            FileStream fs = null;

            byte[] recv = new byte[5000];
            int size = 0;
            try
            {
                dataSocket = getDataSocket();

                reply = ExecCmd("TYPE A" + Environment.NewLine); //アスキーモード
                reply = ExecCmd("RETR " + serverFile + Environment.NewLine);

                if (reply.code == "550")
                {   //Access Denied.
                    throw new Exception(string.Format("Ftp Download Error [Command:{0} Code:{1} Message:{2}]", reply.cmd, reply.code, reply.msg));
                }

                fs = new FileStream(clientFile, FileMode.Create);
                _log.Info("FTPファイル取得 FileStream処理開始");
                while (true)
                {
                    recv.Initialize();
                    dataSocket.ReceiveTimeout = 5000;  //5秒でタイムアウト
                    size = dataSocket.Receive(recv, recv.Length, SocketFlags.None);
                    if (size == 0)
                    {
                        break;
                    }
                    fs.Write(recv, 0, size);
                }
                _log.Info("FTPファイル取得 FileStream処理終了");
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;

            }
            finally
            {
                fs.Close();
                if (dataSocket != null)
                {

                    dataSocket.Shutdown(SocketShutdown.Both);
                    dataSocket.Close();
                    dataSocket = null;
                }
                //データコネクション切断後、２度目のレスポンスを受け取る(226 Transfer Complete)
                CommandReply();
            }
        }

        /// <summary>
        /// FTPファイルアップロード
        /// </summary>
        public void Upload(string serverFile, string clientFile)
        {
            Socket dataSocket = null;
            CommandReply reply = null;
            FileStream fs = null;

            byte[] send = new byte[5000];
            int size = 0;
            int readBytes = 0;

            try
            {
                dataSocket = getDataSocket();

                reply = ExecCmd("TYPE A" + Environment.NewLine);
                reply = ExecCmd("STOR " + serverFile + Environment.NewLine);

                fs = new FileStream(clientFile, FileMode.Open);

                _log.Info("FTPファイル送信 FileStream処理開始");
                while (true)
                {
                    readBytes = fs.Read(send, 0, 5000);
                    if (readBytes == 0)
                    {
                        break;
                    }
                    dataSocket.SendTimeout = 5000;  //5秒でタイムアウト
                    size = dataSocket.Send(send, readBytes, SocketFlags.None);
                }
                _log.Info("FTPファイル送信 FileStream処理終了");

            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;

            }
            finally
            {
                fs.Close();
                if ((dataSocket != null))
                {
                    dataSocket.Shutdown(SocketShutdown.Both);
                    dataSocket.Close();
                    dataSocket = null;
                }
                //データコネクション切断後、２度目のレスポンスを受け取る(226 Transfer Complete)
                //これやらないと次にコマンドを送ったときに「226 Transfer Complete」が返ってきてしまう
                CommandReply();
            }

        }

        public List<FtpServerFile> GetListAllInformation(string curDir)
        {
            var fileList = new List<FtpServerFile>();
            string[] tmp;
            string outputData;
            var ff = new FtpServerFile();

            ExecDataCmd("LIST " + curDir + Environment.NewLine, out outputData);

            _log.Info(string.Format("FTP LIST取得結果:[{0}]", outputData));

            tmp = outputData.Split(Environment.NewLine.ToCharArray());

            for (int i = 0; i < tmp.Length; i++)
            {
                FtpServerFile tmpFile = ParseList(tmp[i]);

                if (tmpFile != null)
                {
                    fileList.Add(tmpFile);
                }
            }

            return fileList;
        }

        public List<FtpServerFile> GetList(string fileName)
        {
            var fileList = new List<FtpServerFile>();
            string[] tmp;
            string outputData;
            var ff = new FtpServerFile();

            //FTPサーバソフト次第でNLSTコマンドにフィルタ条件をオプションとして与えられない場合があるので
            //とりあえず全ファイルを取得する
            ExecDataCmd("NLST" + Environment.NewLine, out outputData);

            _log.Info(string.Format("FTP LIST取得結果:[{0}]", outputData));
            outputData = outputData.Replace("./", "");
            _log.Info(string.Format("FTP LIST取得結果（パス文字列削除後）:[{0}]", outputData));

            tmp = outputData.Split(Environment.NewLine.ToCharArray());

            for (int i = 0; i < tmp.Length; i++)
            {
                if (tmp[i] != null && tmp[i].Trim().Length > 0)
                {
                    //全ファイルを取得しているので、条件に一致しないファイルを省く
                    if (!tmp[i].ToUpper().IsMatchRegexWithWildcard(fileName.ToUpper())) { continue; }
                    fileList.Add(new FtpServerFile(tmp[i]));
                }
            }

            return fileList;
        }

        private FtpServerFile ParseList(string file)
        {
            var serverFile = new FtpServerFile();
            var data = file.Split(" ".ToCharArray());
            string[] newField;
            var newData = new StringBuilder();

            //余分なスペースを削除
            try
            {
                foreach (var s in data)
                {
                    if (s.Trim().Length != 0)
                    {
                        newData.Append(s);
                        newData.Append(" ");
                    }
                }
            }
            catch
            {
                serverFile = null;
                return serverFile;
            }
            //type,links,owner,group,size(byte),createdate(month),createdate(day),createdate(time),filename
            try
            {
                newField = newData.ToString().Trim().Split(" ".ToCharArray());
                if (newField.Count() >= 1 && newField[0].Count() >= 1)
                {
                    serverFile.IsDirectory = newField[0][0] == 'd' ? true : false;
                }
                else
                {
                    return null;
                }
                if (newField.Count() >= 5)
                {
                    serverFile.FileSize = newField[4];
                }
                else
                {
                    return null;
                }
                if (newField.Count() >= 6)
                {
                    serverFile.LastUpdateDate = newField[5];
                }
                else
                {
                    return null;
                }
                if (newField.Count() >= 7)
                {
                    serverFile.LastUpdateDate += " " + newField[6];
                }
                else
                {
                    return null;
                }
                if (newField.Count() >= 8)
                {
                    serverFile.LastUpdateDate += " " + newField[7];
                }
                else
                {
                    return null;
                }
                if (newField.Count() >= 9)
                {
                    serverFile.FileName = newField[8];
                }
                else
                {
                    return null;
                }

                serverFile.FullPath = "/" + serverFile.FileName;
            }
            catch
            {
                serverFile = null;
            }

            return serverFile;
        }

        /// <summary>
        /// データ送信用Socket生成
        /// </summary>
        private Socket getDataSocket()
        {
            Socket dataSocket = null;
            string ipAddr;
            var port = 0;
            CommandReply reply = null;

            ////PORT コマンド アクティブモード(PORT:20)
            //ipAddr = "192.168.11.201";
            //port = 20;
            //reply = ExecCmd($"PORT {port}" + Environment.NewLine);

            //PASV コマンド パッシブ（PASV）モード
            reply = ExecCmd("PASV" + Environment.NewLine);

            //ホスト＆ポートを編集
            ipAddr = reply.msg;
            ipAddr = ipAddr.Remove(0, ipAddr.IndexOf("(") + 1);
            ipAddr = ipAddr.Substring(0, ipAddr.IndexOf(")"));
            var address = ipAddr.Split(char.Parse(","));
            ipAddr = address[0] + "." + address[1] + "." + address[2] + "." + address[3];
            port = int.Parse(address[4]) * 256 + int.Parse(address[5]);

            //データソケット作成
            dataSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            dataSocket.Connect(new IPEndPoint(IPAddress.Parse(ipAddr), port));

            return dataSocket;
        }

        /// <summary>
        /// コマンド実行処理（要求送信、応答受信）
        /// </summary>
        private int ExecDataCmd(string cmd, out string outputData)
        {
            Socket dataSocket = null;
            CommandReply reply = null;

            try
            {
                //データ転送用のコネクションを取得
                dataSocket = getDataSocket();

                //引数で指定されたコマンド
                reply = ExecCmd(cmd);

                //データ転送
                byte[] recvData = new byte[1024];
                var sb = new StringBuilder();
                var recvSize = 0;

                while (true)
                {
                    recvData.Initialize();
                    dataSocket.ReceiveTimeout = 5000;
                    recvSize = dataSocket.Receive(recvData, 1024, SocketFlags.None);
                    sb.Append(System.Text.Encoding.ASCII.GetString(recvData, 0, recvSize));
                    if (recvSize == 0)
                    {
                        break;
                    }
                }
                outputData = sb.ToString();

            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw ex;

            }
            finally
            {
                if (dataSocket != null)
                {
                    dataSocket.Shutdown(SocketShutdown.Both);
                    dataSocket.Close();
                    dataSocket = null;
                }
                //データコネクション切断後、２度目のレスポンスを受け取る(226 Transfer Complete)
                CommandReply();
            }

            return 1;
        }

        /// <summary>
        /// 応答メッセージ受信
        /// </summary>
        private void CommandReply()
        {
            var tmp = string.Empty;
            byte[] recvData = new byte[1024];
            var recvSize = 0;
            var reply = new CommandReply();

            while (true)
            {
                recvData.Initialize();
                _ClientSocket.ReceiveTimeout = 5000;
                recvSize = _ClientSocket.Receive(recvData);
                tmp = Encoding.ASCII.GetString(recvData, 0, recvSize);

                if (_ClientSocket.Available == 0)
                {
                    break;
                }
            }

            if (tmp.Length != 0)
            {
                reply.code = tmp.Substring(0, 3);
                reply.msg = tmp.Substring(4).Trim();
                OnReply(new ReplyEventArgs(reply));
            }
        }

        /// <summary>
        /// 要求メッセージ送信
        /// </summary>
        private CommandReply ExecCmd(string cmd)
        {
            byte[] sendData = new byte[512];
            byte[] recvData = new byte[1024];
            var recvSize = 0;
            var reply = new CommandReply();
            var cmdData = string.Empty;

            _log.Info("FTP Command[" + cmd + "]");

            //コマンド送信
            sendData.Initialize();
            sendData = Encoding.ASCII.GetBytes(cmd);
            _ClientSocket.SendTimeout = 5000;
            if (_ClientSocket.Send(sendData) != sendData.Length)
            {
                return null;
            }

            //データ受信
            recvData.Initialize();
            while (true)
            {
                _ClientSocket.ReceiveTimeout = 5000;
                recvSize = _ClientSocket.Receive(recvData);
                cmdData += Encoding.ASCII.GetString(recvData, 0, recvSize);
                if (_ClientSocket.Available == 0)
                {
                    break;
                }
            }

            cmd = cmd.Replace("\r", "");
            cmd = cmd.Replace("\n", "");
            cmd = cmd.Replace(Environment.NewLine, "");
            reply.cmd = cmd;
            reply.code = cmdData.Substring(0, 3);
            reply.msg = cmdData.Substring(4, cmdData.IndexOf(Environment.NewLine) - 4);
            OnReply(new ReplyEventArgs(reply));

            return reply;

        }
        #endregion


    }

    /// <summary>
    /// 応答メッセージクラス
    /// </summary>
    public class CommandReply
    {
        public string cmd = "";
        public string code = "";
        public string msg = "";

        public override string ToString()
        {
            return $"{cmd} [{code}]{msg}";
        }

    }

    /// <summary>
    /// 応答メッセージイベント用パラメータクラス
    /// </summary>
    public class ReplyEventArgs : EventArgs
    {
        public CommandReply Reply { get; } = null;

        public ReplyEventArgs(CommandReply reply)
        {
            Reply = reply;
        }
    }

    /// <summary>
    /// FTPファイル情報クラス
    /// </summary>
    public class FtpServerFile
    {
        public string FileName = "";
        public string FileSize = "";  //byte
        public bool IsDirectory;
        public string LastUpdateDate = "";
        public string FullPath = "";

        public FtpServerFile()
        {
            IsDirectory = false;
        }

        public FtpServerFile(string fileName)
        {
            this.FileName = fileName;
            IsDirectory = false;
        }

        public override string ToString()
        {
            if (IsDirectory)
            {
                return $"Directory:{FileName}";
            }
            return $"File:{FileName}";
        }

    }

}
