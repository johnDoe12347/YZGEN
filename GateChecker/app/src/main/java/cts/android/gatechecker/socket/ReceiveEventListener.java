package cts.android.gatechecker.socket;

import java.util.EventListener;

/**
 * Receive Event Listener
 */
public interface ReceiveEventListener extends EventListener {
    public void receiveData(ReceiveEventArgs e);

    public void reconnectSocket();

    public void closeSocket();
}