package cts.android.gatechecker.socket.message;

import cts.android.gatechecker.socket.HeaderType;
import cts.android.gatechecker.socket.SocketCommon;

/**
 * Terminal Header
 */
public class TerminalHeaderData extends HeaderData {

    public static final int COMMON_HEADER_SIZE = 72;

    private byte[] packetSize = new byte[4];
    private byte[] terminalId = new byte[10];
    private byte[] rsv3 = new byte[4];

    /**
     *
     */
    public TerminalHeaderData() {
        super(HeaderType.TerminalHeader);
        SocketCommon.initByteArray(terminalId, ' ');
        this.rsv3 = SocketCommon.convertIntToBytes(0);
    }

    /**
     * @param data
     */
    public TerminalHeaderData(byte[] data) {
        super(HeaderType.TerminalHeader);
        SocketCommon.initByteArray(terminalId, ' ');
        int index = 0;
        index = SocketCommon.copyByteArray(data, index, packetSize);
        index = SocketCommon.copyByteArray(data, index, commonSize);
        index = SocketCommon.copyByteArray(data, index, mainSize);
        index = SocketCommon.copyByteArray(data, index, id);
        index = SocketCommon.copyByteArray(data, index, command);
        index = SocketCommon.copyByteArray(data, index, destAddr);
        index = SocketCommon.copyByteArray(data, index, destAppId);
        index = SocketCommon.copyByteArray(data, index, rsv1);
        index = SocketCommon.copyByteArray(data, index, srcAddr);
        index = SocketCommon.copyByteArray(data, index, srcAppId);
        index = SocketCommon.copyByteArray(data, index, rsv2);
        index = SocketCommon.copyByteArray(data, index, mainDataType);
        index = SocketCommon.copyByteArray(data, index, sequenceId);
        index = SocketCommon.copyByteArray(data, index, terminalId);
        index = SocketCommon.copyByteArray(data, index, rsv3);
    }

    /**
     * Get Header Byte Data
     */
    @Override
    public byte[] getHeaderBytes() {
        byte[] data = new byte[COMMON_HEADER_SIZE];
        int index = 0;
        index = SocketCommon.copyByteArray(packetSize, data, index);
        index = SocketCommon.copyByteArray(commonSize, data, index);
        index = SocketCommon.copyByteArray(mainSize, data, index);
        index = SocketCommon.copyByteArray(id, data, index);
        index = SocketCommon.copyByteArray(command, data, index);
        index = SocketCommon.copyByteArray(destAddr, data, index);
        index = SocketCommon.copyByteArray(destAppId, data, index);
        index = SocketCommon.copyByteArray(rsv1, data, index);
        index = SocketCommon.copyByteArray(srcAddr, data, index);
        index = SocketCommon.copyByteArray(srcAppId, data, index);
        index = SocketCommon.copyByteArray(rsv2, data, index);
        index = SocketCommon.copyByteArray(mainDataType, data, index);
        index = SocketCommon.copyByteArray(sequenceId, data, index);
        index = SocketCommon.copyByteArray(terminalId, data, index);
        index = SocketCommon.copyByteArray(rsv3, data, index);
        return data;
    }

    /**
     * @return the terminalId
     */
    public String getTerminalId() {
        return SocketCommon.convertBytesToString(terminalId, SocketCommon.CHARACTER_SET_NAME);
    }

    /**
     * @param terminalId the terminalId to set
     */
    public void setTerminalId(String terminalId) {
        byte[] buf = SocketCommon.convertStringToBytes(terminalId, this.terminalId.length);
        this.terminalId = buf;
    }

    /**
     * @return the packetSize
     */
    public int getPacketSize() {
        return SocketCommon.convertBytesToInt(packetSize);
    }

    /**
     * @param packetSize the packetSize to set
     */
    public void setPacketSize(int packetSize) {
        byte[] buf = SocketCommon.convertIntToBytes(packetSize);
        this.packetSize = buf;
    }

    /**
     * Get Common Data Size
     */
    @Override
    public int getCommonSize() {
        return (int) SocketCommon.convertBytesToShort(commonSize);
    }

    /**
     * Get Main Data Size
     */
    @Override
    public int getMainSize() {
        return SocketCommon.convertBytesToInt(mainSize);
    }
}
