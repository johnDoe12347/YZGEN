package cts.android.gatechecker.socket.message;

import cts.android.gatechecker.socket.AppId;
import cts.android.gatechecker.socket.HeaderType;
import cts.android.gatechecker.socket.MessageType;
import cts.android.gatechecker.socket.SocketCommon;

import java.io.IOException;
import java.util.Formattable;
import java.util.Formatter;

/**
 * YOS Socket Message Header Data Class
 */
public class HeaderData implements Formattable {

    protected HeaderType htype;

    protected byte[] id = new byte[8];
    protected byte[] command = new byte[4];
    protected byte[] destAddr = new byte[4];
    protected byte[] destAppId = new byte[2];
    protected byte[] rsv1 = new byte[2];
    protected byte[] srcAddr = new byte[4];
    protected byte[] srcAppId = new byte[2];
    protected byte[] rsv2 = new byte[2];
    protected byte[] commonSize = new byte[2];
    protected byte[] mainDataType = new byte[2];
    protected byte[] mainSize = new byte[4];
    protected byte[] sequenceId = new byte[18];

    /**
     * default constructor
     */
    public HeaderData() {
        super();
    }

    /**
     * constructor
     *
     * @param htype
     */
    public HeaderData(HeaderType htype) {
        super();
        this.htype = htype;
    }

    /**
     * Get CommandNo
     *
     * @param commandNo
     * @param kind
     * @param srcAppId
     * @return
     */
    public int getCommandNo(int commandNo, MessageType kind, AppId srcAppId) {
        int kindBuf = kind.getValue();
        int cmdNo = 0;

        //20bit shift left
        kindBuf = kindBuf << 20;

        //Set Command Type
        cmdNo = commandNo | kindBuf;

        if ((commandNo >= 14000 && commandNo <= 14599)
                || (commandNo >= 50000 && commandNo <= 51000)) {
            // Terminal Message
            int id = 0;

            // Set Identification No
            switch (srcAppId) {
                case APPL_YOS:
                    id = 0x08 << 24;
                    cmdNo = cmdNo | id;
                    break;

                case APPL_CPC:
                case APPL_FO:
                case APPL_RC:
                case APPL_SV:
                case APPL_TV:
                case APPL_YC:
                case APPL_TC:
                case APPL_TL:
                    id = 0x10 << 24;
                    cmdNo = cmdNo | id;
                    break;
                default:
                    break;
            }
        }
        return cmdNo;
    }

    /**
     * @return the Header Type
     */
    public HeaderType getHtype() {
        return htype;
    }

    /**
     * @param htype the Header Type to set
     */
    public void setHtype(HeaderType htype) {
        this.htype = htype;
    }

    /**
     * @return the id
     */
    public String getId() {
        return SocketCommon.convertBytesToString(id, SocketCommon.CHARACTER_SET_NAME);
    }

    /**
     * @param id the id to set
     */
    public void setId(String id) {
        byte[] buf = SocketCommon.convertStringToBytes(id, id.length());
        this.id = buf;
    }

    /**
     * @return the Destination Address
     */
    public String getDestAddr() {
        StringBuilder sb = new StringBuilder();
        sb.append(destAddr[0]);
        sb.append(".");
        sb.append(destAddr[1]);
        sb.append(".");
        sb.append(destAddr[2]);
        sb.append(".");
        sb.append(destAddr[3]);
        return sb.toString();
    }

    /**
     * @param destAddr the destAddr to set
     */
    public void setDestAddr(String destAddr) {
        byte[] buf = SocketCommon.convertIpStringToBytes(destAddr);
        this.destAddr = buf;
    }

    /**
     * @return the Source Address
     */
    public String getSrcAddr() {
        StringBuilder sb = new StringBuilder();
        sb.append(srcAddr[0]);
        sb.append(".");
        sb.append(srcAddr[1]);
        sb.append(".");
        sb.append(srcAddr[2]);
        sb.append(".");
        sb.append(srcAddr[3]);
        return sb.toString();
    }

    /**
     * @param srcAddr the srcAddr to set
     */
    public void setSrcAddr(String srcAddr) {
        byte[] buf = SocketCommon.convertIpStringToBytes(srcAddr);
        this.srcAddr = buf;
    }

    /**
     * @return the Destination AppId
     */
    public AppId getDestAppId() {
        return SocketCommon.convertBytesToAppId(destAppId);
    }

    /**
     * @param destAppId the destAppId to set
     */
    public void setDestAppId(AppId destAppId) {
        byte[] buf = SocketCommon.convertAppIdToBytes(destAppId);
        this.destAppId = buf;
    }

    /**
     * @return the Source AppId
     */
    public AppId getSrcAppId() {
        return SocketCommon.convertBytesToAppId(srcAppId);
    }

    /**
     * @param srcAppId the Source AppId to set
     */
    public void setSrcAppId(AppId srcAppId) {
        byte[] buf = SocketCommon.convertAppIdToBytes(srcAppId);
        this.srcAppId = buf;
    }

    /**
     * @return Common Data size
     */
    public int getCommonSize() {
        return 0;
    }

    /**
     * @param commonSize the Common Data Size to set
     */
    public void setCommonSize(int commonSize) {
        short sbuf = (short) commonSize;
        byte[] buf = SocketCommon.convertShortToBytes(sbuf);
        this.commonSize = buf;
    }

    /**
     * @return the Main Data Size
     */
    public int getMainSize() {
        return 0;
    }

    /**
     * @param mainSize the Main Data Size to set
     */
    public void setMainSize(int mainSize) {
        byte[] buf = SocketCommon.convertIntToBytes(mainSize);
        this.mainSize = buf;
    }

    /**
     * @return the Command Type (0 or 4 or 8)
     */
    public int getCommandType() {
        int cmdNo = SocketCommon.convertBytesToInt(command);
        cmdNo = cmdNo >> 20;
        cmdNo = cmdNo & 0x0F;
        return cmdNo;
    }

    /**
     * @return the command
     */
    public int getCommand() {
        int cmdNo = SocketCommon.convertBytesToInt(command);
        cmdNo = cmdNo & 0x0FFFFF;
        return cmdNo;
    }

    /**
     * @param command the command to set
     */
    public void setCommand(int command) {
        byte[] buf = SocketCommon.convertIntToBytes(command);
        this.command = buf;
    }

    /**
     * @return the sequenceId
     */
    public String getSequenceId() {
        String str = SocketCommon.convertBytesToString(sequenceId);
        if (str.length() > 18) {
            str = str.substring(0, 18);
        }
        return str;
    }

    /**
     * @param sequenceId the sequenceId to set
     */
    public void setSequenceId(String sequenceId) {
        byte[] buf = SocketCommon.convertStringToBytes(sequenceId, sequenceId.length());
        this.sequenceId = buf;
    }

    /**
     * @return the Header Bytes Array
     */
    public byte[] getHeaderBytes() {
        return null;
    }

    @Override
    public void formatTo(Formatter formatter, int flags, int width, int precision) {

        String id = SocketCommon.convertBytesToString(this.id);
        String seqId = this.getSequenceId();
        int cmdType = this.getCommandType();
        int cmdNo = this.getCommand();

        Appendable a = formatter.out();
        try {
            a.append(id);
            a.append("-");
            a.append(seqId);
            a.append("-");
            a.append(Integer.toString(cmdType));
            a.append(Integer.toString(cmdNo));
        } catch (IOException e) {
            e.printStackTrace();
        }
    }
}
