package cts.android.gatechecker.main;

import android.content.Context;
import android.media.MediaPlayer;
import android.os.Environment;

import cts.android.gatechecker.log.Logger;
import cts.android.gatechecker.message.ContainerCheckReq;
import cts.android.gatechecker.message.ContainerNoSearchConf;
import cts.android.gatechecker.message.GateOutWorkConf;
import cts.android.gatechecker.message.GatePlacardContainerReq;
import cts.android.gatechecker.message.GatePlacardReq;
import cts.android.gatechecker.message.HdtLoginConf;
import cts.android.gatechecker.message.HdtLoginReq;
import cts.android.gatechecker.message.HdtLogoutReq;
import cts.android.gatechecker.socket.AppId;
import cts.android.gatechecker.socket.ErrorCode;
import cts.android.gatechecker.socket.HeaderType;
import cts.android.gatechecker.socket.MessageType;
import cts.android.gatechecker.socket.ReceiveEventAdapter;
import cts.android.gatechecker.socket.ReceiveEventArgs;
import cts.android.gatechecker.socket.SocketClient;
import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.SocketResult;
import cts.android.gatechecker.socket.message.CTSVehicleStatusReq;
import cts.android.gatechecker.socket.message.ConfMessageBase;
import cts.android.gatechecker.socket.message.HeaderData;
import cts.android.gatechecker.socket.message.TerminalHeaderData;
import cts.android.gatechecker.utility.Utility;

import java.util.ArrayList;

/**
 * メインコントローラ
 */
public class MainControl {

    private static final int CMD_HDT_LOGIN = 14001;
    private static final int CMD_HDT_LOGOUT = 14002;
    private static final int CMD_HDT_VEHICLE_STATUS = 14007;
    private static final int CMD_GATE_PLACARD_SEND = 14701;
    private static final int CMD_GATE_PLACARD_CONTAINER_SEND = 14702;
    private static final int CMD_CONTAINER_CHECK_SEND = 14703;
    private static final int CMD_CPC_GWSTAT = 50002;
    private static final int CMD_CPC_HEALTH_CHECK = 50003;

    private static MainControl instance = null;
    private static Object lockObj = new Object();

    private SocketClient client = null;
    private Logger log = null;
    private ArrayList<ReceiveMessageListener> messageListener = null;
    private String terminalId = "";
    private String operatorId = "";
    private String workEndWaveFile = "";
    private String workReceiveWaveFile = "";
    private String workReloadWaveFile = "";
    private MediaPlayer mp = null;

    /**
     * コンストラクタ
     */
    private MainControl() {

        //ロガーのインスタンスを取得
        log = Logger.getInstance();

        //電文受信イベントリスナー管理用
        messageListener = new ArrayList<ReceiveMessageListener>();

        //音楽ファイルのデフォルトファイル名
        workEndWaveFile = Environment.getExternalStorageDirectory().getPath() + "/cts/infend.wav";
        workReceiveWaveFile = Environment.getExternalStorageDirectory().getPath() + "/cts/Alarm2.wav";
        workReloadWaveFile = Environment.getExternalStorageDirectory().getPath() + "/cts/ReloadAlarm.wav";

        //ソケットクライアントを作成
        client = new SocketClient(AppId.APPL_RC);    //Reefer Checker

        //ソケットクライアントの受信イベントリスナーを登録
        client.addReceiveDataListener(new ReceiveEventAdapter() {
            /**
             * 受信イベントハンドラ
             */
            @Override
            public void receiveData(ReceiveEventArgs e) {
                try {
                    dispatchReceiveData(e);
                } catch (Exception ex) {
                    log.errorLog(ex);
                }
            }

            /**
             * 切断イベントハンドラ
             */
            @Override
            public void closeSocket() {
                log.writeLog("切断検知");
            }

            /**
             * 再接続イベントハンドラ
             */
            @Override
            public void reconnectSocket() {
                //車両情報通知送信(14007)
                sendVehicleStatus(operatorId, terminalId);
            }
        });

        log.writeLog("Create Main Control");
    }

    /**
     * インスタンスを取得する
     *
     * @return
     */
    public static MainControl getInstance() {
        synchronized (lockObj) {
            if (null == instance) {
                instance = new MainControl();
            }
        }
        return instance;
    }

    /**
     * ソケットクライアントにコンテキストを設定する
     *
     * @param c
     */
    public void setContextToSocketClient(Context c) {
        client.setContext(c);
    }

    /**
     * 電文受信イベントリスナーを登録する
     *
     * @param listener
     */
    public void setOnReceiveMessageListener(ReceiveMessageListener listener) {
        if (!messageListener.contains(listener)) {
            messageListener.add(listener);
        }
    }

    /**
     * 電文受信イベントリスナーを削除する
     *
     * @param listener
     */
    public void removeOnReceiveMessageListener(ReceiveMessageListener listener) {
        if (messageListener.contains(listener)) {
            messageListener.remove(listener);
        }
    }

    /**
     * 受信電文を振り分ける
     *
     * @param e
     */
    private void dispatchReceiveData(ReceiveEventArgs e) {

        TerminalHeaderData header = (TerminalHeaderData) e.getHeaderData();
        int cmdNo = header.getCommand();

        //コマンド番号ごとに振り分ける
        switch (cmdNo) {
            case CMD_HDT_LOGIN:        // Login Message(14001)
                receiveLogin(e.getHeaderData(), e.getData());
                break;

            case CMD_HDT_LOGOUT:    // Logout Message(14002)
                receiveLogout(e.getHeaderData(), e.getData());
                break;

            case CMD_HDT_VEHICLE_STATUS:    // Vehicle Status(14007)
                receiveVehicleStatus(e.getHeaderData(), e.getData());
                break;

            case CMD_CPC_GWSTAT:    // Logout Message(50002)
                receiveGWStatusInd(e.getHeaderData(), e.getData());
                break;

            case CMD_CPC_HEALTH_CHECK:    // Logout Message(50003)
                receiveHealthCheckInd(e.getHeaderData(), e.getData());
                break;

            case CMD_GATE_PLACARD_SEND:// search Container  Message(14701)
                receiveContainerNoInd(e.getHeaderData(), e.getData());
                break;

            case CMD_GATE_PLACARD_CONTAINER_SEND://search Container  Message(14702)
                receiveGageOutWorkInd(e.getHeaderData(), e.getData());
                break;

            case CMD_CONTAINER_CHECK_SEND://CHECK Container  Message(14703)
                receiveGateOutWork(e.getHeaderData(), e.getData());
                break;

            default:    // Unknown Message
                String msg = String.format("Receive Unknown Message:%d", cmdNo);
                log.writeLog(msg);
                break;
        }
    }

    /**
     * Receive Gate out work Message(14703)
     *
     * @param headerData
     * @param data
     */
    private void receiveGateOutWork(HeaderData headerData, byte[] data) {
        ConfMessageBase conf = new ConfMessageBase(data);
        boolean isSuccess = conf.isSuccess();
        if (!isSuccess) {
            int errCode = conf.getErrorCode();
            if (ErrorCode.ERR_COMMON_TIMEOUT == errCode) {
                isSuccess = true;
            }
        }
        dispatchGateOutWork(isSuccess, conf.getErrorCode());
    }

    /**
     * Receive Login Confirm Message(14001)
     *
     * @param header
     * @param data
     */
    private void receiveLogin(HeaderData header, byte[] data) {
        HdtLoginConf conf = new HdtLoginConf(data);
        boolean isSuccess = conf.isSuccess();
        if (isSuccess) {
            //ログインフラグを立てる
            client.setIsLogin(true);
        }
        dispatchLogin(isSuccess);
    }

    /**
     * Dispatch Login Message
     *
     * @param isSucceed
     */
    private void dispatchLogin(boolean isSucceed) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveLogin(isSucceed);
        }
    }

    /**
     * Receive Logout Confirm Message(14002)
     *
     * @param header
     * @param data
     */
    private void receiveLogout(HeaderData header, byte[] data) {

        //ログインフラグを折る
        client.setIsLogin(false);

        //ソケット切断
        client.disconnect();

        ConfMessageBase conf = new ConfMessageBase(data);
        dispatchLogout(conf.isSuccess());
    }

    /**
     * Dispatch Logout
     *
     * @param isSucceed
     */
    private void dispatchLogout(boolean isSucceed) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveLogout(isSucceed);
        }
    }

    /**
     * CTS端末状態通知応答受信(14007)
     *
     * @param header
     * @param data
     */
    private void receiveVehicleStatus(HeaderData header, byte[] data) {
        ConfMessageBase conf = new ConfMessageBase(data);
        boolean isSuccess = conf.isSuccess();
        if (!isSuccess) {
            int errCode = conf.getErrorCode();
            if (ErrorCode.ERR_COMMON_TIMEOUT == errCode) {
                isSuccess = true;
            }
        }
        dispatchVehicleStatus(isSuccess);
    }

    /**
     * CTS端末状態通知応答受信イベント発行
     *
     * @param conf
     */
    private void dispatchContainerNo(ContainerNoSearchConf conf) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveContainerNoConf(conf);
        }
    }

    /**
     * gate checker on received gate out work (14703)
     *
     * @param isSucceed
     */
    private void dispatchGateOutWork(boolean isSucceed,int errorCode) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveGateOutWork(isSucceed,errorCode);
        }
    }

    /**
     * CTS端末状態通知応答受信イベント発行
     *
     * @param isSucceed
     */
    private void dispatchVehicleStatus(boolean isSucceed) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveVehicleStatus(isSucceed);
        }
    }

    /**
     * Receive Gateout work Indication Message(14702)
     *
     * @param header
     * @param data
     */
    private void receiveGageOutWorkInd(HeaderData header, byte[] data) {
        GateOutWorkConf gateOutWorkConf = new GateOutWorkConf(data);
        dispatchGateOutWorkConf(gateOutWorkConf);
    }

    /**
     * Dispatch Work Direction Indication Message
     *
     * @param gateOutWorkConf
     */
    private void dispatchGateOutWorkConf(GateOutWorkConf gateOutWorkConf) {
        @SuppressWarnings("unchecked")
        ArrayList<ReceiveMessageListener> list = (ArrayList<ReceiveMessageListener>) this.messageListener.clone();
        for (ReceiveMessageListener listener : list) {
            listener.onReceiveGateoutWorkConf(gateOutWorkConf);
        }
    }

    /**
     * Receive GW Status Indication Message(50002)
     *
     * @param header
     * @param data
     */
    private void receiveGWStatusInd(HeaderData header, byte[] data) {
    }

    /**
     * Receive Health Check Indication Message(50003)
     *
     * @param header
     * @param data
     */
    private void receiveHealthCheckInd(HeaderData header, byte[] data) {
    }

    /**
     * CTS端末状態通知応答受信(14007)
     *
     * @param header
     * @param data
     */
    private void receiveContainer(HeaderData header, byte[] data) {
        ConfMessageBase conf = new ConfMessageBase(data);
        boolean isSuccess = conf.isSuccess();
        if (!isSuccess) {
            int errCode = conf.getErrorCode();
            if (ErrorCode.ERR_COMMON_TIMEOUT == errCode) {
                isSuccess = true;
            }
        }
        dispatchVehicleStatus(isSuccess);
    }

    /**
     * search the container no by Gate & placard no (14701)
     *
     * @param header
     * @param data
     */
    private void receiveContainerNoInd(HeaderData header, byte[] data) {
        ContainerNoSearchConf conf = new ContainerNoSearchConf(data);
        dispatchContainerNo(conf);
    }

    /**
     * YOSに接続します
     *
     * @param ip
     * @param port
     * @return
     */
    public int connetToServer(String ip, String port) {
        return client.connect(ip, port);
    }

    /**
     * YOSから切断します
     *
     * @param stopMonitoringFlg ソケット監視停止指定フラグ
     */
    public void disconnect(boolean stopMonitoringFlg) {
        if (stopMonitoringFlg) {
            //ソケット監視を停止
            client.stoptMonitoringSocket();
        }
        client.disconnect();
    }

    /**
     * ログイン要求(14001)を送信します
     *
     * @param operatorId オペレータID
     * @param terminalId 端末ID
     * @return
     */
    public int sendLogin(String operatorId, String terminalId) {

        //ソケット監視処理開始
        client.startMonitoringSocket();

        HdtLoginReq req = new HdtLoginReq();
        req.setOperatorId(operatorId);
        req.setTerminalId(terminalId);

        //ログインに使用した情報を保存
        this.terminalId = terminalId;
        this.operatorId = operatorId;
        client.setTerminalId(terminalId);

        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, terminalId, CMD_HDT_LOGIN, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), req.toString());
    }

    /**
     * ログアウト要求(14002)を送信します
     *
     * @param terminalId 端末ID
     * @return
     */
    public int sendLogout(String terminalId) {
        client.setIsLogin(false);
        HdtLogoutReq req = new HdtLogoutReq();
        req.setTerminalId(terminalId);
        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, terminalId, CMD_HDT_LOGOUT, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), req.toString());
    }

    /**
     * ヘルスチェック(50003)を送信します
     *
     * @return
     */
    public int sendHealthCheckInd() {
        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, terminalId, CMD_CPC_HEALTH_CHECK, MessageType.IND
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), "");
    }

    /**
     * 端末状態通知(14007)を送信します
     *
     * @param terminalId Terminal ID
     * @return
     */
    public int sendVehicleStatus(String operatorId, String terminalId) {
        CTSVehicleStatusReq req = new CTSVehicleStatusReq();
        req.setTerminalId(terminalId);
        req.setVechicleId(terminalId);
        req.setOperatorId(operatorId);
        req.setVehicleStatusCode("00"); //00:正常　固定
        req.setSelectStatus("0"); //0：未選択（ログオンのみ） 1：本船選択済み 2：マーシャリング選択済み

        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, terminalId, CMD_HDT_VEHICLE_STATUS, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), req.toString());
    }

    //send the server for 1)Gate & 2)Placard request 14701
    public int sendSearchGatePlaCard(GatePlacardReq gatePlacardReq) {
        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, this.terminalId, CMD_GATE_PLACARD_SEND, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), gatePlacardReq.toString());
    }

    //send the server for the 1)Gate ,2)PlaCard  & 3)Container request 14702
    public int sendSearchGatePlaCardContainer(GatePlacardContainerReq gatePlacardContainerReq) {
        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, this.terminalId, CMD_GATE_PLACARD_CONTAINER_SEND, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), gatePlacardContainerReq.toString());
    }

    //send the server for the 1)Gate ,2)REGISTER TYPE ,3)PRINTER NO , 4)GATE OUT WORK  request 14703
    public int sendContainerCheckByGateRegisterTypePrinterNoWorkOut(ContainerCheckReq containerCheckReq) {
        return client.sendToTerminal(AppId.APPL_RC, AppId.APPL_CPC, this.terminalId, CMD_CONTAINER_CHECK_SEND, MessageType.REQ
                , SocketCommon.createSequenceId(AppId.APPL_RC, HeaderType.TerminalHeader), containerCheckReq.toString());
    }

    /**
     * Create MediaPlayer
     */
    private MediaPlayer createMediaPlayer() {
        MediaPlayer mp;
        mp = new MediaPlayer();
        mp.setOnCompletionListener(new MediaPlayer.OnCompletionListener() {
            @Override
            public void onCompletion(MediaPlayer mp) {
                try {
                    mp.release();
                } catch (Exception e) {
                    log.errorLog(e);
                }
            }
        });
        mp.setOnPreparedListener(new MediaPlayer.OnPreparedListener() {
            @Override
            public void onPrepared(MediaPlayer mp) {
                try {
                    mp.start();
                } catch (Exception e) {
                    log.errorLog(e);
                }
            }
        });
        return mp;
    }

    /**
     * 指定のWaveファイルを再生します
     *
     * @param fileName Wave File Path
     */
    public void playWaveFile(String fileName) {
        if (null == fileName
                || fileName.length() == 0) {
            return;
        }
        try {
            log.writeLog(String.format("Waveファイル再生[%s]", fileName));
            mp = createMediaPlayer();
            mp.setDataSource(fileName);
            mp.prepareAsync();
        } catch (Exception e) {
            log.errorLog(e);
        }
    }


    /**
     * @return 作業完了時の音声ファイル名を取得します
     */
    public String getWorkEndWaveFile() {
        return workEndWaveFile;
    }

    /**
     * @param 作業完了時の音声ファイル名を設定します
     */
    public void setWorkEndWaveFile(String workEndWaveFile) {
        this.workEndWaveFile = workEndWaveFile = Environment.getExternalStorageDirectory().getPath() + "/cts/" + workEndWaveFile;
    }

    /**
     * @return 作業受信時の音声ファイル名を取得します
     */
    public String getWorkReceiveWaveFile() {
        return workReceiveWaveFile;
    }

    /**
     * 作業受信時の音楽ファイル再生
     *
     * @param workReceiveWaveFile the workReceiveWaveFile to set
     */
    public void setWorkReceiveWaveFile(String workReceiveWaveFile) {
        this.workReceiveWaveFile = Environment.getExternalStorageDirectory().getPath() + "/cts/" + workReceiveWaveFile;
    }

    /**
     * @return 作業受信時の音声ファイル名を取得します
     */
    public String getWorkReloadWaveFile() {
        return workReloadWaveFile;
    }

    /**
     * ソケット接続状態
     *
     * @return true : Socket is Connected
     */
    public boolean isSocketConnected() {
        if (null == client) {
            return false;
        }
        SocketResult result = client.getSocketState();
        if (result == SocketResult.CONNECT) {
            return true;
        }
        return false;
    }

    /**
     * ヘルスチェック間隔を設定する
     *
     * @param healthCheckTime
     */
    public void setHealthCheckTime(long healthCheckTime) {
        if (null != client) {
            client.setHealthCheckTime(healthCheckTime);
        }
    }

    @Override
    protected void finalize() throws Throwable {
        if (null != client) {
            try {
                client.disconnect();
            } catch (Exception e) {
                log.errorLog(e);
            }
        }
        super.finalize();
    }
}