package cts.android.gatechecker.message;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

//request for 14703
public class ContainerCheckReq extends SocketMessageBase {
    private byte[] gateNo = new byte[MessageLength.GATE_NO];
    private byte[] registerType = new byte[MessageLength.REGIST_TYPE];
    private byte[] printerNo = new byte[MessageLength.PRINTER_NO];
    private GateOutWorkConf gateOutWorkConf = null;

    public ContainerCheckReq() {
        SocketCommon.initByteArray(gateNo, ' ');
        SocketCommon.initByteArray(registerType, ' ');
        SocketCommon.initByteArray(printerNo, ' ');
    }

    public String getGatNo() {
        return SocketCommon.convertBytesToString(gateNo);
    }

    public void setGatNo(String gateNo) {
        this.gateNo = SocketCommon.convertStringToBytes(gateNo, this.gateNo.length);
    }

    public String getRegisterType() {
        return SocketCommon.convertBytesToString(registerType);
    }

    public void setRegisterType(String registerType) {
        this.registerType = SocketCommon.convertStringToBytes(registerType, this.registerType.length);
    }

    public String getPrinterNo() {
        return SocketCommon.convertBytesToString(printerNo);
    }

    public void setPrinterNo(String printerNo) {
        this.printerNo = SocketCommon.convertStringToBytes(printerNo, this.printerNo.length);
    }

    public GateOutWorkConf getGateoutwork() {
        return gateOutWorkConf;
    }

    public void setGateOutWorkConf(GateOutWorkConf gateOutWorkConf) {
        this.gateOutWorkConf = gateOutWorkConf;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(gateNo));
        sb.append(SocketCommon.convertBytesToString(registerType));
        sb.append(SocketCommon.convertBytesToString(printerNo));
        sb.append(gateOutWorkConf.toString());
        return sb.toString();
    }
}
