package cts.android.gatechecker.socket;

import android.content.Context;
import android.net.wifi.SupplicantState;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;

import cts.android.gatechecker.log.Logger;
import cts.android.gatechecker.socket.message.ConfMessageBase;

import java.io.UnsupportedEncodingException;
import java.net.InetAddress;
import java.net.NetworkInterface;
import java.net.SocketException;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Enumeration;


/**
 * ソケット共通処理クラス
 */
public class SocketCommon {

    /**
     * 受信バッファサイズ
     */
    public static final int BUFFER_SIZE = 2048;

    /**
     * 電文エンコーディングタイプ
     */
    public static final String CHARACTER_SET_NAME = "shift-jis";

    private static String sequenceId = null;
    private static int sequenceCount = 0;
    private static Object syncObj = new Object();

    private static Logger log = Logger.getInstance();

    /**
     * シーケンスIDを作成する
     *
     * @param id   : アプリケーションID
     * @param type : ヘッダー種別
     * @return
     */
    public static String createSequenceId(AppId id, HeaderType type) {
        StringBuilder sb = new StringBuilder();
        sb.ensureCapacity(30);
        try {
            synchronized (syncObj) {
                String seqDate = "";
                seqDate = getCurrentDateString("yyyyMMddHHmmss");
                if (null != sequenceId
                        && seqDate.compareTo(sequenceId) == 0) {
                    sequenceCount++;
                    if (sequenceCount > 999) {
                        sequenceCount = 0;
                    }
                } else {
                    sequenceCount = 0;
                    sequenceId = seqDate;
                }

                sb.append(getHeaderString(id));
                sb.append(seqDate);
                sb.append(String.format("%1$03d", sequenceCount));
                if (type == HeaderType.CTSHeader) {
                    sb.append("0000");    //Sequence No
                    sb.append("0");        //Continue Flag
                    sb.append("0000");    //Host Sequence
                    sb.append("000");    //Reserve
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
        return sb.toString();
    }

    /**
     * Get Current Date String
     *
     * @param format
     * @return
     */
    public static String getCurrentDateString(String format) {
        Date dt = new Date();
        SimpleDateFormat sdf = new SimpleDateFormat(format);
        return sdf.format(dt);
    }

    /**
     * Get Sequence Header String
     *
     * @param id Application ID
     * @return
     */
    public static String getHeaderString(AppId id) {
        switch (id) {
            case APPL_YO:
                return "I";
            case APPL_YOS:
                return "G";
            case APPL_YP:
            case APPL_VANYP:
                return "P";
            case APPL_TGS:
            case APPL_CLK:
            case APPL_GCK:
                return "Z";
            case APPL_CPC:
            case APPL_TC:
            case APPL_TL:
                return "T";
            case APPL_SV:
            case APPL_TV:
            case APPL_RC:
            case APPL_YC:
            case APPL_FO:
            case APPL_DLC:
                return "H";
            case APPL_WD:
                return "W";
            case APPL_DC:
                return "D";
            case APPL_AA:
                return "A";
            default:
                return "G";
        }
    }

    /**
     * アプリケーションIDに紐付く識別IDを取得する (YARD_MSG or CPC_MSG or HDT_MSG)
     *
     * @param id アプリケーションID
     * @return 識別ID
     */
    public static String getSystemId(AppId id) {
        switch (id) {
            case APPL_YO:
            case APPL_YOS:
            case APPL_YP:
            case APPL_VANYP:
            case APPL_TGS:
            case APPL_CLK:
            case APPL_GCK:
            case APPL_WD:
            case APPL_DC:
            case APPL_AA:
                return "YARD_MSG";
            case APPL_CPC:
            case APPL_TC:
            case APPL_TL:
                return "CPC_MSG";
            case APPL_SV:
            case APPL_TV:
            case APPL_RC:
            case APPL_YC:
            case APPL_FO:
            case APPL_DLC:
                return "HDT_MSG";
            default:
                return "YARD_MSG";
        }
    }

    /**
     * バイト配列をアプリケーションIDに変換する
     *
     * @param AppIdBytes
     * @return
     */
    public static AppId convertBytesToAppId(byte[] AppIdBytes) {
        AppId id = null;
        short idNum = convertBytesToShort(AppIdBytes);

        switch (idNum) {
            case 0x100:
                id = AppId.APPL_YO;
                break;
            case 0x200:
                id = AppId.APPL_DB;
                break;
            case 0x300:
                id = AppId.APPL_HGW;
                break;
            case 0x400:
                id = AppId.APPL_AA;
                break;
            case 0x401:
                id = AppId.APPL_WD;
                break;
            case 0x500:
                id = AppId.APPL_DC;
                break;
            case 0x600:
                id = AppId.APPL_YOS;
                break;
            case 0x601:
                id = AppId.APPL_FO;
                break;
            case 0x602:
                id = AppId.APPL_TV;
                break;
            case 0x603:
                id = AppId.APPL_SV;
                break;
            case 0x604:
                id = AppId.APPL_RC;
                break;
            case 0x605:
                id = AppId.APPL_YC;
                break;
            case 0x606:
                id = AppId.APPL_CPC;
                break;
            case 0x607:
                id = AppId.APPL_TC;
                break;
            case 0x608:
                id = AppId.APPL_TL;
                break;
            case 0x700:
                id = AppId.APPL_VP;
                break;
            case 0x800:
                id = AppId.APPL_YP;
                break;
            case 0x801:
                id = AppId.APPL_VANYP;
                break;
            case 0xA00:
                id = AppId.APPL_TGS;
                break;
            case 0xA02:
                id = AppId.APPL_CLK;
                break;
            case 0xA03:
                id = AppId.APPL_GCK;
                break;
            case 0xB00:
                id = AppId.APPL_DLC;
                break;
            case 0xC00:
                id = AppId.APPL_CM;
                break;
            default:
                id = AppId.APPL_YOS;
                break;
        }

        return id;
    }

    /**
     * アプリケーションIDをバイト配列に変換する
     *
     * @param target
     * @return
     */
    public static byte[] convertAppIdToBytes(AppId target) {
        short id = (short) target.getValue();
        return convertShortToBytes(id);
    }

    /**
     * バイト配列をInteger型に変換する(リトルエンディアン固定)
     *
     * @param target Target Byte Array
     * @return
     */
    public static int convertBytesToInt(byte[] target) {
        byte[] buf = null;
        int ret = 0;
        if (target.length < 4) {
            buf = new byte[4];
            copyByteArray(target, buf, 0);
        } else {
            buf = target;
        }
        ByteBuffer bf = ByteBuffer.wrap(buf).order(ByteOrder.LITTLE_ENDIAN);
        ret = bf.getInt();
        return ret;
    }

    /**
     * Integer型をバイト配列に変換する(リトルエンディアン固定)
     *
     * @param target
     * @return
     */
    public static byte[] convertIntToBytes(int target) {
        byte[] buf = new byte[4];
        buf[0] = (byte) (target & 0xff);
        buf[1] = (byte) (target >>> 8);
        buf[2] = (byte) (target >>> 16);
        buf[3] = (byte) (target >>> 24);
        return buf;
    }

    /**
     * バイト配列をShort型に変換する(リトルエンディアン固定)
     *
     * @param target
     * @return
     */
    public static short convertBytesToShort(byte[] target) {
        ByteBuffer bf = ByteBuffer.wrap(target).order(ByteOrder.LITTLE_ENDIAN);
        return bf.getShort();
    }

    /**
     * Short型をバイト配列に変換する(リトルエンディアン固定)
     *
     * @param target
     * @return
     */
    public static byte[] convertShortToBytes(short target) {
        byte[] buf = new byte[2];
        buf[0] = (byte) (target >>> 0);
        buf[1] = (byte) (target >>> 8);
        return buf;
    }

    /**
     * バイト配列をString型に変換する
     *
     * @param target
     * @return
     */
    public static String convertBytesToString(byte[] target) {
        return convertBytesToString(target, CHARACTER_SET_NAME);
    }

    /**
     * バイト配列をString型に変換する
     *
     * @param target      Byte Array
     * @param charsetName
     * @return
     */
    public static String convertBytesToString(byte[] target, String charsetName) {
        String str = "";
        try {
            str = new String(target, charsetName);
        } catch (UnsupportedEncodingException e) {
            log.errorLog(e);
        }
        return str;
    }

    /**
     * String型をバイト配列に変換する
     *
     * @param target
     * @return
     */
    public static byte[] convertStringToBytes(String target) {
        return convertStringToBytes(target, CHARACTER_SET_NAME, 0);
    }

    /**
     * String型をバイト配列に変換する
     *
     * @param target
     * @param length
     * @return
     */
    public static byte[] convertStringToBytes(String target, int length) {
        return convertStringToBytes(target, CHARACTER_SET_NAME, length);
    }

    /**
     * String型をバイト配列に変換する
     *
     * @param target
     * @param charsetName
     * @return
     */
    public static byte[] convertStringToBytes(String target, String charsetName, int length) {
        byte[] bt = null;
        try {
            bt = target.getBytes(charsetName);
            if (length > 0) {
                byte[] buf = new byte[length];
                initByteArray(buf, ' ');
                copyByteArray(bt, buf, 0);
                bt = buf;
            }
        } catch (UnsupportedEncodingException e) {
            log.errorLog(e);
        }
        return bt;
    }

    /**
     * String型をInteger型に変換する
     *
     * @param val 変換対象
     * @return
     */
    public static int convertStringToInt(String val) {
        return convertStringToInt(val, 0);
    }

    /**
     * String型をInteger型に変換する
     *
     * @param val    変換対象
     * @param defVal 変換に失敗した場合のデフォルト値
     * @return
     */
    private static int convertStringToInt(String val, int defVal) {
        try {
            return Integer.parseInt(val);
        } catch (Exception e) {
            return defVal;
        }
    }

    /**
     * IPv4文字列をバイト配列に変換する
     * IpString format : "00.00.00.00"
     *
     * @param target
     * @return
     */
    public static byte[] convertIpStringToBytes(String target) {
        byte[] bt = new byte[]{0, 0, 0, 0};
        if (null == target
                || target.length() == 0) {
            return bt;
        }
        String[] strArray = target.split("\\.");
        if (strArray.length >= 1) {
            bt[0] = convertIntToBytes(Integer.parseInt(strArray[0]))[0];
        }
        if (strArray.length >= 2) {
            bt[1] = convertIntToBytes(Integer.parseInt(strArray[1]))[0];
        }
        if (strArray.length >= 3) {
            bt[2] = convertIntToBytes(Integer.parseInt(strArray[2]))[0];
        }
        if (strArray.length >= 4) {
            bt[3] = convertIntToBytes(Integer.parseInt(strArray[3]))[0];
        }
        return bt;
    }

    /**
     * String型のバイト長を取得する
     *
     * @param target
     * @return
     */
    public static int getStringBytesLength(String target) {
        int ret = 0;
        try {
            ret = target.getBytes(CHARACTER_SET_NAME).length;
        } catch (UnsupportedEncodingException e) {
            log.errorLog(e);
        }
        return ret;
    }

    /**
     * バイト配列をコピーする
     *
     * @param source      Copy Source
     * @param sourceIndex Copy Source Position
     * @param dest        Copy Destination
     * @return sourceIndex + destLength
     */
    public static int copyByteArray(byte[] source, int sourceIndex, byte[] dest) {
        int length = dest.length;
        if ((source.length - sourceIndex) < length) {
            length = source.length - sourceIndex;
            if (length < 0) {
                length = 0;
            }
        }
        if (length > 0) {
            System.arraycopy(source, sourceIndex, dest, 0, length);
        }
        return sourceIndex + dest.length;
    }

    /**
     * バイト配列をコピーする
     *
     * @param source    Copy Source
     * @param destIndex Copy Destination Position
     * @param dest      Copy Destination
     * @return destIndex + sourceLength
     */
    public static int copyByteArray(byte[] source, byte[] dest, int destIndex) {
        int length = source.length;
        if (length > dest.length - destIndex) {
            length = dest.length - destIndex;
            if (length < 0) {
                length = 0;
            }
        }
        if (length > 0) {
            System.arraycopy(source, 0, dest, destIndex, length);
        }
        return destIndex + source.length;
    }

    /**
     * バイト配列を指定のcharで初期化する
     *
     * @param target
     * @param value
     */
    public static void initByteArray(byte[] target, char value) {
        if (null == target) {
            return;
        }
        for (int i = 0; i < target.length; i++) {
            target[i] = (byte) value;
        }
    }

    /**
     * 文字列を指定の長さになるまで右埋めする
     *
     * @param target
     * @param length
     * @param addChar
     * @return
     */
    public static String padRight(String target, int length, String addChar) {
        return adjustStringLength(target, length, addChar, true);
    }

    /**
     * 文字列を指定の長さになるまで左埋めする
     *
     * @param target
     * @param length
     * @param addChar
     * @return
     */
    public static String padLet(String target, int length, String addChar) {
        return adjustStringLength(target, length, addChar, false);
    }

    /**
     * 文字列の長さを調整する
     *
     * @param target
     * @param length
     * @param addChar
     * @param padRight
     * @return
     */
    private static String adjustStringLength(String target, int length, String addChar, boolean padRight) {
        String ret = target;
        String add = addChar;
        if (null == ret) {
            ret = "";
        }
        if (null == addChar) {
            addChar = " ";
        }
        StringBuffer b = new StringBuffer(ret);
        while (length > b.length()) {
            if (padRight) {
                b.append(add);
            } else {
                int sum = b.length() + add.length();
                if (sum > length) {
                    add = add.substring(0, add.length() - (sum - length));
                }
                b.insert(0, add);
            }
        }
        ret = b.toString();
        if (length < ret.length()) {
            ret = ret.substring(0, length);
        }
        return ret;
    }

    /**
     * ローカルIPアドレスを取得します
     *
     * @return
     */
    public static String getLocalIp() {
        String ret = "127.0.0.0";
        try {
            Enumeration<NetworkInterface> interfaces = NetworkInterface.getNetworkInterfaces();
            while (interfaces.hasMoreElements()) {
                NetworkInterface ni = interfaces.nextElement();
                Enumeration<InetAddress> addresses = ni.getInetAddresses();
                while (addresses.hasMoreElements()) {
                    InetAddress addr = addresses.nextElement();
                    String addrStr = addr.getHostAddress();
                    if ("127.0.0.1".equals(addrStr)) {
                        //使わない
                        log.writeLog(String.format("No Use:%s", addrStr));

                    } else if ("0.0.0.0".equals(addrStr)) {
                        //使わない
                        log.writeLog(String.format("No Use:%s", addrStr));

                    } else {
                        String[] arr = addrStr.split("\\.");
                        if (null == arr
                                || arr.length < 4) {
                            //使わない
                            log.writeLog(String.format("No Use:%s", addrStr));
                        } else {
                            log.writeLog(String.format("Use:%s", addrStr));
                            ret = addrStr;
                            if (ni.getDisplayName().indexOf("wlan") != -1) {
                                //無線LANのIPアドレスが見つかった時点で終了
                                log.writeLog(String.format("無線LANのIPアドレスが見つかったため[IP:%s]で確定", ret));
//								String s = String.format("無線LANのIPアドレスが見つかったため[IP:%s]で確定", ret);
//								byte[] bytes2 = s.getBytes(Charset.forName("shift-jis"));
//								log.writeLog(new String(bytes2));
//								log.writeLog(String.format("無線LANのIPアドレスが見つかったため[IP:%s]で確定", ret));
//								s="あああ ";
//								bytes2 = s.getBytes(Charset.forName("shift-jis"));
//								StringBuilder sb2 = new StringBuilder(bytes2.length);
//								for (int b : bytes2) {
//									sb2.append(Integer.toHexString(0xff & b));
//									sb2.append(",");
//								}
//								log.writeLog(String.format("%d", bytes2.length));
//								log.writeLog(sb2.toString());
//								log.writeLog(new String(bytes2));
//								log.writeLog(s);
                                return ret;
                            }
                        }
                    }
                }
            }
        } catch (SocketException e) {
            log.errorLog(e);
        }
        return ret;
    }

    /**
     * Wi-Fiの状態を変更します
     *
     * @param context
     * @param enabled
     */
    public static void setWifiEnabled(Context context, boolean enabled) {
        WifiManager wm = (WifiManager) context.getSystemService(Context.WIFI_SERVICE);
        boolean wifiEnabled = wm.isWifiEnabled();
        if (wifiEnabled == enabled) {
            //状態が設定値と同じ場合は何もしない
            return;
        }
        wm.setWifiEnabled(enabled);
    }

    /**
     * Wi-Fiの有効・無効状態を取得します
     *
     * @param context
     * @return
     */
    public static boolean getWifiEnabled(Context context) {
        WifiManager wm = (WifiManager) context.getSystemService(Context.WIFI_SERVICE);
        return wm.isWifiEnabled();
    }

    /**
     * 応答電文がタイムアウトかどうかを判定する
     *
     * @param conf
     * @return true:タイムアウトした false:タイムアウトしていない
     */
    public static boolean checkIsTimeout(ConfMessageBase conf) {
        if (null != conf) {
            if (conf.getCodeValue() == ErrorCode.ERR_COMMON_TIMEOUT) {
                return true;
            }
        }
        return false;
    }

    /**
     * 現在の無線強度をログに出力します
     *
     * @return
     */
    public static void checkWifiInfo(Context context) {
        try {
            if (context == null) {
                log.writeLog("[context=null]");
                return;
            }
            WifiManager wm = (WifiManager) context.getSystemService(Context.WIFI_SERVICE);
            WifiInfo info = wm.getConnectionInfo();

            StringBuilder sb = new StringBuilder();
            sb.append(String.format("[SSID:%s]", info.getSSID()));
            sb.append(String.format("[BSSID:%s]", info.getBSSID()));
            sb.append(String.format("[NetworkId:%d]", info.getNetworkId()));
            // IPアドレスを取得
            int ipAdr = info.getIpAddress();
            String sIP = String.format("[IP Adrress:%02d.%02d.%02d.%02d]",
                    (ipAdr >> 0) & 0xff, (ipAdr >> 8) & 0xff, (ipAdr >> 16) & 0xff, (ipAdr >> 24) & 0xff);
            sb.append(sIP);
            sb.append(String.format("[MacAddress:%s]", info.getMacAddress()));

            SupplicantState state = info.getSupplicantState();
            sb.append(String.format("[SupplicantState:%s]", state));
            android.net.NetworkInfo.DetailedState statedet = WifiInfo.getDetailedStateOf(state);
            if (statedet == null) {
                sb.append("[SupplicantState(Detail):null]");
            } else {
                sb.append(String.format("[SupplicantState(Detail):%s]", statedet));
            }
            sb.append(String.format("[LinkSpeed:%d]", info.getLinkSpeed()));

            // 受信信号強度&信号レベルを取得
            int rssi = info.getRssi();
            int level = WifiManager.calculateSignalLevel(rssi, 5);
            sb.append(String.format("[[RSSI : %1$d / Level : %2$d/4]]", rssi, level));
            log.writeLog(sb.toString());

        } catch (Exception ex) {
            log.errorLog(ex);
        }
    }

    /**
     * 現在の無線強度を取得します
     *
     * @return 信号レベルを（最弱：0?最強：4）の数値で返す。エラー発生時は-1を返す。
     */
    public static int getWifiSignalLevel(Context context) {
        try {
            WifiManager wm = (WifiManager) context.getSystemService(Context.WIFI_SERVICE);
            WifiInfo info = wm.getConnectionInfo();

            // 受信信号強度&信号レベルを取得
            int rssi = info.getRssi();
            int level = WifiManager.calculateSignalLevel(rssi, 5);

            // 信号レベルを返す
            return level;
        } catch (Exception ex) {
            log.errorLog(ex);
        }
        return -1;
    }

    /**
     * Wifiが切断状態か取得する
     *
     * @param context
     * @return
     */
    public static boolean isWifiSupplicantStateDisconnected(Context context) {
        try {
            WifiManager wm = (WifiManager) context.getSystemService(Context.WIFI_SERVICE);
            WifiInfo info = wm.getConnectionInfo();
            SupplicantState state = info.getSupplicantState();

            return state.equals(SupplicantState.DISCONNECTED);
        } catch (Exception ex) {
            log.errorLog(ex);
        }
        return false;
    }
}