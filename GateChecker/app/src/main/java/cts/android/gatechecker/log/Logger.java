package cts.android.gatechecker.log;

import android.os.Environment;

import java.io.BufferedWriter;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.OutputStreamWriter;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.concurrent.ConcurrentLinkedQueue;

import cts.android.gatechecker.BuildConfig;
import cts.android.gatechecker.utility.ZipCompressor;

/**
 * アンドロイド用ログ出力クラス
 */
public final class Logger {
    /**
     * 出力フォルダ
     * External Storage(SD Card)
     */
    private final static String LOG_DIR = Environment.getExternalStorageDirectory().getPath() + "/cts/gatechecker/log/" + BuildConfig.GC_FOLDER + "/";
    /**
     * ファイル名
     */
    private final static String LOG_FILE_NAME = "%sLog_%02d.log";
    /**
     * 出力書式
     * Date [Thread ID] FileName[LineNumber][Type] Message
     */
    private final static String LOG_FORMAT = "%s\t[%2d] %s[%s][%s]\t%s\r\n";

    private static Logger instance = null;
    private static Object lockObj = new Object();

    private ConcurrentLinkedQueue<String> q = null;

    private String logDir = LOG_DIR;
    private String logPrefix = "";
    private String fileName = null;
    private File file = null;
    private BufferedWriter writer = null;
    private SimpleDateFormat formatter = null;

    private boolean loopFlg = true;

    /**
     * コンストラクタ
     */
    private Logger() {

        //初期データセット
        fileName = createLogFileName();
        file = new File(fileName);

        q = new ConcurrentLinkedQueue<String>();
        loopFlg = true;
        formatter = new SimpleDateFormat("yyyy/MM/dd HH:mm:ss(SSS)");

        //古いファイルを削除
        try {
            if (file.exists()) {
                if (!checkFileLastModified(file)) {
                    file.delete();
                }
            }
        } catch (Exception ex) {
            ex.printStackTrace();
        }

        //ロギング用スレッド起動
        new Thread(new Runnable() {
            @Override
            public void run() {
                try {
                    writeThread();
                } catch (Exception ex) {
                    ex.printStackTrace();
                }
            }
        }).start();
    }

    /**
     * インスタンスを取得
     *
     * @return
     */
    public static Logger getInstance() {
        synchronized (lockObj) {
            if (null == instance) {
                instance = new Logger();
            }
        }
        return instance;
    }

    /**
     * ログの出力先を設定する
     *
     * @param dir
     */
    public void setLogDirectory(String dir) {
        logDir = dir;
    }

    /**
     * ログファイルのプレフィックスを設定する
     *
     * @param prefix
     */
    public void setLogPrefix(String prefix) {
        logPrefix = prefix;
        String tmpFileName = createLogFileName();
        if (tmpFileName.equals(fileName)) {
            return;
        }
        fileName = tmpFileName;
        file = new File(fileName);

        //古いファイルを削除
        try {
            if (file.exists()) {
                if (!checkFileLastModified(file)) {
                    file.delete();
                }
            }
        } catch (Exception ex) {
            ex.printStackTrace();
        }
    }

    /**
     * ログ出力
     *
     * @param s 出力文字列
     */
    public void writeLog(String s) {
        if (null != s) {
            try {
                q.add(formatLogString(s, 0));
            } catch (Exception e) {
                e.printStackTrace();
            }
        }
    }

    /**
     * エラーログ出力
     *
     * @param e エラー情報
     */
    public void errorLog(Exception e) {
        if (null != e) {
            try {
                StringBuilder b = new StringBuilder();
                b.append(e.getMessage());
                b.append("-" + e.toString());
                StackTraceElement[] stackTraceElements = e.getStackTrace();
                if (null != stackTraceElements) {
                    for (StackTraceElement element : stackTraceElements) {
                        b.append("\r\n");
                        b.append(element.toString());
                    }
                }
                q.add(formatLogString(b.toString(), 1));
            } catch (Exception ex) {
                ex.printStackTrace();
            }
        }
    }

    /**
     * ログ出力処理停止
     */
    public void stop() {
        loopFlg = false;
    }

    /**
     * 出力文字列の書式設定
     *
     * @param s
     * @return
     */
    private String formatLogString(String s, int type) {

        //現在日時を取得する
        String time = formatter.format(new Date());

        Long threadId = Thread.currentThread().getId();

        //スタックトレースからファイル名、行番号を取得する
        StackTraceElement[] se = (new Throwable()).getStackTrace();
        String traceFileName = se[2].getFileName();
        if (traceFileName.length() > 25) {
            traceFileName = traceFileName.substring(0, 25);
        }
        traceFileName = String.format("%-25s", traceFileName);
        String traceLine = String.format("%4d", se[2].getLineNumber());

        //ログの種類
        String logType = "";
        if (0 == type) {
            logType = "INF";
        } else {
            logType = "ERR";
        }

        return String.format(LOG_FORMAT, time, threadId, traceFileName, traceLine, logType, s);
    }

    /**
     * ログ出力用スレッド
     */
    private void writeThread() {
        while (loopFlg) {
            if (q.isEmpty()) {
                try {
                    Thread.sleep(100);
                } catch (InterruptedException e) {
                    e.printStackTrace();
                }
            } else {
                String s = q.poll();
                if (null != s) {
                    write(s);
                }
            }
        }
    }

    /**
     * ログ出力処理
     *
     * @param s
     */
    private void write(String s) {

        File fileTemp = this.file;

        if (null == fileTemp) {
            fileTemp = new File(fileName);
            if (fileTemp.exists()) {
                if (!checkFileLastModified(fileTemp)) {
                    fileTemp.delete();
                }
            }
        } else {
            // 日付をチェック
            String fileNamebuf = createLogFileName();
            if (fileNamebuf.compareTo(fileName) != 0) {
                //日付が変わっている場合はファイルを作りなおす

                //その前に前日のログをzipに固めておく
                try {
                    ZipCompressor zip = new ZipCompressor();
                    zip.doFile(fileName);
                } catch (IOException e) {
                    e.printStackTrace();
                }

                //ログファイルを本日用のファイルに切り替える
                fileName = fileNamebuf;
                fileTemp = new File(fileName);
                if (fileTemp.exists()) {
                    try {
                        //既に存在する場合は削除する
                        if (!checkFileLastModified(fileTemp)) {
                            fileTemp.delete();
                        }
                    } catch (Exception e) {
                        e.printStackTrace();
                    }
                }
                if (null != writer) {
                    try {
                        writer.close();
                    } catch (IOException e) {
                        e.printStackTrace();
                    }
                    writer = null;
                }
            }
        }

        //Check File Exists
        if (!fileTemp.exists()) {
            File f = new File(logDir);
            boolean ret = false;
            if (!f.exists()) {
                try {
                    ret = f.mkdirs();
                    if (!ret) {
                        return;
                    }
                } catch (Exception e) {
                    e.printStackTrace();
                }
            }
            if (null != writer) {
                try {
                    writer.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
                writer = null;
            }
        }

        // Create Writer
        if (null == writer) {
            try {
                FileOutputStream stream = new FileOutputStream(fileTemp, true);
                byte bval1[] = s.getBytes("UTF-8");
                stream.write(bval1);
                stream.flush();
                stream.close();

                stream = new FileOutputStream(fileTemp, true);
                writer = new BufferedWriter(new OutputStreamWriter(stream, "utf-8"));
            } catch (IOException e) {
                e.printStackTrace();
                return;
            }
        }

        // Output Log
        try {
            writer.write(s);
            writer.flush();
        } catch (IOException e) {
            e.printStackTrace();
        }
    }

    /**
     * ファイルの最終更新日時をチェックする
     *
     * @param f
     * @return
     */
    private boolean checkFileLastModified(File f) {

        //ファイルの最終更新月を取得
        Date lastModifiedDate = new Date(f.lastModified());
        String month = android.text.format.DateFormat.format("MM", lastModifiedDate).toString();

        //現在月取得
        //MONTH指定で取得できるのは0から11（JANUARY(0)～DECEMBER(11)）なので１を足す
        String todayMonth = String.format("%02d", Calendar.getInstance().get(Calendar.MONTH) + 1);

        if (month.compareTo(todayMonth) == 0) {
            return true;
        }

        //月が変わっている
        return false;
    }

    /**
     * Create Log FileName
     *
     * @return
     */
    private String createLogFileName() {
        String fileName = String.format(LOG_FILE_NAME, logPrefix, Calendar.getInstance().get(Calendar.DATE));
        return logDir + fileName;
    }

    @Override
    protected void finalize() throws Throwable {
        try {
            if (null != writer) {
                writer.close();
            }
            writer = null;
        } catch (Exception e) {
            e.printStackTrace();
        } finally {
            super.finalize();
        }
    }
}
