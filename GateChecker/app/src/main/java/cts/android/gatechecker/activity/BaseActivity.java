package cts.android.gatechecker.activity;

import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.res.Resources;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;
import android.os.Bundle;
import android.text.InputType;
import android.view.Display;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.WindowManager;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.log.Logger;
import cts.android.gatechecker.main.MainControl;
import cts.android.gatechecker.main.ReceiveMessageAdapter;
import cts.android.gatechecker.utility.Utility;

public abstract class BaseActivity extends AppCompatActivity {
    protected static final int RESULT_ERROR = 999;

    // Activity Code
    protected static final int CONFIG_ACTIVITY = 0;
    protected static final int SELECT_WORK__ACTIVITY = 1;
    protected static final int POWERE_CHECK_ACTIVITY = 2;
    protected static final int SEARCH_CONTAINER_ACTIVITY = 3;

    // Extra Name
    protected static final String NAME_WORK_DATA = "workdata";
    protected static final String LOCATION_DATA = "locationData";
    protected static final String NAME_MODE = "mode";
    protected static final String SELECTED_GATE_KEY = "SELECTEDGATE";
    protected static final int SCREEN_MONITORING_RESULT_OK = 7;
    // Dialog
    protected static final int DIALOG_CONFIRM_EXIT = 0;
    protected static final int DIALOG_CONFIRM_LOGOUT = 1;
    protected static final int DIALOG_CONFIRM_FORCE_LOGOUT = 2;
    protected static final int DIALOG_CONFIRM_RELOAD = 3;
    protected static final int DIALOG_CONFIRM_RECONNECT_WIFI = 4;
    protected static final int DIALOG_NOTIFY_RECONNECT_WIFI = 5;
    protected static final int DIALOG_INPUT_PASSWORD = 6;
    protected static final int DIALOG_CONFIRM_PLUG_ON = 7;
    protected static final int DIALOG_NOTIFY_NO_SEARCH_CONTAINER = 8;
    protected static final int DIALOG_CONFIRM_WIFISIGNAL_LEVEL = 9;
    protected static final int DIALOG_NOTIFY_WIFISIGNAL_LEVEL = 10;

    // 処理モード
    protected static final String WORK_MODE_NORMAL = "Normal";
    protected static final String WORK_SPEC_CONTAINER_PLUG_ON = "Specify Container Plug On";
    protected static final String WORK_SPEC_CONTAINER_PLUG_OFF = "Specify Container Plug Off";
    private static Toast toast = null;
    protected boolean isDemoMode = false;    //デモ実行用
    protected MainControl mc = null;
    protected Logger log = null;
    protected ConfigurationManager config = null;
    protected ReceiveMessageAdapter adapter = null;
    /**
     * 最前面フラグ
     * true:自分が最前面にいる
     */
    protected boolean isForeground = false;

    private static long lastCheckTime = 0;

    /**
     * コンストラクタ
     */
    public BaseActivity() {
        mc = MainControl.getInstance();
        log = Logger.getInstance();
    }

    protected abstract Button getBackButton();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        try {
            //スリープをOFFにする
            Utility.SetKeepScreen(this, true);
        } catch (Exception ex) {
            log.errorLog(ex);
        }

        //バージョン情報取得
        String versionName = Utility.getVersionName(this);

        Resources r = getResources();
        setTitle(String.format("%s - Version %s", r.getString(R.string.app_name), versionName));
    }

    @Override
    protected void onDestroy() {
        if (null != adapter) {
            mc.removeOnReceiveMessageListener(adapter);
        }
        if (null != toast) {
            try {
                toast.cancel();
            } catch (Exception e) {
                log.errorLog(e);
            }
            toast = null;
        }
        super.onDestroy();
    }

    @Override
    protected void onResume() {
        super.onResume();
        isForeground = true;

        checkDateChangeAndUpload();
    }

    @Override
    protected void onPause() {
        super.onPause();
        isForeground = false;
        cancelMessage();
    }

    private void checkDateChangeAndUpload() {
        try {
            long now = System.currentTimeMillis();

            // Prevent too frequent calls (5 sec)
            if (now - lastCheckTime < 5000) return;
            lastCheckTime = now;

            String today = new SimpleDateFormat("yyyyMMdd", Locale.getDefault())
                    .format(new Date());

            SharedPreferences prefs = getSharedPreferences("APP_PREF", MODE_PRIVATE);
            String lastDate = prefs.getString("LAST_DATE", "");

            if (!today.equals(lastDate)) {
                log.writeLog("Date changed → Start FTP Upload");

                startLogUpload();

                prefs.edit().putString("LAST_DATE", today).apply();
            }

        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    private void startLogUpload() {
        try {
            Intent intent = new Intent();
            intent.setClassName("cts.android.reefercheckerftp", "cts.android.reefercheckerftp.FTPClientActivity");
            intent.putExtra("FTPClientMode", 1);
            intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_EXCLUDE_FROM_RECENTS);  // Clears task stack
            startActivity(intent);
        } catch (Exception ex) {
        }
    }

    /**
     * Toastを表示します
     *
     * @param s メッセージ
     */
    protected void showMessage(String s) {
        showMessage(s, Toast.LENGTH_LONG);
    }


    /**
     * Toastを表示します
     *
     * @param s          メッセージ
     * @param showLength 表示時間
     */
    protected void showMessage(String s, int showLength) {
        if (null != toast) {
            //一旦キャンセル
            //cancelMessage();

            toast.setText(s);
        } else {
            toast = Toast.makeText(getApplicationContext(), s, showLength);
            toast.setGravity(Gravity.CENTER, 0, 0);
        }

        try {

            toast.show();
        } catch (Exception e) {
            log.errorLog(e);
        }
        if (null != log) {
            log.writeLog(s);
        }
    }

    /**
     * Toastの表示をキャンセルします
     */
    private void cancelMessage() {
        if (null == toast) {
            return;
        }
        try {
            toast.cancel();
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    /**
     * ディスプレイサイズを取得する
     *
     * @return
     */
    protected WindowSize getWindowSize() {
        WindowSize windowSize = new WindowSize();
        return windowSize;
    }

    /**
     * 現在の無線強度をログに出力します
     *
     * @return
     */
    protected void checkWifiInfo() {
        try {
            log.writeLog(getWifiInfoLine());
        } catch (Exception ex) {
            log.errorLog(ex);
        }
    }

    protected String getWifiInfoLine() {
        StringBuilder sb = new StringBuilder();
        try {
            WifiManager manager = (WifiManager) getApplicationContext().getSystemService(WIFI_SERVICE);
            WifiInfo info = manager.getConnectionInfo();

            sb.append(String.format("[SSID:%s]", info.getSSID()));
            sb.append(String.format("[BSSID:%s]", info.getBSSID()));
            sb.append(String.format("[NetworkId:%d]", info.getNetworkId()));
            // IPアドレスを取得
            int ipAdr = info.getIpAddress();
            String sIP = String.format("[IP Adrress:%02d.%02d.%02d.%02d]",
                    (ipAdr >> 0) & 0xff, (ipAdr >> 8) & 0xff, (ipAdr >> 16) & 0xff, (ipAdr >> 24) & 0xff);
            sb.append(sIP);
            sb.append(String.format("[MacAddress:%s]", info.getMacAddress()));

            android.net.wifi.SupplicantState state = info.getSupplicantState();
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
            sb.append("[");
            sb.append(String.format(getResources().getString(R.string.WifiSignalLevel), rssi, level));
            sb.append("]");
        } catch (Exception ex) {
            log.errorLog(ex);
            sb.append("[Error]");
        }
        return sb.toString();
    }

    /**
     * 現在の無線強度を取得します
     *
     * @return 信号レベルを（最弱：0～最強：4）の数値で返す。エラー発生時は-1を返す。
     */
    protected int getWifiSignalLevel() {
        try {
            WifiManager manager = (WifiManager) getApplicationContext().getSystemService(WIFI_SERVICE);
            WifiInfo info = manager.getConnectionInfo();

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
     * 信号レベルを文字に変換します
     *
     * @return 信号レベルを文字（無、弱、中、強）に変換して返す。
     */
    protected String getWifiSignalLevelStr(int level) {
        String msg = "";
        if (level <= 0) {
            msg = getResources().getString(R.string.LevelNone);
        } else if (level <= 1) {
            msg = getResources().getString(R.string.LevelLow);
        } else if (level <= 3) {
            msg = getResources().getString(R.string.LevelMiddle);
        } else {
            msg = getResources().getString(R.string.LevelHi);
        }
        return msg;
    }

    /**
     * CTSの作業タイプコードをRCの作業タイプコードに変換します
     *
     * @return RCの作業タイプコード（SO,SI,FO,FI,DS,LD）
     */
    protected String getworkTypeCtsToRc(String opeKind) {
        if ("RS".equals(opeKind)
                || "BS".equals(opeKind)) {
            return "SO";
        } else if ("SO".equals(opeKind)) {
            return "SO";
        } else if ("SI".equals(opeKind)) {
            return "SI";
        } else if ("DS".equals(opeKind)
                || "SD".equals(opeKind)) {
            return "DS";
        } else if ("LD".equals(opeKind)
                || "SL".equals(opeKind)) {
            return "LD";
        } else if ("VO".equals(opeKind)
                || "PO".equals(opeKind)
                || "EO".equals(opeKind)
                || "IO".equals(opeKind)
                || "CO".equals(opeKind)) {
            return "FO";
        } else if ("VI".equals(opeKind)
                || "PI".equals(opeKind)
                || "EI".equals(opeKind)
                || "II".equals(opeKind)
                || "CI".equals(opeKind)) {
            return "FI";
        }
        return "";
    }

    /**
     * 作業対象の作業か判断します
     *
     * @return 作業対象の作業ならtrue
     */
    protected boolean isTargetWork(String opeKind) {
        String wkType = getworkTypeCtsToRc(opeKind);

        // FO
        if (config.isReceiveFO() && wkType.equals("FO")) {
            return true;
        }
        // LD
        if (config.isReceiveLD() && wkType.equals("LD")) {
            return true;
        }
        // SO
        if (config.isReceiveSO() && wkType.equals("SO")) {
            return true;
        }
        // FI
        if (config.isReceiveFI() && wkType.equals("FI")) {
            return true;
        }
        // DS
        if (config.isReceiveDS() && wkType.equals("DS")) {
            return true;
        }
        // SI
        if (config.isReceiveSI() && wkType.equals("SI")) {
            return true;
        }
        return false;
    }

    public void disableSoftInputKeyboard(EditText editText) {
        editText.setShowSoftInputOnFocus(false);
        editText.setInputType(InputType.TYPE_TEXT_FLAG_NO_SUGGESTIONS);
        editText.setSingleLine(false);
    }

    public void disableSoftInputKeyboard(TextView textView) {
        textView.setShowSoftInputOnFocus(false);
    }

    @Override
    public void onBackPressed() {
        // Disable Back
    }

    @Override
    public boolean dispatchKeyEvent(KeyEvent event) {
        int keyAction = event.getAction();
        int keyCode = event.getKeyCode();

        boolean isBackClick = (keyCode == KeyEvent.KEYCODE_F1 || keyCode == KeyEvent.KEYCODE_F4 || keyCode == KeyEvent.KEYCODE_DPAD_LEFT
                || keyCode == KeyEvent.KEYCODE_DPAD_RIGHT) && keyAction == KeyEvent.ACTION_DOWN;

        if (isBackClick) {
            Button backButton = getBackButton();

            if (backButton != null) {
                backButton.performClick();
            }
            return true;
        }
        return super.dispatchKeyEvent(event);
    }

    /**
     * ディスプレイサイズクラス
     */
    protected class WindowSize {

        int width = 0;
        int height = 0;

        public WindowSize() {
            WindowManager wm = (WindowManager) getSystemService(Context.WINDOW_SERVICE);
            Display display = wm.getDefaultDisplay();
            width = display.getWidth();
            height = display.getHeight();
        }

        /**
         * @return width
         */
        public int getWidth() {
            return width;
        }

        /**
         * @param width セットする width
         */
        public void setWidth(int width) {
            this.width = width;
        }

        /**
         * @return height
         */
        public int getHeight() {
            return height;
        }

        /**
         * @param height セットする height
         */
        public void setHeight(int height) {
            this.height = height;
        }
    }
}

