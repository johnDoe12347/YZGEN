package cts.android.gatechecker.main;

import cts.android.gatechecker.message.ContainerNoSearchConf;
import cts.android.gatechecker.message.GateOutWorkConf;

/**
 *
 */
public abstract class ReceiveMessageAdapter implements ReceiveMessageListener {

    @Override
    public void onReceiveLogin(boolean isSucced) {
    }

    @Override
    public void onReceiveLogout(boolean isSucced) {
    }

    @Override
    public void onReceiveVehicleStatus(boolean isSucced) {
    }

    @Override
    public void onReceiveContainerNoConf(ContainerNoSearchConf conf) {

    }

    @Override
    public void onReceiveGateoutWorkConf(GateOutWorkConf gateOutWorkConf) {

    }

    @Override
    public void onReceiveGateOutWork(boolean isSucced,int errorCode) {

    }
}
