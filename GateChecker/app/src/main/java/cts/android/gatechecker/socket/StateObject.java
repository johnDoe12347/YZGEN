package cts.android.gatechecker.socket;

import java.net.Socket;

/**
 *
 */
public class StateObject {

    protected Socket socket = null;

    /**
     *
     */
    public StateObject() {
        super();
    }

    /**
     * @return the socket
     */
    public Socket getSocket() {
        return socket;
    }

    /**
     * @param socket the socket to set
     */
    public void setSocket(Socket socket) {
        this.socket = socket;
    }

}
