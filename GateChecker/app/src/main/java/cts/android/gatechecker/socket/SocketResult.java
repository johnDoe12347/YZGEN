package cts.android.gatechecker.socket;

/**
 * Socket Result
 */
public enum SocketResult {
    NONE(0),
    CONNECT(1),
    DISCONNECT(2);

    private int value;

    private SocketResult(int n) {
        this.value = n;
    }

    public int getValue() {
        return value;
    }
}
