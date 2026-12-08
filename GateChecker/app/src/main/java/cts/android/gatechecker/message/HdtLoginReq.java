package cts.android.gatechecker.message;


import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

/**
 * Login Request Message(14001)
 */
public class HdtLoginReq extends SocketMessageBase {
    private byte[] terminalId = new byte[MessageLength.TERMINAL_ID];
    private byte[] vechicleId = new byte[MessageLength.VECHICLE_ID];
    private byte[] operatorId = new byte[MessageLength.OPERATOR_ID];
    private byte[] reserve = new byte[8];

    public HdtLoginReq() {
        SocketCommon.initByteArray(terminalId, ' ');
        SocketCommon.initByteArray(vechicleId, ' ');
        SocketCommon.initByteArray(operatorId, ' ');
        SocketCommon.initByteArray(reserve, ' ');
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

    /**
     * @return the vechicleId
     */
    public String getVechicleId() {
        return SocketCommon.convertBytesToString(vechicleId);
    }

    /**
     * @param vechicleId the vechicleId to set
     */
    public void setVechicleId(String vechicleId) {
        byte[] buf = SocketCommon.convertStringToBytes(vechicleId, this.vechicleId.length);
        this.vechicleId = buf;
    }

    /**
     * @return the operatorId
     */
    public String getOperatorId() {
        return SocketCommon.convertBytesToString(operatorId);
    }

    /**
     * @param operatorId the operatorId to set
     */
    public void setOperatorId(String operatorId) {
        byte[] buf = SocketCommon.convertStringToBytes(operatorId, this.operatorId.length);
        this.operatorId = buf;
    }

    /**
     * @return the reserve
     */
    public String getReserve() {
        return SocketCommon.convertBytesToString(reserve);
    }

    /**
     * @param reserve the reserve to set
     */
    public void setReserve(String reserve) {
        byte[] buf = SocketCommon.convertStringToBytes(reserve, this.reserve.length);
        this.reserve = buf;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(terminalId));
        sb.append(SocketCommon.convertBytesToString(vechicleId));
        sb.append(SocketCommon.convertBytesToString(operatorId));
        sb.append(SocketCommon.convertBytesToString(reserve));
        return sb.toString();
    }
}
