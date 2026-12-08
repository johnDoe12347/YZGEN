package cts.android.gatechecker.message;


import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.ConfMessageBase;
import cts.android.gatechecker.socket.message.MessageLength;

/**
 * Login Confirm Message(14001)
 */
public class HdtLoginConf extends ConfMessageBase {

    private byte[] systemTime = new byte[MessageLength.SYSTEM_TIME];
    private byte[] yosSystemInfo = new byte[MessageLength.YOS_SYSTEM_INFO];

    /**
     * @param data Socket Receive Data
     */
    public HdtLoginConf(byte[] data) {
        super(data);
        int index = super.length;
        index = SocketCommon.copyByteArray(data, index, systemTime);
        index = SocketCommon.copyByteArray(data, index, yosSystemInfo);
    }

    /**
     * @return the systemTime
     */
    public byte[] getSystemTime() {
        return systemTime;
    }

    /**
     * @param systemTime the systemTime to set
     */
    public void setSystemTime(byte[] systemTime) {
        this.systemTime = systemTime;
    }

    /**
     * @return the yosSystemInfo
     */
    public byte[] getYosSystemInfo() {
        return yosSystemInfo;
    }

    /**
     * @param yosSystemInfo the yosSystemInfo to set
     */
    public void setYosSystemInfo(byte[] yosSystemInfo) {
        this.yosSystemInfo = yosSystemInfo;
    }
}
