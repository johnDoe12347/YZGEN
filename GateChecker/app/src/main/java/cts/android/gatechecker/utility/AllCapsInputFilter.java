package cts.android.gatechecker.utility;

import android.text.InputFilter;
import android.text.Spanned;

public class AllCapsInputFilter implements InputFilter {
    @Override
    public CharSequence filter(CharSequence source, int start, int end, Spanned dest, int dstart, int dend) {
        return source.toString().toUpperCase();
    }
}
