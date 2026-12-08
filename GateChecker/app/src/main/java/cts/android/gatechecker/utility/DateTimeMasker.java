package cts.android.gatechecker.utility;

import android.text.Editable;
import android.text.TextWatcher;

import java.time.LocalDate;
import java.util.Locale;

public class DateTimeMasker implements TextWatcher {
    private static final int MAX_LENGTH = 8;
    private static final int MIN_LENGTH = 2;
    private static final int[] numberOfDaysEachMonth = new int[]{31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    private String updatedText;
    private boolean editing;

    @Override
    public void beforeTextChanged(CharSequence s, int start, int count, int after) {

    }

    @Override
    public void onTextChanged(CharSequence text, int start, int before, int count) {
        if (text.toString().equals(updatedText) || editing) return;

        String digits = text.toString().replaceAll("\\D", "");
        int length = digits.length();

        if (length <= MIN_LENGTH) {
            updatedText = digits;
            return;
        }

        if (length > MAX_LENGTH) {
            digits = digits.substring(0, MAX_LENGTH);
        }

        if (length <= 4) {
            String month = digits.substring(0, 2);
            int userInputMonth = Integer.parseInt(month);
            int currentYear = LocalDate.now().getYear();
            //check it is not leap year
            if (!((currentYear % 4 == 0 && currentYear % 100 != 0) ||
                    (currentYear % 100 == 0 && currentYear % 400 == 0)))
                numberOfDaysEachMonth[1] = 28;
            if (userInputMonth > 12) return;
            String day = digits.substring(2);
            int userInputDay = Integer.parseInt(day);
            if (userInputDay > 31) return;
            if (userInputDay > 0 && userInputDay <= numberOfDaysEachMonth[userInputMonth - 1])
                updatedText = String.format(Locale.US, "%s/%s", month, day);
        } else {
            String month = digits.substring(0, 2);//03131619
            if (Integer.parseInt(month) > 12) return;
            String day = digits.substring(2, 4);//03131619
            if (Integer.parseInt(day) > 31) return;
            String hour, minutes;
            if (length >= 6) {
                hour = digits.substring(4, 6);//03131619
                if (Integer.parseInt(hour) > 23) return;
                minutes = digits.substring(6);//03131619
                if (Integer.parseInt(hour) > 59) return;
            } else {
                hour = digits.substring(4, 5);//30102350
                if (Integer.parseInt(hour) > 23) return;
                minutes = digits.substring(5);//03131619
                if (Integer.parseInt(hour) > 59) return;
            }
            updatedText = String.format(Locale.US, "%s/%s %s:%s", month, day, hour, minutes);
        }
    }

    @Override
    public void afterTextChanged(Editable editable) {
        if (editing) return;
        editing = true;
        editable.clear();
        editable.insert(0, updatedText);
        editing = false;
    }
}