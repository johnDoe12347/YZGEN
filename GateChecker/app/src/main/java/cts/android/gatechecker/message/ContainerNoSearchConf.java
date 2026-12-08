package cts.android.gatechecker.message;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.ConfMessageBase;
import cts.android.gatechecker.socket.message.MessageLength;

//(response for 14701) for container no bind from the server response message
public class ContainerNoSearchConf extends ConfMessageBase {
    private byte[] containerNo = new byte[MessageLength.CONTAINER_NO];
    private byte[] gateOutForbidFlg = new byte[MessageLength.GATE_OUT_FORBID_FLG];

    public ContainerNoSearchConf() {
    }

    /**
     * Constructor
     *
     * @param data Receive Data
     */
    public ContainerNoSearchConf(byte[] data) {
        super(data);
        int index = super.length;
        index = SocketCommon.copyByteArray(data, index, containerNo);
        index = SocketCommon.copyByteArray(data, index, gateOutForbidFlg);
    }

    public String getContainerNo() {
        return SocketCommon.convertBytesToString(containerNo);
    }

    public void setContainerNo(String containerNo) {
        this.containerNo = SocketCommon.convertStringToBytes(containerNo, this.containerNo.length);
    }

    public String getGateOutForbitFlg() {
        return SocketCommon.convertBytesToString(gateOutForbidFlg);
    }

    public void setGateOutForbitFlg(String gateOutForbidFlg) {
        this.gateOutForbidFlg = SocketCommon.convertStringToBytes(gateOutForbidFlg, this.gateOutForbidFlg.length);
    }
}
