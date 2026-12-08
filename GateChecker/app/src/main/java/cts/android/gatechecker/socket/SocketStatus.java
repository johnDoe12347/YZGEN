package cts.android.gatechecker.socket;

/**
 * Socket Status
 */
public enum SocketStatus {
    Start(0),
    End(1);

    private int value;

    private SocketStatus(int n) {
        this.value = n;
    }

    public int getValue() {
        return value;
    }
}
