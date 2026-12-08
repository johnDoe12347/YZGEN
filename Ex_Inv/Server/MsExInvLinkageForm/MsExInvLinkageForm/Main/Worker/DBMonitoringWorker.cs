using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MsExInvLinkageForm;

namespace MsExInvLinkage
{
    internal class DBMonitoringWorker : WorkerBase
    {
        #region -- Private Enum --
        private int _wiperFlag = -1;
        private int _ledLightFlag = -1;
        #endregion

        #region -- Const --
        #endregion

        #region -- Event & Delegate --
        #endregion

        #region -- Private Fields --
        /// <summary>
        /// スレッド同期用オブジェクト
        /// </summary>
        private readonly object _waitObj = new object();

        private DbAccess _dba = null;
        #endregion

        #region -- Constructor --

        /// <summary> 
        /// コンストラクタ
        /// </summary>
        internal DBMonitoringWorker() : base()
        {
            MyName = "DBMonitoringWorker";
        }
        #endregion

        #region -- Class Events --

        #endregion

        #region -- Control Events --

        #endregion

        #region -- Properties --

        #endregion

        #region -- Methods --

        #region 作業スレッド

        /// <summary>
        /// 作業スレッド
        /// </summary>
        protected override sealed void WorkerThreadProc()
        {

            _log.Info(string.Format(LogMsg.WkStart, MyName));

            while (RunFlg)
            {
                _dba = new DbAccess();

                //実績送信
                try
                {
                    _dba.DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);

                    //本船マスタ
                    var vesselList = new List<MsmVessel>();
                    if (!_dba.GetVessels(vesselList))
                    {
                        vesselList.Clear();
                    }

                    //船社マスタ
                    var shippingList = new List<MsmShippingLine>();
                    if (!_dba.GetShippingLines(shippingList))
                    {
                        shippingList.Clear();
                    }

                    //サイズタイプ変換マスタ
                    var isoSzTpList = new List<MsmCommonChange>();
                    if (!_dba.GetIsoSzTpList(isoSzTpList))
                    {
                        isoSzTpList.Clear();
                    }

                    //港マスタ
                    var portList = new List<MsmPort>();
                    if (!_dba.GetPortList(portList))
                    {
                        portList.Clear();
                    }

                    var works = new YotWorkResultList();
                    //手動送信待ちの実績確認
                    if (!_dba.GetWorkResultsIsSendRequest(works))
                    {
                        works.Clear();
                    }
                    //todo: 自動送信
                    //自動送信設定の船社取得
                    //前回の処理時間と今回の処理時間で処理間隔を跨いだか
                    //自動送信待ちの実績確認
                    //重複は省く
                    works.RemoveAll(x => !x.ContainerInfoId.HasValue);

                    var sendWorks = new SendWorkResultList();

                    foreach (var work in works)
                    {
                        var cntrInfo = new MstContainer();
                        if (!_dba.GetContainerInfo(cntrInfo, work.ContainerInfoId.Value))
                        {
                            continue;
                        }

                        var portschedule = new MstPortschedule();
                        if (cntrInfo.PortScheduleId.HasValue &&
                            cntrInfo.PortScheduleId.Value > 0 &&
                            !_dba.GetPortSchedule(portschedule, cntrInfo.PortScheduleId.Value))
                        {
                            portschedule = new MstPortschedule();
                        }

                        var container = new MsmContainer();
                        if (!string.IsNullOrWhiteSpace(cntrInfo.ContainerNo) &&
                          !_dba.GetContainer(container, cntrInfo.ContainerNo))
                        {
                            container = new MsmContainer();
                        }


                        var permission = new MstPermission();
                        if (cntrInfo.ContainerInfoId > 0 &&
                          !_dba.GetPermission(permission, cntrInfo.ContainerInfoId))
                        {
                            permission = new MstPermission();
                        }

                        var bl = new MstBl();
                        if (cntrInfo.BlId.HasValue &&
                            cntrInfo.BlId.Value > 0 &&
                            !_dba.GetBl(bl, cntrInfo.BlId.Value))
                        {
                            bl = new MstBl();
                        }

                        var booking = new MstBooking();
                        if (cntrInfo.BookingId.HasValue &&
                            cntrInfo.BookingId.Value > 0 &&
                            !_dba.GetBooking(booking, cntrInfo.BookingId.Value))
                        {
                            booking = new MstBooking();
                        }

                        var vessel = vesselList.Find(x => x.VesselCd == cntrInfo?.VesselCd);
                        var shipping = shippingList.Find(x => x.ShippingCd == cntrInfo?.ShippingCd);
                        sendWorks.Add(new SendWorkResult(work, cntrInfo, portschedule, bl, booking, vessel, shipping, permission, container));
                    }

                    foreach (var shippingCd in sendWorks.Select(x => x.ContainerInfo.ShippingCd).Distinct())
                    {
                        var mstNaccs = new List<MstNacc>();

                        //港コード変換マスタ
                        var chgPortList = new List<MsmCommonChange>();
                        if (!_dba.GetChangePortList(chgPortList, shippingCd))
                        {
                            chgPortList.Clear();
                        }

                        var shippingTerminalCdList = new List<MsmOperatorYard>();
                        if (!_dba.GetTerminalCdList(shippingTerminalCdList))
                        {
                            shippingTerminalCdList.Clear();
                        }

                        var sendShippingWorks = sendWorks.Where(x => x.ContainerInfo.ShippingCd == shippingCd).ToList();

                        var logic = new OutputWorkResultFile();

                        //ゲート実績出力
                        var sendTargetWorks = sendShippingWorks.Where(x => OperationCode.IsGateWork(x.WorkResult.OperationCd)).ToList();
                        if (sendTargetWorks.Count > 0)
                        {
                            logic.OutputGateWorkResultFile(sendTargetWorks, shippingCd, mstNaccs, isoSzTpList, chgPortList, portList);
                            SendEndWorkResults(sendTargetWorks, shippingCd, mstNaccs);
                        }

                        //本船実績出力
                        sendTargetWorks = sendShippingWorks.Where(x => OperationCode.IsVesselWork(x.WorkResult.OperationCd))
                            .OrderBy(x => x.ContainerInfo.PortScheduleId)
                            .ThenBy(x => OperationCode.IsInWork(x.WorkResult.OperationCd))
                            .ThenBy(x => x.ContainerInfo.ContainerNo).ToList();
                        if (sendTargetWorks.Count > 0)
                        {
                            logic.OutpuVesselWorkResultFile(sendTargetWorks, shippingCd, mstNaccs, isoSzTpList, chgPortList, portList, shippingTerminalCdList);
                            SendEndWorkResults(sendTargetWorks, shippingCd, mstNaccs);
                        }
                    }

                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
                finally
                {
                    _dba.DbClose();
                }

                //エラーメール送信
                try
                { //別のtry-catchで作成する（実績送信でシステムエラーが起きてもメール送信は止めたくない）
                    _dba.DbOpen(_config.DbHost, _config.DbName, _config.DbUser, _config.DbPass);


                    var errorMsgList = new List<MstNacc>();
                    //送信待ちのエラー確認
                    if (!_dba.GetNaccsListSendErrorFlag(errorMsgList))
                    {
                        errorMsgList.Clear();
                    }

                    foreach (var errorMsg in errorMsgList)
                    {
                        //サーバ側の事情次第でメール送信失敗する可能性あり
                        //何度も再送信するとキックされるかもしれないので一回のみにする
                        //真っ先に送信フラグを潰す
                        _dba.UpdateNaccsSendErrorFlag(errorMsg);

                        //メール送信
                        SendErrorMail(errorMsg);
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
                finally
                {
                    _dba.DbClose();
                }
                //スリープ
                Thread.Sleep(_config.IntervalFileWatch.ToInt());
            }
        }

        private void SendEndWorkResults(List<SendWorkResult> workResults, string shippingCd, List<MstNacc> mstNaccs)
        {
            foreach (var work in workResults)
            {
                if (!_dba.UpdateWorkResultSendEnd(work.WorkResult))
                {
                    continue;
                }
            }
            foreach (var mstNacc in mstNaccs)
            {
                if (!_dba.InsertMstNacc(mstNacc))
                {
                    _log.Info("外部連携テーブルへの登録に失敗");
                }
            }
        }

        private void SendErrorMail(MstNacc errorMsg)
        {
            if (string.IsNullOrWhiteSpace(_config.MailSendSvr)
                || string.IsNullOrWhiteSpace(_config.MailSendUser)
                || string.IsNullOrWhiteSpace(_config.MailSendPort)) return;

            //メール送信先を取得
            var mailingList = new List<MsmNotificationSetting>();
            if (_dba.GetNotificationSettings(mailingList, "RC2", errorMsg.FileType, errorMsg.ShippingCd))
            {
                //メール送信機能
                foreach (var item in mailingList)
                {
                    SendMail(_config.MailSendSvr, _config.MailSendUser, _config.MailSendPass, _config.MailSendSsl, _config.MailSendPort,
                        item, "", "", "", "【外部インベントリシステム】取り込みエラー通知", errorMsg);

                }
            }

            //errorMsg.SendErrorFlag = 0;
            //_dba.UpdateNaccsSendErrorFinish(errorMsg);
        }

        /// <summary>
        /// メール送信
        /// </summary>
        private void SendMail(string mailSendSvr, string mailSendUser, string mailSendPass, string mailSendSsl, string mailSendPort,
            MsmNotificationSetting toItem, string ccAddr, string bccAddr, string repAddr, string mailTitle, MstNacc errorMsg)
        {
            try
            {
                //todo: メール送信は今は自分宛てにのみ送信する
                toItem.SendingAddress = "echizen@excer.co.jp";
                var sb = new StringBuilder();
                sb.AppendLine($"{toItem.SendingMessage}  ");
                sb.AppendLine($"[{toItem.TerminalCd}][{errorMsg.NaccsFolder}][{errorMsg.ShippingCd}]  ");
                sb.AppendLine($"{errorMsg.Message}  ");
                var mailBody = sb.ToString();

                SendMail_byMailKit(mailSendSvr, mailSendUser, mailSendPass, mailSendSsl, mailSendPort,
                    toItem.SendingAddress, ccAddr, bccAddr, repAddr, mailTitle, mailBody);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }


        /// <summary>
        /// メール送信(MailKit使用版)
        /// </summary>
        private void SendMail_byMailKit(string mailSendSvr, string mailSendUser, string mailSendPass, string mailSendSsl, string mailSendPort,
            string toAddr, string ccAddr, string bccAddr, string repAddr, string mailTitle, string mailBody)
        {
            //MailKitを使用してメール送信する
            //SMTPSが System.Net.Mail でサポートされていないため、MailKitを使うか
            //またはクライアントとサーバーとのハンドシェイクも含めて自前で実装する必要がある
            //ソースを落としてきた直後はビルドエラーになるので、ソリューションの「Nugetパッケージを復元」を実施すること

            using (var smtp = new MailKit.Net.Smtp.SmtpClient())
            {
                //第3引数のオプションでTLS(SSL)を使うかどうか指定する
                if (mailSendSsl == "1")
                {
                    _log.Info($"TYPE1 [証明書の失効チェックを無視]");
                    //証明書の失効チェックを無視
                    smtp.CheckCertificateRevocation = false;
                    //logInfo($"TYPE2 [証明書検証用コールバックを設定]");
                    ////証明書検証用コールバックを設定
                    //smtp.ServerCertificateValidationCallback +=
                    //    (sender, cert, chain, sslPolicyErrors) => true;

                    _log.Info($"Connect(ssl) Bef [{mailSendSvr}][{mailSendPort}]");
                    //smtp.Connect(mailSendSvr, mailSendPort.ToInt(), MailKit.Security.SecureSocketOptions.SslOnConnect);
                    smtp.Connect(mailSendSvr, mailSendPort.ToInt(), MailKit.Security.SecureSocketOptions.StartTls);
                    _log.Info($"Connect(ssl) Aft");
                }
                else
                {
                    _log.Info($"Connect Bef [{mailSendSvr}][{mailSendPort}]");
                    smtp.Connect(mailSendSvr, mailSendPort.ToInt(), MailKit.Security.SecureSocketOptions.None);
                    _log.Info($"Connect(ssl)");
                }
                smtp.Authenticate(mailSendUser, mailSendPass);

                var mail = new MimeMessage();
                var builder = new BodyBuilder();

                mail.From.Add(new MailboxAddress("", mailSendUser));
                foreach (var addr in toAddr.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(addr)) { continue; }
                    mail.To.Add(new MailboxAddress("", addr.Trim()));
                }
                foreach (var addr in ccAddr.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(addr)) { continue; }
                    mail.Cc.Add(new MailboxAddress("", addr.Trim()));
                }
                foreach (var addr in bccAddr.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(addr)) { continue; }
                    mail.Bcc.Add(new MailboxAddress("", addr.Trim()));
                }
                foreach (var addr in repAddr.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(addr)) { continue; }
                    mail.ReplyTo.Add(new MailboxAddress("", addr.Trim()));
                }

                mail.Subject = mailTitle;
                builder.HtmlBody = mailBody;
                //builder.TextBody = mailBody;
                mail.Body = builder.ToMessageBody();

                smtp.Send(mail);
                smtp.Disconnect(true);
            }
        }

        /// <summary>
        /// 作業スレッド終了時のコールバックメソッド
        /// </summary>
        protected override sealed void CallBackProc()
        {
            _log.Info(string.Format(LogMsg.WkEnd, MyName));
        }


        #endregion

        #endregion
    }
}
