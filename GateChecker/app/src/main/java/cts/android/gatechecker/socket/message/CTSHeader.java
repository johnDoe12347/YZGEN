package cts.android.gatechecker.socket.message;

import cts.android.gatechecker.socket.HeaderType;
import cts.android.gatechecker.socket.SocketCommon;

/**
 * CTS Header
 */
public class CTSHeader extends HeaderData {

    public static final int COMMON_HEADER_SIZE = 44;
    public static final int INDEPENDENT_HEADER_SIZE = 30;
    public static final String SEQUENCE_HEADER = "000000000000";

    private byte[] transparent = new byte[2];
    private byte[] rsv3 = new byte[2];
    private byte[] rsv4 = new byte[4];

    private byte[] sequenceNo = new byte[4];
    private byte[] continueFlag = new byte[1];
    private byte[] hostSequence = new byte[4];
    private byte[] sequenceRsv = new byte[3];

    /**
     * Constructor
     */
    public CTSHeader() {
        super(HeaderType.CTSHeader);
        this.rsv4 = SocketCommon.convertIntToBytes(0xFFFFFFFF);
    }

    /**
     * @param data
     */
    public CTSHeader(byte[] data) {
        super(HeaderType.CTSHeader);
        int index = 0;
        index = SocketCommon.copyByteArray(data, index, id);
        index = SocketCommon.copyByteArray(data, index, command);
        index = SocketCommon.copyByteArray(data, index, destAddr);
        index = SocketCommon.copyByteArray(data, index, destAppId);
        index = SocketCommon.copyByteArray(data, index, rsv1);
        index = SocketCommon.copyByteArray(data, index, srcAddr);
        index = SocketCommon.copyByteArray(data, index, srcAppId);
        index = SocketCommon.copyByteArray(data, index, rsv2);
        index = SocketCommon.copyByteArray(data, index, commonSize);
        index = SocketCommon.copyByteArray(data, index, mainDataType);
        index = SocketCommon.copyByteArray(data, index, mainSize);
        index = SocketCommon.copyByteArray(data, index, transparent);
        index = SocketCommon.copyByteArray(data, index, rsv3);
        index = SocketCommon.copyByteArray(data, index, rsv4);
        index = SocketCommon.copyByteArray(data, index, sequenceId);
        index = SocketCommon.copyByteArray(data, index, sequenceNo);
        index = SocketCommon.copyByteArray(data, index, continueFlag);
        index = SocketCommon.copyByteArray(data, index, hostSequence);
        index = SocketCommon.copyByteArray(data, index, sequenceRsv);
    }

    /**
     * Get Header Byte Data
     */
    @Override
    public byte[] getHeaderBytes() {
        byte[] data = new byte[COMMON_HEADER_SIZE + INDEPENDENT_HEADER_SIZE];
        int index = 0;
        index = SocketCommon.copyByteArray(id, data, index);
        index = SocketCommon.copyByteArray(command, data, index);
        index = SocketCommon.copyByteArray(destAddr, data, index);
        index = SocketCommon.copyByteArray(destAppId, data, index);
        index = SocketCommon.copyByteArray(rsv1, data, index);
        index = SocketCommon.copyByteArray(srcAddr, data, index);
        index = SocketCommon.copyByteArray(srcAppId, data, index);
        index = SocketCommon.copyByteArray(rsv2, data, index);
        index = SocketCommon.copyByteArray(commonSize, data, index);
        index = SocketCommon.copyByteArray(mainDataType, data, index);
        index = SocketCommon.copyByteArray(mainSize, data, index);
        index = SocketCommon.copyByteArray(transparent, data, index);
        index = SocketCommon.copyByteArray(rsv3, data, index);
        index = SocketCommon.copyByteArray(rsv4, data, index);
        index = SocketCommon.copyByteArray(sequenceId, data, index);
        index = SocketCommon.copyByteArray(sequenceNo, data, index);
        index = SocketCommon.copyByteArray(continueFlag, data, index);
        index = SocketCommon.copyByteArray(hostSequence, data, index);
        index = SocketCommon.copyByteArray(sequenceRsv, data, index);
        return data;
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
