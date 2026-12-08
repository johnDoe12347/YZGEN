package cts.android.gatechecker.socket.message;

import cts.android.gatechecker.socket.SocketCommon;

/**
 * 応答メッセージ基底クラス
 */
public class ConfMessageBase extends SocketMessageBase {

//	private byte[] result = new byte[MessageLength.CONF_RESULT];	//結果
//	private byte[] module = new byte[MessageLength.CONF_MODULE];	//モジュール
//	private byte[] code = new byte[MessageLength.CONF_CODE];		//エラーコード

    protected int length = 0;
    private byte[] result = new byte[MessageLength.CONF_RESULT];    //結果
    private byte[] errorCd = new byte[MessageLength.ERROR_CD];

    public ConfMessageBase() {
        result = SocketCommon.convertStringToBytes("0", result.length);
        errorCd = SocketCommon.convertStringToBytes("0000000", errorCd.length);
    }

    /**
     * Constructor
     *
     * @param data Receive Data
     */
    public ConfMessageBase(byte[] data) {
        int index = 0;
        index = SocketCommon.copyByteArray(data, index, result);
        index = SocketCommon.copyByteArray(data, index, errorCd);
        this.length = index;
    }

    /**
     * エラーコード(Module + Code)を取得します
     *
     * @return
     */
    public int getErrorCode() {
//        String errStr = getModuleString() + getCodeString();
        String errStr = getCodeString();
        return Integer.parseInt(errStr);
    }

    /**
     * エラーコードをセットする
     *
     * @param errorCode : Module(1) + ErrorCode(6)
     */
    public void setErrorCode(int errorCode) {
        String tmp = String.valueOf(errorCode);
        tmp = "1" + tmp;
        byte[] codeTmp = SocketCommon.convertStringToBytes(tmp, MessageLength.CONF_RESULT + MessageLength.CONF_MODULE + MessageLength.CONF_CODE);
        int index = 0;
        index = SocketCommon.copyByteArray(codeTmp, index, result);
        index = SocketCommon.copyByteArray(codeTmp, index, errorCd);
        this.length = index;
    }

    /**
     * エラーコード(Module + Code)を取得します
     *
     * @return
     */
    public String getErrorCodeString() {
        //String errStr = getModuleString() + getCodeString();
        String errStr = getCodeString();
        return errStr;
    }

    /**
     * バイト配列データを取得する
     *
     * @return
     */
    public byte[] getBytes() {
        byte[] buf = new byte[MessageLength.CONF_RESULT + MessageLength.CONF_MODULE + MessageLength.CONF_CODE];
        int index = 0;
        index = SocketCommon.copyByteArray(this.result, buf, index);
//        index = SocketCommon.copyByteArray(this.module, buf, index);
        index = SocketCommon.copyByteArray(this.errorCd, buf, index);
        return buf;
    }

    /**
     * @return true:Conf succeeded
     */
    public boolean isSuccess() {
        if (null == result
                || result.length == 0) {
            return false;
        }
        if ((char) result[0] == '0') {
            return true;
        }
        return false;
    }

    /**
     * @return the result
     */
    public String getResultString() {
        return SocketCommon.convertBytesToString(result);
    }

    /**
     * @return the result
     */
    public int getResultValue() {
        String str = getResultString();
        int ret = 0;
        try {
            ret = Integer.parseInt(str);
        } catch (Exception e) {
            e.printStackTrace();
        }
        return ret;
    }

    /**
     * @return the result
     */
    public byte[] getResult() {
        return result;
    }

    /**
     * @param result the result to set
     */
    public void setResult(byte[] result) {
        this.result = result;
    }


    /**
     * @return the module
     */
//    public String getModuleString() {
//        return SocketCommon.convertBytesToString(module);
//    }

    /**
     * @return the module
     */
    public int getModuleValue() {
        String str = getCodeString();
        int ret = 0;
        try {
            ret = Integer.parseInt(str);
        } catch (Exception e) {
            e.printStackTrace();
        }
        return ret;
    }

    /**
     * @return the module
     */
//    public byte[] getModule() {
//        return module;
//    }

    /**
     * @param module the module to set
     */
//    public void setModule(byte[] module) {
//        this.module = module;
//    }

    /**
     * @return the code
     */
    public String getCodeString() {
        return SocketCommon.convertBytesToString(errorCd);
    }

    /**
     * @return the code
     */
    public int getCodeValue() {
        String str = getCodeString();
        int ret = 0;
        try {
            ret = Integer.parseInt(str);
        } catch (Exception e) {
            e.printStackTrace();
        }
        return ret;
    }

    /**
     * @return the code
     */
    public byte[] getCode() {
        return errorCd;
    }

    /**
     * @param code the code to set
     */
    public void setCode(byte[] code) {
        this.errorCd = code;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(getResultString());
//        sb.append(getModuleString());
        sb.append(getCodeString());
        return sb.toString();
    }
}
