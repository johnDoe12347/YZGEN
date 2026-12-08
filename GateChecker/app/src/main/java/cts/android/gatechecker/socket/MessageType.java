package cts.android.gatechecker.socket;

/**
 * Message Type
 */
public enum MessageType {
    /**
     * Request Message
     */
    REQ(0),
    /**
     * Confirm Message
     */
    CONF(8),
    /**
     * Indicate Message
     */
    IND(4);

    private int value;

    private MessageType(int n) {
        this.value = n;
    }

    public int getValue() {
        return value;
    }
}
