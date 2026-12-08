package cts.android.gatechecker.message;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

public class GatePlacardReq extends SocketMessageBase {
    private byte[] gateNo = new byte[MessageLength.GATE_NO];
    private byte[] placardNo = new byte[MessageLength.PLACARD_NO];

    public GatePlacardReq() {
        SocketCommon.initByteArray(gateNo, ' ');
        SocketCommon.initByteArray(placardNo, ' ');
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

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(gateNo));
        sb.append(SocketCommon.convertBytesToString(placardNo));
        return sb.toString();
    }
}
