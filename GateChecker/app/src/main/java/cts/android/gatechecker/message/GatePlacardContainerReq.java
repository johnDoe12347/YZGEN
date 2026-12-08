package cts.android.gatechecker.message;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

//request for 14701
public class GatePlacardContainerReq extends SocketMessageBase {
    private byte[] gateNo = new byte[MessageLength.GATE_NO];
    private byte[] placardNo = new byte[MessageLength.PLACARD_NO];
    private byte[] containerNo = new byte[MessageLength.CONTAINER_NO];

    public GatePlacardContainerReq() {
        SocketCommon.initByteArray(gateNo, ' ');
        SocketCommon.initByteArray(placardNo, ' ');
        SocketCommon.initByteArray(containerNo, ' ');
    }

    public String getGateNo() {
        return SocketCommon.convertBytesToString(gateNo);
    }

    public void setGateNo(String gateNo) {
        this.gateNo = SocketCommon.convertStringToBytes(gateNo, this.gateNo.length);
    }

    public String getPlacardNo() {
        return SocketCommon.convertBytesToString(placardNo);
    }

    public void setPlacardNo(String placardNo) {
        this.placardNo = SocketCommon.convertStringToBytes(placardNo, this.placardNo.length);
    }

    public String getContainerNo() {
        return SocketCommon.convertBytesToString(containerNo);
    }

    public void setContainerNo(String containerNo) {
        this.containerNo = SocketCommon.convertStringToBytes(containerNo, this.containerNo.length);
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(gateNo));
        sb.append(SocketCommon.convertBytesToString(placardNo));
        sb.append(SocketCommon.convertBytesToString(containerNo));
        return sb.toString();
    }
}
