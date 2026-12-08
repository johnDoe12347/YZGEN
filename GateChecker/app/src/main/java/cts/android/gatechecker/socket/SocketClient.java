package cts.android.gatechecker.socket;

import android.content.Context;
import android.os.Handler;
import android.os.Message;

import cts.android.gatechecker.log.Logger;
import cts.android.gatechecker.socket.message.CTSHeader;
import cts.android.gatechecker.socket.message.ConfMessageBase;
import cts.android.gatechecker.socket.message.HeaderData;
import cts.android.gatechecker.socket.message.TerminalHeaderData;

import java.io.BufferedInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.InetAddress;
import java.net.InetSocketAddress;
import java.net.Socket;
import java.util.Date;
import java.util.Enumeration;
import java.util.Vector;
import java.util.concurrent.ConcurrentLinkedQueue;

/**
 * ソケットクライアント
 */
public class SocketClient extends StateObject implements ReceiveEventListener {

    /**
     * CTS用ヘルスチェック(14004)
     */
    private static final int CMD_HEALTH_CHECK = 14004;
    /**
     * CPC用ヘルスチェック(50003)
     */
    private static final int CMD_HEALTH_CHECK_CPC = 50003;

    /**
     * Handler What(Receive Data)
     */
    private final static int HANDLER_WHAT_RECEIVE_DATA = 0;
    /**
     * Handler What(Receive Data)
     */
    private final static int HANDLER_WHAT_CLOSE = 1;

    private String myIpString = null;    //ローカルIP
    private String ipString = null;    //サーバIP
    private String portString = null;    //サーバポート番号

    private AppId clientAppid = AppId.None;            //クライアントのアプリケーションID
    private String terminalId = "";                    //クライアントの端末ID
    private String systemId = null;                    //識別ID
    private HeaderType headerType = HeaderType.None;    //ヘッダータイプ

    private SocketReceiver receiver = null;    //受信スレッド
    private Handler handler = null;            //受信スレッド用ハンドラ
    private Vector<ReceiveEventListener> receiveEventListener = null;    //受信イベントリスナー
    private ConcurrentLinkedQueue<QueueItem> requestQueue = null;        //要求メッセージキュー

    private Logger log = null;        //ログ出力用

    private Thread socketMonitor = null;            //ソケット監視スレッド
    private boolean monitoring = false;            //ソケット監視フラグ
    private boolean isLogin = false;                //ログインフラグ
    private Date lastComunicatedDate = null;        //最終通信時間
    private Long healthCheckTime = (long) 30000;    //ヘルスチェック間隔(ミリ秒)

    private Object syncObject = new Object();

    private Context context = null;
    private int retryConnectCount = 3;
    private boolean wifiChange = false;

    /**
     * コンストラクタ
     *
     * @param id アプリケーションID
     */
    public SocketClient(AppId id) {
        super();

        log = Logger.getInstance();
        log.writeLog("******Application Start******");
        log.writeLog("Create SocketClient");

        receiveEventListener = new Vector<ReceiveEventListener>();
        requestQueue = new ConcurrentLinkedQueue<QueueItem>();

        //ローカルIPアドレスを取得
        log.writeLog("******Get LocalIP Start******");
        myIpString = SocketCommon.getLocalIp();
        log.writeLog(String.format("My IP:%s", myIpString));
        log.writeLog("******Get LocalIP End******");

        this.clientAppid = id;
        this.systemId = SocketCommon.getSystemId(id);
        this.headerType = HeaderType.TerminalHeader;

        handler = new Handler() {
            @Override
            public void handleMessage(Message msg) {
                dispatchHandlerMessage(msg);
            }
        };
    }

    /**
     * To dispatch Handler Message
     *
     * @param msg
     */
    private void dispatchHandlerMessage(Message msg) {
        switch (msg.what) {

            case HANDLER_WHAT_RECEIVE_DATA:
                // Receive Data
                ReceiveEventArgs receive = (ReceiveEventArgs) msg.obj;
                fireReceiveDataEvent(receive);
                break;

            case HANDLER_WHAT_CLOSE:
                // Socket Close
                fireCloseEvent();
                break;

            default:
                log.writeLog(String.format("Handled Unknown Message:%d", msg.what));
                break;
        }
    }

    /**
     * 電文情報をログに吐く
     *
     * @param header:ヘッダーデータ
     * @param data:データ
     */
    private void writeSocketLog(String processs, HeaderData header, byte[] data) {
        String d = SocketCommon.convertBytesToString(data);
        writeSocketLog(processs, header, d);
    }

    /**
     * 電文情報をログに吐く
     *
     * @param header:ヘッダーデータ
     * @param data:データ
     */
    private void writeSocketLog(String processs, HeaderData header, String data) {
        String logbuf = String.format("[%s]%s-%s", processs, header, data);
        log.writeLog(logbuf);
    }

    /**
     * イベントリスナーを追加
     *
     * @param listener
     */
    public void addReceiveDataListener(ReceiveEventListener listener) {
        if (null != receiveEventListener
                && !receiveEventListener.contains(listener)) {
            receiveEventListener.add(listener);
        }
    }

    /**
     * イベントリスナーを削除
     *
     * @param listener
     */
    public void removeReceiveDataListener(ReceiveEventListener listener) {
        if (null != receiveEventListener
                && receiveEventListener.contains(listener)) {
            receiveEventListener.removeElement(listener);
        }
    }

    /**
     * 受信イベントキッカー
     * Fire ReceiveData Event
     *
     * @param e
     */
    @SuppressWarnings("unchecked")
    private void fireReceiveDataEvent(ReceiveEventArgs e) {
        Vector<ReceiveEventListener> list = (Vector<ReceiveEventListener>) receiveEventListener.clone();
        Enumeration<ReceiveEventListener> enumrater = list.elements();
        while (enumrater.hasMoreElements()) {
            ReceiveEventListener listener = enumrater.nextElement();
            listener.receiveData(e);
        }
    }

    /**
     * ソケット切断イベントキッカー
     * Fire ReceiveData Event
     */
    @SuppressWarnings("unchecked")
    private void fireCloseEvent() {
        Vector<ReceiveEventListener> list = (Vector<ReceiveEventListener>) receiveEventListener.clone();
        Enumeration<ReceiveEventListener> enumrater = list.elements();
        while (enumrater.hasMoreElements()) {
            ReceiveEventListener listener = enumrater.nextElement();
            listener.closeSocket();
        }
    }

    /**
     * ソケット再接続イベントキッカー
     * Fire ReceiveData Event
     */
    @SuppressWarnings("unchecked")
    private void fireReconnectEvent() {
        Vector<ReceiveEventListener> list = (Vector<ReceiveEventListener>) receiveEventListener.clone();
        Enumeration<ReceiveEventListener> enumrater = list.elements();
        while (enumrater.hasMoreElements()) {
            ReceiveEventListener listener = enumrater.nextElement();
            listener.reconnectSocket();
        }
    }

    /**
     * 応答待ちキューをリセットする
     */
    public void resetRequestQueue() {
        if (null != requestQueue
                && requestQueue.size() > 0) {
            try {
                int count = requestQueue.size();
                log.writeLog(String.format("応答待ちキューをクリア %d件", count));
                requestQueue.clear();
            } catch (Exception ex) {
                log.errorLog(ex);
            }
        }
    }

    /**
     * Connect To Server
     *
     * @param ip   IPv4 Address
     * @param port Port No
     * @return
     */
    public int connect(String ip, String port) {
        // 接続情報を保存
        this.ipString = ip;
        this.portString = port;

        return reConnect();
    }

    /**
     * Connect To Server
     *
     * @return
     */
    private int connect() {
        log.writeLog("******Connect Method Start******");
        try {

            for (int i = 0; i < retryConnectCount; i++) {
                //タイムアウト時間を徐々に長くしながら指定回数試行する
                if (connectTrial(ipString, portString, (i + 1) * 1000) == 0) {
                    break;
                }
                log.writeLog("ソケット接続タイムアウト" + (i + 1) + "回目");

                if (wifiChange) {
                    // 接続に失敗した場合は、Wi-Fiの状態を切り替えてリトライする
                    resetWiFi();
                }
            }
            if (null == socket) {
                //接続失敗
                log.writeLog("******Connect Method End******");
                return -1;
            }

            //接続状態確認
            InetAddress inAddr = socket.getInetAddress();
            if (null != inAddr) {
                // 成功
                disconnectReceiver(true);
                log.writeLog("Create SocketReceiver Instance");
                receiver = new SocketReceiver(this, socket.getInputStream(), headerType);
                receiver.setContext(context);
            } else {
                // 失敗
                socket = null;
            }
        } catch (IOException e) {
            log.errorLog(e);
            socket = null;
        }

        if (null != socket) {
            //ソケット接続に成功した場合、受信スレッドを起動する
            startReceive();
            //ソケット監視処理起動
            startMonitoringSocket();
            log.writeLog("******Connect Method End******");
            return 0;
        } else {
            log.writeLog("******Connect Method End******");
            return -1;
        }
    }

    /**
     * ソケットオブジェクトのconnectを呼び出すだけの関数
     *
     * @param ip   IPv4 Address
     * @param port Port No
     * @return
     */
    private int connectTrial(String ip, String port, int timeout) {
        log.writeLog("******ConnectTrial Method Start******");
        long tm = System.currentTimeMillis();
        if (socket != null) {
            // 既にソケットが作られている場合は一旦切断処理を行う
            disconnect();
        }

        // ソケットオブジェクトを作成
        log.writeLog("Create Socket Instance");
        socket = new Socket();
        try {
            //接続
            InetSocketAddress sockAddr = createSocketAddress(ip, port);
            socket.connect(sockAddr, timeout);
        } catch (IOException e) {
            //通信状況次第でタイムアウト発生
            log.errorLog(e);
            socket = null;
        }

        if (null != socket) {
            log.writeLog("******ConnectTrial Method End******");
            return 0;
        } else {
            tm = timeout - (System.currentTimeMillis() - tm);
            if (tm > 0) {
                //処理失敗かつタイムアウトより早くNGとなった場合
                try {
                    //不足分待機する
                    Thread.sleep(tm);
                } catch (InterruptedException e) {
                }
            }
            log.writeLog("******ConnectTrial Method End******");
            return -1;
        }
    }

    /**
     * Wi-Fiの接続を一旦リセットする
     */
    private void resetWiFi() {
        try {
            log.writeLog("Wi-Fiを無効にします");
            SocketCommon.setWifiEnabled(context, false);

            log.writeLog("Wi-Fiを有効にします");
            SocketCommon.setWifiEnabled(context, true);

            //Wi-Fiの接続状態が復活するまで少し待機
            for (int j = 1; j <= 10; j++) {
                Thread.sleep(100);
                if (SocketCommon.getWifiEnabled(context)) {
                    break;
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    /**
     * 自動Wi-Fi接続切替機能を使用するかどうかを取得します
     *
     * @return
     */
    public boolean useWifiChange() {
        return wifiChange;
    }

    /**
     * 自動Wi-Fi接続切替機能を使用するかどうかを設定します
     *
     * @param wifiChange
     */
    public void setUseWifiChange(boolean wifiChange) {
        this.wifiChange = wifiChange;
    }


    /**
     * ソケットアドレスオブジェクトを作成する
     *
     * @param ip:IPアドレス
     * @param port:ポート番号
     * @return
     */
    private InetSocketAddress createSocketAddress(String ip, String port) {
        InetSocketAddress sockAddr;
        int portNum;
        try {
            portNum = Integer.parseInt(port);
        } catch (Exception e) {
            log.errorLog(e);
            log.writeLog(String.format("[ip:%s][port:%s]", ip, port));
            //portNum = 50000;
            return null;
        }
        sockAddr = new InetSocketAddress(ip, portNum);
        return sockAddr;
    }

    /**
     * サーバから切断する
     */
    public void disconnect() {
        try {
            disconnectReceiver(false);
            if (null != socket) {
                try {
                    socket.close();
                } catch (Exception ex) {
                    log.errorLog(ex);
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
        socket = null;
    }

    private void disconnectReceiver(boolean isLog) {
        if (null != receiver) {
            if (isLog) {
                log.writeLog("受信スレッドが生きているため一旦破棄");
            }
            //受信スレッドが生きている場合は破棄する
            try {
                receiver.resetReceiveEventListener();
            } catch (Exception ex) {
                log.errorLog(ex);
            }
            try {
                receiver.stopReceive();
            } catch (Exception ex) {
                log.errorLog(ex);
            }
            receiver = null;
        }

    }

    /**
     * 再接続を行う
     *
     * @return
     */
    private int reConnect() {
        synchronized (syncObject) {
            log.writeLog("******Reconnect Method Start******");
            if (getSocketState() == SocketResult.CONNECT) {
                //接続復旧してる
                log.writeLog("既に接続復旧済みのため、再接続処理中断");
                log.writeLog("******Reconnect Method End******");
                return 0;
            }
            disconnect();
            log.writeLog(String.format("ReConnect[ip:%s][port:%s]", ipString, portString));
            log.writeLog("******Reconnect Method End******");
            return connect();
        }
    }

    /**
     * ソケット状態を取得
     *
     * @return
     */
    public SocketResult getSocketState() {
        SocketResult ret = SocketResult.NONE;
        if (null == socket) {
            return ret;
        }
        try {
            if (socket.isConnected()) {
                ret = SocketResult.CONNECT;
            } else {
                ret = SocketResult.DISCONNECT;
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
        return ret;
    }

    /**
     * 受信スレッドを起動する
     */
    private void startReceive() {
        log.writeLog("******StartReceive Method Start******");
        if (null != receiver
                && null != receiver.getInputStream()) {
            log.writeLog("Start SocketReceiver Thread");
            receiver.start();
        }
        log.writeLog("******StartReceive Method End******");
    }

    /**
     * 受信イベントハンドラー
     * 受信スレッドからの受信イベント処理用
     */
    @Override
    public void receiveData(ReceiveEventArgs arg) {
        log.writeLog("******ReceiveData Method Start******");
        try {
            HeaderData header = arg.getHeaderData();
            int cmdNo = header.getCommand();

            //最終通信時間更新
            lastComunicatedDate = new Date();

            //受信データをロギング
            writeSocketLog("受信", arg.getHeaderData(), arg.getData());

            if (CMD_HEALTH_CHECK == cmdNo) {
                // CTSからのヘルスチェック要求の場合は即返信
                if (header instanceof TerminalHeaderData) {
                    // Terminal
                    TerminalHeaderData tHeader = (TerminalHeaderData) header;
                    String terminalId = tHeader.getTerminalId();
                    sendToTerminal(header.getDestAppId(), header.getSrcAppId(), terminalId, cmdNo, MessageType.CONF, header.getSequenceId(), "");

                } else if (header instanceof CTSHeader) {
                    // CTS
                    sendToYos(header.getDestAppId(), header.getSrcAppId(), cmdNo, MessageType.CONF, header.getSequenceId(), "");
                }

            } else {
                if (null != handler) {

                    if (header.getCommandType() == MessageType.CONF.getValue()) {
                        //応答メッセージの場合は、送信済みリストから検索し削除する
                        if (!removeRequestQueueItem(arg)) {
                            // 送信済みリストからの削除に失敗した場合は、タイムアウト等で既にリストから削除済みと考えられる。
                            // 何も行わずに終了する
                            return;
                        }
                    }

                    // 受信イベント発行
                    sendReceiveMessage(arg);
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
        log.writeLog("******ReceiveData Method End******");
    }

    /**
     * 要求メッセージをキューから取り除く
     */
    private boolean removeRequestQueueItem(ReceiveEventArgs arg) {
        try {
            HeaderData header = arg.getHeaderData();
            String seqId = header.getSequenceId();

            Object[] items = requestQueue.toArray();
            for (Object o : items) {
                QueueItem item = (QueueItem) o;
                if (seqId.equals(item.getSequenceId())) {
                    if (requestQueue.remove(item)) {
                        log.writeLog("送信済みリストから1件削除しました:" + seqId);
                        return true;
                    }
                }
            }
            log.writeLog("送信済みリストから削除できませんでした。既に削除済みの可能性があります。:" + seqId);
        } catch (Exception e) {
            log.errorLog(e);
        }
        return false;
    }

    /**
     * ソケット断イベントハンドラー
     */
    @Override
    public void closeSocket() {
        //切断処理を行う
        disconnect();
        // 切断イベント発行
        handler.sendMessage(Message.obtain(handler, HANDLER_WHAT_CLOSE, null));
    }

    @Override
    public void reconnectSocket() {
    }

    /**
     * 受信メッセージをメインスレッドに送信する
     *
     * @param arg
     */
    private void sendReceiveMessage(ReceiveEventArgs arg) {
        try {
            synchronized (handler) {
                handler.sendMessage(Message.obtain(handler, HANDLER_WHAT_RECEIVE_DATA, arg));
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    /**
     * データ送信(CTS用)
     * Androidでは未使用
     *
     * @param fromAppId
     * @param toAppId
     * @param commandNo
     * @param type
     * @param sequenceId
     * @param data
     */
    public int sendToYos(AppId fromAppId, AppId toAppId, int commandNo, MessageType type, String sequenceId, String data) {
        CTSHeader header = new CTSHeader();
        int ret;

        if (sequenceId.length() < 30) {
            sequenceId = sequenceId.substring(0, 18) + CTSHeader.SEQUENCE_HEADER;
        }
        sequenceId = SocketCommon.padRight(sequenceId, 30, "0");
        String id = SocketCommon.padRight(systemId, 8, " ");

        header.setId(id);
        header.setCommand(header.getCommandNo(commandNo, type, fromAppId));
        header.setDestAppId(toAppId);
        header.setDestAddr(ipString);
        header.setSrcAddr(myIpString);
        header.setSrcAppId(fromAppId);
        header.setCommonSize(CTSHeader.COMMON_HEADER_SIZE);
        header.setMainSize(SocketCommon.getStringBytesLength(sequenceId + data));
        header.setSequenceId(sequenceId);

        ret = send(header, data);

        if (0 == ret) {
            //送信成功
            //最終通信時間を更新
            lastComunicatedDate = new Date();
            if (type == MessageType.REQ) {
                //要求の場合は、キューに積む
                QueueItem item = new QueueItem(header, data);
                requestQueue.add(item);
            }
        }

        return ret;
    }

    /**
     * データ送信(端末用)
     *
     * @param fromAppId  : 送信元アプリケーションID
     * @param toAppId    : 送信先アプリケーションID
     * @param terminalId : 端末ID
     * @param commandNo  : コマンド番号
     * @param type       : 送信種別
     * @param sequenceId : シーケンスID
     * @param data       : 送信データ
     * @return
     */
    public int sendToTerminal(AppId fromAppId, AppId toAppId, String terminalId, int commandNo, MessageType type, String sequenceId, String data) {

        log.writeLog("******SendToTerminal Method Start******");
        TerminalHeaderData header = new TerminalHeaderData();
        int ret = -1;

        try {
            String id = SocketCommon.padRight(systemId, 8, " ");

            header.setId(id);
            header.setCommand(header.getCommandNo(commandNo, type, fromAppId));
            header.setDestAppId(toAppId);
            header.setDestAddr(ipString);
            header.setSrcAddr(myIpString);
            header.setSrcAppId(fromAppId);
            header.setCommonSize(TerminalHeaderData.COMMON_HEADER_SIZE);
            header.setMainSize(SocketCommon.getStringBytesLength(data));
            header.setSequenceId(sequenceId);
            header.setTerminalId(terminalId);
            header.setPacketSize(header.getCommonSize() + header.getMainSize());

            QueueItem item = null;
            if (type == MessageType.REQ) {
                //要求の場合は、キューに積む
                item = new QueueItem(header, data);
                requestQueue.add(item);
            }

            //送信
            ret = send(header, data);

            if (0 == ret) {
                //送信成功
                //最終通信時間を更新
                lastComunicatedDate = new Date();

            } else {
                if (type == MessageType.REQ && item != null) {
                    //キューに積んだものを削除
                    requestQueue.remove(item);
                }
                //送信失敗
                log.writeLog(String.format("Send Error:%s-%s", header, data));
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
        log.writeLog("******SendToTerminal Method End******");
        return ret;
    }

    /**
     * 送信処理
     *
     * @param header
     * @param data
     */
    private int send(HeaderData header, String data) {
        int ret = 0;
        log.writeLog("******Send Method Start******");
        //ソケットの状態を確認
        if (getSocketState() != SocketResult.CONNECT) {
            log.writeLog("送信直前チェックにて、ソケット切断状態のためソケット再接続開始");
            ret = reConnect();
            if (0 != ret) {
                log.writeLog("再接続失敗");
                log.writeLog("******Send Method End******");
                return -1;
            }
            log.writeLog("再接続成功");
            if (isLogin) {
                fireReconnectEvent();
                //ソケット監視処理起動
                startMonitoringSocket();
            }
        }
        //Wifiの状態を確認
        if (SocketCommon.isWifiSupplicantStateDisconnected(context)) {
            SocketCommon.checkWifiInfo(context);
            log.writeLog("Wifi切断状態のためソケット切断");
            disconnect();
            log.writeLog("******Send Method End******");
            return -1;
        }
        synchronized (syncObject) {
            byte[] sendBytes = null;
            try {
                //送信Byte配列作成
                sendBytes = createSendBytes(header, data);
            } catch (Exception e) {
                ret = -1;
                log.errorLog(e);
            }
            if (null != sendBytes) {
                try {
                    log.writeLog(String.format("[送信開始]%s", header));
                    ret = sendData(sendBytes);
                    if (0 == ret) {
                        writeSocketLog("送信", header, data);
                    } else {
                        writeSocketLog("送信失敗", header, data);
                    }
                } catch (Exception e) {
                    ret = -1;
                    log.errorLog(e);
                }
            }
        }
        log.writeLog("******Send Method End******");
        return ret;
    }

    /**
     * 送信処理
     *
     * @param header Header Data
     * @param data   Main Data
     * @return
     */
    private byte[] createSendBytes(HeaderData header, String data) {
        byte[] sendBytes = null;
        byte[] sendDataByte = null;
        String dataBuf = null;
        int index = 0;

        if (headerType == HeaderType.CTSHeader) {
            //CTS
            sendBytes = new byte[header.getCommonSize() + header.getMainSize()];
            // Set Header Data
            index = SocketCommon.copyByteArray(header.getHeaderBytes(), sendBytes, 0);

            dataBuf = header.getSequenceId() + CTSHeader.SEQUENCE_HEADER + data;
            sendDataByte = SocketCommon.convertStringToBytes(dataBuf);
            // Set Main Data
            index = SocketCommon.copyByteArray(sendDataByte, sendBytes, index);

        } else if (headerType == HeaderType.TerminalHeader) {
            //Terminal
            sendBytes = new byte[header.getCommonSize() + header.getMainSize()];
            // Set Header Data
            index = SocketCommon.copyByteArray(header.getHeaderBytes(), sendBytes, 0);

            sendDataByte = SocketCommon.convertStringToBytes(data);
            // Set Main Data
            index = SocketCommon.copyByteArray(sendDataByte, sendBytes, index);
        }
        return sendBytes;
    }

    /**
     * 送信処理
     *
     * @param data
     */
    private int sendData(byte[] data) {
        int ret = -1;
        OutputStream os = null;
        try {
            StringBuilder sb = new StringBuilder();
            sb.append(String.format("[isClosed:%s]", socket.isClosed()));
            sb.append(String.format("[isConnected:%s]", socket.isConnected()));
            sb.append(String.format("[isInputShutdown:%s]", socket.isInputShutdown()));
            sb.append(String.format("[isOutputShutdown:%s]", socket.isOutputShutdown()));
            sb.append(String.format("[isBound:%s]", socket.isBound()));
            log.writeLog(sb.toString());

            os = socket.getOutputStream();
            os.write(data);
            os.flush();

            ret = 0;
        } catch (IOException e) {
            log.errorLog(e);
            disconnect();
        }
        return ret;
    }

    /**
     * ソケット監視処理起動
     */
    public void startMonitoringSocket() {
        try {
            if (monitoring) {
                //既に開始済
                return;
            }

            if (null != socketMonitor) {
                socketMonitor = null;
            }
            //ソケット監視スレッド作成
            socketMonitor = new Thread(new Runnable() {
                @Override
                public void run() {
                    MonitorSocket();
                }
            });
            if (null != socketMonitor) {
                monitoring = true;
                socketMonitor.start();
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    /**
     * ソケット監視処理停止
     */
    public void stoptMonitoringSocket() {
        monitoring = false;
    }

    /**
     * ソケット監視処理
     */
    private void MonitorSocket() {

        log.writeLog("ソケット監視処理 開始");

        int ret = 0;
        while (monitoring) {

            //タイムアウト監視処理
            checkTimeout();

            //フラグチェック
            if (!monitoring) {
                break;
            }

            if (isLogin) {
                try {
                    if (getSocketState() != SocketResult.CONNECT) {
                        //切断されている
                        log.writeLog("ソケット監視中に切断検知");

                        //フラグチェック
                        if (!monitoring) {
                            break;
                        }
                        //再接続処理
                        ret = reConnect();
                        if (ret != 0) {
                            //再接続失敗
                            log.writeLog("再接続失敗");
                        } else {
                            //再接続成功
                            log.writeLog("再接続成功");
                            //再接続イベントを発行する
                            fireReconnectEvent();
                        }

                    } else {
                        Date now = new Date();
                        if ((now.getTime() - lastComunicatedDate.getTime()) > getHealthCheckTime()) {
                            log.writeLog("一定時間通信が行われていないためヘルスチェックを行います");
                            //送信直前の無線強度をログに出力
                            SocketCommon.checkWifiInfo(context);
                            //ヘルスチェック送信
                            ret = sendHealthCheck();
                            if (ret != 0) {
                                //フラグチェック
                                if (!monitoring) {
                                    break;
                                }
                                log.writeLog("ヘルスチェックの送信に失敗したためソケット再接続開始");
                                //ヘルスチェックの送信に失敗した→ソケットが死んでいるものと判断する
                                ret = reConnect();
                                if (ret != 0) {
                                    //再接続失敗
                                    log.writeLog("再接続失敗");
                                } else {
                                    //再接続成功
                                    log.writeLog("再接続成功");
                                    //再接続イベントを発行する
                                    fireReconnectEvent();
                                }
                            }
                        }
                    }
                } catch (Exception e) {
                    log.errorLog(e);
                }
            }
            try {
                Thread.sleep(500);
            } catch (InterruptedException e) {
                log.errorLog(e);
            }
        }
        log.writeLog("ソケット監視処理 停止");
    }

    /**
     * 要求メッセージのタイムアウトをチェックする
     */
    private void checkTimeout() {
        try {
            Object[] items = requestQueue.toArray();

            for (Object o : items) {
                QueueItem item = (QueueItem) o;
                if (!item.isTimeout()) {
                    continue;
                }
                //タイムアウトした
                log.writeLog(String.format("タイムアウトしました：%1$s", item.header.getSequenceId()));

                //送信済キューから削除
                requestQueue.remove(item);

                //ダミーの受信イベントを発行
                ConfMessageBase conf = new ConfMessageBase();
                conf.setErrorCode(ErrorCode.ERR_COMMON_TIMEOUT);
                ReceiveEventArgs arg = new ReceiveEventArgs(this, item.header, conf.getBytes());
                sendReceiveMessage(arg);
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    /**
     * ヘルスチェックを送信する
     */
    private int sendHealthCheck() {
        return sendToTerminal(clientAppid, AppId.APPL_CPC, terminalId, CMD_HEALTH_CHECK_CPC, MessageType.IND
                , SocketCommon.createSequenceId(clientAppid, headerType), "");
    }

    /**
     * ローカルIP
     *
     * @return the myIpString
     */
    public String getMyIpString() {
        return myIpString;
    }

    /**
     * サーバIP
     *
     * @return the ipString
     */
    public String getIpString() {
        return ipString;
    }

    /**
     * サーバポート番号
     *
     * @return the portString
     */
    public String getPortString() {
        return portString;
    }

    /**
     * ヘッダー種別
     *
     * @return the headerType
     */
    public HeaderType getHeaderType() {
        return headerType;
    }

    /**
     * クライアントのアプリケーションID
     *
     * @return the clientAppid
     */
    public AppId getClientAppId() {
        return clientAppid;
    }

    /**
     * クライアントの端末IDを取得する
     *
     * @return
     */
    public String getTerminalId() {
        return terminalId;
    }

    /**
     * クライアントの端末IDをセットする
     *
     * @param terminalId
     */
    public void setTerminalId(String terminalId) {
        this.terminalId = terminalId;
    }

    /**
     * ログイン状態を取得
     *
     * @return isLogin
     */
    public Boolean getIsLogin() {
        return isLogin;
    }

    /**
     * ログイン状態をセット
     *
     * @param isLogin セットする isLogin
     */
    public void setIsLogin(Boolean isLogin) {
        this.isLogin = isLogin;
    }

    /**
     * ヘルスチェック間隔を取得
     *
     * @return
     */
    public Long getHealthCheckTime() {
        return healthCheckTime;
    }

    /**
     * ヘルスチェック間隔をセット
     *
     * @param healthCheckTime
     */
    public void setHealthCheckTime(Long healthCheckTime) {
        this.healthCheckTime = healthCheckTime;
    }


    /**
     * コンテキストを取得する
     *
     * @return
     */
    public Context getContext() {
        return this.context;
    }

    /**
     * コンテキストを設定する
     *
     * @param c
     */
    public void setContext(Context c) {
        this.context = c;
    }

    /**
     * キューイング用クラス
     */
    class QueueItem {

        private static final long Timeout = 10000;

        private HeaderData header = null;
        private String sequenceId = "";
        private String data = null;
        private Date sendedDate = null;

        QueueItem(HeaderData header, String data) {
            this.header = header;
            this.data = data;
            sendedDate = new Date();    //送信日時
            sequenceId = header.getSequenceId();
        }

        /**
         * ヘッダ情報を取得する
         *
         * @return header
         */
        public HeaderData getHeader() {
            return header;
        }

        /**
         * ヘッダ情報をセットする
         *
         * @param header
         */
        public void setHeader(HeaderData header) {
            this.header = header;
        }

        /**
         * データを取得する
         *
         * @return data
         */
        public String getData() {
            return data;
        }

        /**
         * データをセットする
         *
         * @param data
         */
        public void setData(String data) {
            this.data = data;
        }

        /**
         * 送信日時を取得する
         *
         * @return sendedDate
         */
        public Date getSendedDate() {
            return sendedDate;
        }

        /**
         * 送信日時をセットする
         *
         * @param sendedDate セットする sendedDate
         */
        public void setSendedDate(Date sendedDate) {
            this.sendedDate = sendedDate;
        }

        /**
         * シーケンスIDを取得する
         *
         * @return sequenceId
         */
        public String getSequenceId() {
            return sequenceId;
        }

        /**
         * タイムアウト判定
         *
         * @return true:タイムアウトした
         */
        public boolean isTimeout() {
            boolean ret = false;
            Date now = new Date();
            if ((now.getTime() - sendedDate.getTime()) > Timeout) {
                //タイムアウトした
                ret = true;
            }
            return ret;
        }
    }
}

/**
 * 受信スレッドクラス
 */
class SocketReceiver extends Thread {

    private InputStream inputStream = null;
    ;
    private boolean loopFlg;
    private HeaderType headerType = null;
    private int commonDataSize = 0;
    private ReceiveEventListener receiveEvent = null;
    private Logger log = null;
    private Context context = null;

    /**
     * コンストラクタ
     *
     * @param listener : 受信イベントリスナー
     * @param st       : 入力ストリーム
     * @param type     : ヘッダー種別
     */
    SocketReceiver(ReceiveEventListener listener, InputStream st, HeaderType type) {
        super();

        //ロガーのインスタンスを取得
        log = Logger.getInstance();

        this.inputStream = st;
        this.headerType = type;
        this.receiveEvent = listener;

        loopFlg = false;

        if (headerType == HeaderType.CTSHeader) {
            // CTS
            commonDataSize = CTSHeader.COMMON_HEADER_SIZE + CTSHeader.INDEPENDENT_HEADER_SIZE;

        } else if (headerType == HeaderType.TerminalHeader) {
            // Terminal
            commonDataSize = TerminalHeaderData.COMMON_HEADER_SIZE;
        }
    }

    /**
     * イベントリスナーを削除する
     */
    public void resetReceiveEventListener() {
        this.receiveEvent = null;
    }

    @Override
    public void run() {
        try {
            //受信処理
            receiveProc();
        } catch (Exception e) {
            if (null != log) {
                log.errorLog(e);
            }
        }
    }

    /**
     * 受信スレッド
     */
    private void receiveProc() {
        loopFlg = true;

        SocketReceiveBuffer receiveBuffer = null;
        BufferedInputStream bufferdStream = null;

        try {
            log.writeLog("受信スレッド起動");

            //分割受信用バッファを作成
            receiveBuffer = new SocketReceiveBuffer();

            //受信用ストリーム作成
            bufferdStream = new BufferedInputStream(inputStream);

            while (loopFlg) {

                // ソケットからデータを読み取る
                ReceiveEventArgs receivedItem = readSocket(receiveBuffer, bufferdStream);

                if (null != receivedItem) {
                    // 受信データがあれば受信イベントを発行する
                    if (null != receiveEvent) {
                        receiveEvent.receiveData(receivedItem);
                    }
                    // 分割受信用バッファをクリアする
                    receiveBuffer.Reset();
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        } finally {
            if (null != bufferdStream) {
                try {
                    bufferdStream.close();
                } catch (Exception e) {
                    log.errorLog(e);
                }
                bufferdStream = null;
            }
            if (null != inputStream) {
                try {
                    inputStream.close();
                } catch (Exception e) {
                    log.errorLog(e);
                }
                inputStream = null;
            }
        }
        log.writeLog("受信スレッド終了");
    }


    /**
     * 受信処理
     *
     * @param buffer        : 分割受信用バッファ
     * @param bufferdStream : 受信用バッファ
     * @return
     */
    private ReceiveEventArgs readSocket(SocketReceiveBuffer buffer, BufferedInputStream bufferdStream) {

        if (null == this.inputStream) {
            //Invalid InputStream
            return null;
        }

        if (null == buffer.getBuffer()) {
            // 通常受信処理

            //バッファ作成
            byte[] recvBuf = new byte[SocketCommon.BUFFER_SIZE];
            SocketCommon.initByteArray(recvBuf, ' ');

            //受信バッファにマーキング
            bufferdStream.mark(commonDataSize);

            //ヘッダサイズ分読み取る
            int recvSize = readStream(bufferdStream, recvBuf, 0, commonDataSize);
            if (-1 == recvSize) {
                //ソケットエラー（無線断と判断する）
                log.writeLog("Receive Socket Error");
                //無線強度をログに出力
                SocketCommon.checkWifiInfo(context);
                if (null != receiveEvent) {
                    //切断イベント発行
                    receiveEvent.closeSocket();
                }
                return null;
            }

            if (commonDataSize != recvSize) {
                // 受信サイズが異なる
                try {
                    //マーキングをリセット
                    bufferdStream.reset();
                } catch (IOException e) {
                    log.errorLog(e);
                }
                return null;
            }

            // 受信データからヘッダーを作成
            HeaderData header = createHeader(recvBuf);

            // 本体のサイズを取得
            int packetMaxSize = header.getMainSize();

            // 本体用のバッファを作成
            byte[] recvDataBuf = new byte[packetMaxSize];

            // 本体分読み取る
            recvSize = readStream(bufferdStream, recvDataBuf, 0, packetMaxSize);

            if (-1 == recvSize) {
                //ソケットエラー（無線断と判断する）
                log.writeLog("Receive Socket Error");
                //無線強度をログに出力
                SocketCommon.checkWifiInfo(context);
                if (null != receiveEvent) {
                    //切断イベント発行
                    receiveEvent.closeSocket();
                }
                return null;
            }

            if (packetMaxSize != recvSize) {
                // サイズが異なる場合は、分割受信用バッファに格納し処理中断
                buffer.setHeader(header);
                buffer.setBuffer(recvDataBuf);
                buffer.setAlreadyReceiveSize(recvSize);
                buffer.setMaxPacketSize(packetMaxSize);
                return null;
            }

            // 一電文分受信した
            ReceiveEventArgs socketData = new ReceiveEventArgs(this, header, recvDataBuf);
            return socketData;

        } else {
            //追加受信処理

            // 本体分読み取る
            byte[] recvBuffer = buffer.getBuffer();
            int recvSize = readStream(bufferdStream, recvBuffer, buffer.getAlreadyReceiveSize(), buffer.getNotReceivedSize());

            if (-1 == recvSize) {
                //ソケットエラー（無線断と判断する）
                log.writeLog("Receive Socket Error");
                //無線強度をログに出力
                SocketCommon.checkWifiInfo(context);
                if (null != receiveEvent) {
                    //切断イベント発行
                    receiveEvent.closeSocket();
                }
                return null;
            }

            int size = buffer.getAlreadyReceiveSize() + recvSize;
            buffer.setAlreadyReceiveSize(size);
            buffer.setBuffer(recvBuffer);

            if (!buffer.isAllReceived()) {
                //受信データが足りない
                return null;
            }

            // 一電文分受信した
            ReceiveEventArgs socketData = new ReceiveEventArgs(this, buffer.getHeader(), buffer.getBuffer());
            return socketData;
        }
    }

    /**
     * ストリームからデータを読み取る
     *
     * @param bufferdStream : ストリーム
     * @param buffer        : バッファ
     * @param offset        : バッファの格納開始位置
     * @param length        : 読み取る長さ
     * @return
     */
    private int readStream(BufferedInputStream bufferdStream, byte[] buffer, int offset, int length) {
        int recvSize = 0;
        try {
            recvSize = bufferdStream.read(buffer, offset, length);
        } catch (IOException e) {
            log.errorLog(e);
            recvSize = -1;
        }
        return recvSize;
    }

    /**
     * 受信データからヘッダーオブジェクトを作成する
     *
     * @param receiveData
     * @return
     */
    private HeaderData createHeader(byte[] receiveData) {
        if (headerType == HeaderType.CTSHeader) {
            //CTS
            return new CTSHeader(receiveData);

        } else if (headerType == HeaderType.TerminalHeader) {
            //Terminal
            return new TerminalHeaderData(receiveData);

        }
        //Unknown
        return null;
    }

    /**
     * 受信スレッドを停止する
     */
    public void stopReceive() {
        loopFlg = false;
    }

    /**
     * @return the inputStream
     */
    public InputStream getInputStream() {
        return inputStream;
    }

    /**
     * @param inputStream the inputStream to set
     */
    public void setInputStream(InputStream inputStream) {
        this.inputStream = inputStream;
    }

    /**
     * コンテキストを設定する
     *
     * @param c
     */
    public void setContext(Context c) {
        this.context = c;
    }

    /**
     * 分割受信用バッファクラス
     */
    class SocketReceiveBuffer {

        private HeaderData header = null;
        private byte[] buffer = null;
        private int alreadyReceiveSize = 0;
        private int maxPacketSize = 0;

        /**
         * バッファをクリアする
         */
        public void Reset() {
            this.alreadyReceiveSize = 0;
            this.maxPacketSize = 0;
            this.buffer = null;
            this.header = null;
        }

        /**
         * ヘッダー情報を取得
         *
         * @return the header
         */
        public HeaderData getHeader() {
            return header;
        }

        /**
         * ヘッダー情報を設定
         *
         * @param header the header to set
         */
        public void setHeader(HeaderData header) {
            this.header = header;
        }

        /**
         * バッファを取得
         *
         * @return the buffer
         */
        public byte[] getBuffer() {
            return buffer;
        }

        /**
         * バッファを設定
         *
         * @param buffer the buffer to set
         */
        public void setBuffer(byte[] buffer) {
            this.buffer = buffer;
        }

        /**
         * 受信済のサイズを取得
         *
         * @return the alreadyReceiveSize
         */
        public int getAlreadyReceiveSize() {
            return alreadyReceiveSize;
        }

        /**
         * 受信済みのサイズを設定
         *
         * @param alreadyReceiveSize the alreadyReceiveSize to set
         */
        public void setAlreadyReceiveSize(int alreadyReceiveSize) {
            this.alreadyReceiveSize = alreadyReceiveSize;
        }

        /**
         * 必要サイズを取得
         *
         * @return the maxPacketSize
         */
        public int getMaxPacketSize() {
            return maxPacketSize;
        }

        /**
         * 必要サイズを設定
         *
         * @param maxPacketSize the maxPacketSize to set
         */
        public void setMaxPacketSize(int maxPacketSize) {
            this.maxPacketSize = maxPacketSize;
        }

        /**
         * 未受信のデータサイズを取得
         *
         * @return Not Received Data Size
         */
        public int getNotReceivedSize() {
            return maxPacketSize - alreadyReceiveSize;
        }

        /**
         * 全データ受信したかどうかを判定
         *
         * @return true:All Data Received
         */
        public boolean isAllReceived() {
            if (maxPacketSize == alreadyReceiveSize) {
                return true;
            }
            return false;
        }
    }
}