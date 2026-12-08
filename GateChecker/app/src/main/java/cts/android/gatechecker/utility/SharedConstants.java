package cts.android.gatechecker.utility;

import android.os.Environment;

import java.io.File;

public class SharedConstants {
    private static final File BASE_GATE_CHECKER_DIR = new File(Environment.getExternalStorageDirectory().getPath(), "cts");
    public static final File GATE_CHECKER_CSV_DIR = new File(BASE_GATE_CHECKER_DIR, "gatechecker/csv");
}
