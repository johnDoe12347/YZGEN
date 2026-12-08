package cts.android.gatechecker.utility;

import android.Manifest;
import android.app.Activity;
import android.content.Context;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Environment;
import android.view.Window;
import android.view.WindowManager;

import androidx.core.content.ContextCompat;

import cts.android.gatechecker.config.ConfigurationManager;

import java.io.File;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;

enum SortingKey {
    L,
    R,
    T,
    ASC,
}

public final class Utility {
    private static ConfigurationManager config = null;

    /**
     * 現在日時を取得します
     *
     * @return
     */
    public static Date getNow() {
        return Calendar.getInstance().getTime();
    }

    /**
     * 現在日時を指定の書式で取得します
     *
     * @param format 書式指定文字列(例:yyyy/MM/dd)
     * @return
     */
    public static String getNow(String format) {
        Date now = getNow();
        SimpleDateFormat f = new SimpleDateFormat(format);
        return f.format(now);
    }

    /**
     * 指定のDateが現在日付と等しいかを評価します
     *
     * @param targetDt
     * @return
     */
    public static boolean equalsToday(Date targetDt) {

        Calendar now = Calendar.getInstance();
        Calendar target = Calendar.getInstance();
        target.setTime(targetDt);

        return target.get(Calendar.YEAR) == now.get(Calendar.YEAR)
                && target.get(Calendar.DATE) == now.get(Calendar.DATE)
                && target.get(Calendar.MONTH) == now.get(Calendar.MONTH);
    }

    /**
     * 画面のスリープON/OFFを切り替えます
     *
     * @param activity
     * @param keep
     */
    public static void SetKeepScreen(Activity activity, boolean keep) {

        if (null == activity) {
            return;
        }

        Window w = activity.getWindow();
        if (keep) {
            //スリープしない
            w.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);
        } else {
            //スリープする
            w.clearFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);
        }
    }

    /**
     * 指定のActivityに紐づくパッケージのバージョン名を取得します
     *
     * @param activity
     * @return
     */
    public static String getVersionName(Activity activity) {
        PackageInfo pki = getPackageInfo(activity);
        if (null == pki) {
            return "";
        }
        return pki.versionName;
    }

    /**
     * 指定のActivityに紐づくパッケージ情報を取得します
     *
     * @param activity
     * @return
     */
    public static PackageInfo getPackageInfo(Activity activity) {
        try {
            if (null == activity) {
                return null;
            }
            PackageManager pkm = activity.getPackageManager();
            if (null == pkm) {
                return null;
            }
            return pkm.getPackageInfo(activity.getPackageName(), PackageManager.GET_ACTIVITIES);
        } catch (Exception ex) {
            ex.printStackTrace();
        }
        return null;
    }

    public static boolean checkPermission(Context context) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            return Environment.isExternalStorageManager();
        } else {
            int writePermission = ContextCompat.checkSelfPermission(context, Manifest.permission.WRITE_EXTERNAL_STORAGE);
            int readPermission = ContextCompat.checkSelfPermission(context, Manifest.permission.READ_EXTERNAL_STORAGE);

            return writePermission == PackageManager.PERMISSION_GRANTED && readPermission == PackageManager.PERMISSION_GRANTED;
        }
    }

    public static long getVersionCode(Activity activity) {
        PackageInfo pki = getPackageInfo(activity);
        if (null == pki) {
            return -1;
        }

        return pki.getLongVersionCode();
    }

    public static void deleteDirectory(File dir) {
        if (dir.isDirectory()) {
            String[] children = dir.list();
            if (children != null) {
                for (String child : children) {
                    File childFile = new File(dir, child);
                    if (childFile.isDirectory()) {
                        deleteDirectory(childFile);
                    } else {
                        childFile.delete();
                    }
                }
            }
        }
        dir.delete();
    }

    public static boolean isAppUpdated(Activity activity) {
        boolean isAppUpdated = false;
        config = new ConfigurationManager(activity);
        long versionCode = config.getAppVersionCode();
        long currentAppVersionCode = getVersionCode(activity);

        if (versionCode > 0 && currentAppVersionCode > versionCode)
            isAppUpdated = true;

        if (versionCode != currentAppVersionCode)
            config.setAppVersionCode(currentAppVersionCode);

        return isAppUpdated;
    }

}