package cts.android.gatechecker.socket;

import cts.android.gatechecker.socket.message.HeaderData;

import java.util.EventObject;


/**
 * Receive Event Argument
 */
public class ReceiveEventArgs extends EventObject {

    /**
     * Default serial version ID
     */
    private static final long serialVersionUID = 1L;

    private HeaderData headerData = null;
    private byte[] data = null;

    /**
     * @param headerData
     * @param data
     */
    public ReceiveEventArgs(Object source, HeaderData headerData, byte[] data) {
        super(source);
        this.headerData = headerData;
        this.data = data;
    }

    /**
     * @return the headerData
     */
    public HeaderData getHeaderData() {
        return headerData;
    }

    /**
     * @param headerData the headerData to set
     */
    public void setHeaderData(HeaderData headerData) {
        this.headerData = headerData;
    }

    /**
     * @return the data
     */
    public byte[] getData() {
        return data;
    }

    /**
     * @param data the data to set
     */
    public void setData(byte[] data) {
        this.data = data;
    }
}
