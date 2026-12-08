package cts.android.gatechecker.message;

import java.io.Serializable;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

public class DamageInfo extends SocketMessageBase implements Serializable {
    //for message to model passing process
    protected int length = 0;
    private byte[] dmgTypeCode = new byte[MessageLength.DMGTYPE_CODE];
    private byte[] dmgLocCode = new byte[MessageLength.DMGLOC_CODE];
    private byte[] dmgTypeLabel = new byte[MessageLength.DMGTYPE_LABEL];
    private byte[] dmgPOSX = new byte[MessageLength.DMGPOS_X];
    private byte[] dmgPOSY = new byte[MessageLength.DMGPOS_Y];
    private byte[] dmgRemarks = new byte[MessageLength.DMGREMARKS];
    private byte[] deleteFlag = new byte[MessageLength.LENGTH_1];

    private String originalDmgTypeLabel;
    private int dmgOrder;

    /**
     * Constructor
     */
    public DamageInfo() {
    }

    /**
     * Constructor
     *
     * @param data Receive data
     */
    public DamageInfo(byte[] data) {
        mapData(0, data);
    }

    /**
     * Constructor
     *
     * @param startIndex Start Index of data
     * @param data       Receive Data
     */
    public DamageInfo(int startIndex, byte[] data) {
        mapData(startIndex, data);
    }

    /**
     * @param startIndex message pass from byte[] to digit counts
     * @param data
     */
    private void mapData(int startIndex, byte[] data) {
        int index = startIndex;
        index = SocketCommon.copyByteArray(data, index, dmgTypeCode);
        index = SocketCommon.copyByteArray(data, index, dmgLocCode);
        index = SocketCommon.copyByteArray(data, index, dmgTypeLabel);
        index = SocketCommon.copyByteArray(data, index, dmgPOSX);
        index = SocketCommon.copyByteArray(data, index, dmgPOSY);
        index = SocketCommon.copyByteArray(data, index, dmgRemarks);
        index = SocketCommon.copyByteArray(data, index, deleteFlag);
        this.length = index - startIndex;
    }

    public String getDmgTypeCode() {
        return SocketCommon.convertBytesToString(dmgTypeCode).trim();
    }

    public void setDmgTypeCode(String dmgTypeCode) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgTypeCode, this.dmgTypeCode.length);
        this.dmgTypeCode = buf;
    }

    public String getDmgLocCode() {
        return SocketCommon.convertBytesToString(dmgLocCode).trim();
    }

    public void setDmgLocCode(String dmgLocCode) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgLocCode, this.dmgLocCode.length);
        this.dmgLocCode = buf;
    }

    public String getDmgTypeLabel() {
        return SocketCommon.convertBytesToString(dmgTypeLabel).trim();
    }

    public void setDmgTypeLabel(String dmgTypeLabel) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgTypeLabel, this.dmgTypeLabel.length);
        this.dmgTypeLabel = buf;
    }

    public String getDmgPOSX() {
        return SocketCommon.convertBytesToString(dmgPOSX).trim();
    }

    public void setDmgPOSX(String dmgPOSX) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgPOSX, this.dmgPOSX.length);
        this.dmgPOSX = buf;
    }

    public String getDmgPOSY() {
        return SocketCommon.convertBytesToString(dmgPOSY).trim();
    }

    public void setDmgPOSY(String dmgPOSY) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgPOSY, this.dmgPOSY.length);
        this.dmgPOSY = buf;
    }

    public String getDmgRemarks() {
        return SocketCommon.convertBytesToString(dmgRemarks).trim();
    }

    public void setDmgRemarks(String dmgRemarks) {
        byte[] buf = SocketCommon.convertStringToBytes(dmgRemarks, this.dmgRemarks.length);
        this.dmgRemarks = buf;
    }

    public int getLength() {
        return length;
    }

    public String getDeleteFlag() {
        return SocketCommon.convertBytesToString(deleteFlag);
    }

    public void setDeleteFlag(String deleteFlag) {
        byte[] buf = SocketCommon.convertStringToBytes(deleteFlag, this.deleteFlag.length);
        this.deleteFlag = buf;
    }

    public String getOriginalDmgTypeLabel() {
        return originalDmgTypeLabel;
    }

    public void setOriginalDmgTypeLabel(String dmgTypeLabel) {
        originalDmgTypeLabel = dmgTypeLabel;
    }

    public void setDmgOrder(int orderNo){
        dmgOrder = orderNo;
    }

    public int getDmgOrder(){
        return  dmgOrder;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(dmgTypeCode));
        sb.append(SocketCommon.convertBytesToString(dmgLocCode));
        sb.append(SocketCommon.convertBytesToString(dmgTypeLabel));
        sb.append(SocketCommon.convertBytesToString(dmgPOSX));
        sb.append(SocketCommon.convertBytesToString(dmgPOSY));
        sb.append(SocketCommon.convertBytesToString(dmgRemarks));
        sb.append(SocketCommon.convertBytesToString(deleteFlag));
        return sb.toString();
    }
}
