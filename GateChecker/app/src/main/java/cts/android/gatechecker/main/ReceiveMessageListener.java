package cts.android.gatechecker.main;

import cts.android.gatechecker.message.ContainerNoSearchConf;
import cts.android.gatechecker.message.GateOutWorkConf;

/**
 * メッセージ受信イベントリスナー
 */
public interface ReceiveMessageListener {
    /**
     * ログイン(14001)受信イベント
     *
     * @param isSucceed
     */
    public void onReceiveLogin(boolean isSucceed);

    /**
     * ログアウト(14001)受信イベント
     *
     * @param isSucceed
     */
    public void onReceiveLogout(boolean isSucceed);

    /**
     * CTS端末状態通知応答(14007)受信イベント
     *
     * @param isSucceed
     */
    public void onReceiveVehicleStatus(boolean isSucceed);

    //received process for container no 14701
    public void onReceiveContainerNoConf(ContainerNoSearchConf conf);

    //received process for Gate out work  no 14702
    public void onReceiveGateoutWorkConf(GateOutWorkConf gateOutWorkConf);

    //SEND  the edited Gate out work  to the server  14703
    public void onReceiveGateOutWork(boolean isSucceed,int errorCode);

}
