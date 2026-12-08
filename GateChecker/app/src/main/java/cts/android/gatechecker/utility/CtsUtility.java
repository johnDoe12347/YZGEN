package cts.android.gatechecker.utility;

import android.content.Context;

public final class CtsUtility {

    /**
     * ヤードレーン・ベイ文字列の正当性をチェックします
     *
     * @param laneBay
     * @return
     */
    public static boolean CheckYardLaneBayValid(String laneBay) {
        if (null == laneBay || laneBay.length() != 3) {
            return false;
        }
        return laneBay.matches("[A-Za-z]\\d{2}");
    }

    public static int dpToPx(Context context, float dp) {
        float density = context.getResources().getDisplayMetrics().density;
        return Math.round(dp * density);
    }

    public static int pxToDp(Context context, float px) {
        float density = context.getResources().getDisplayMetrics().density;
        return Math.round(px / density);
    }
}
