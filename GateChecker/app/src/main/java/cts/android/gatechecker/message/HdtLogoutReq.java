package cts.android.gatechecker.message;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

/**
 * Logout Request Message
 */
public class HdtLogoutReq extends SocketMessageBase {

    private byte[] terminalId = new byte[MessageLength.TERMINAL_ID];

    public HdtLogoutReq() {
        SocketCommon.initByteArray(terminalId, ' ');
    }

    /**
     * @return the terminalId
     */
    public String getTerminalId() {
        return SocketCommon.convertBytesToString(terminalId);
    }

    /**
     * @param terminalId the terminalId to set
     */
    public void setTerminalId(String terminalId) {
        byte[] buf = SocketCommon.convertStringToBytes(terminalId, this.terminalId.length);
        this.terminalId = buf;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(terminalId));
        return sb.toString();
    }
}
