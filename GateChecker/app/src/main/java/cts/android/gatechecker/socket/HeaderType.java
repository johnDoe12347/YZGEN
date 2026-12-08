package cts.android.gatechecker.socket;

/**
 * ヘッダー種別
 */
public enum HeaderType {
    /**
     * None
     */
    None(0),
    /**
     * CTS Header
     */
    CTSHeader(1),
    /**
     * Terminal Header
     */
    TerminalHeader(2);

    private int value;

    private HeaderType(int n) {
        this.value = n;
    }

    public int getValue() {
        return value;
    }
}
