package cts.android.gatechecker.utility;

import java.io.BufferedInputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

/**
 * zip圧縮クラス
 */
public class ZipCompressor {

    private static final String zipper = ".zip";//zip形式拡張子

    /**
     * 指定したファイルをzip圧縮する
     */
    public String doFile(String filePath) throws IOException {

        String logPath = "";
        ZipOutputStream out = null;

        try {

            File logFile = new File(filePath);
            if (!logFile.isFile()) {
                throw new FileNotFoundException("指定のファイルが存在しません");
            }

            //zip圧縮ファイル名作成
            logPath = getCompressFileName(filePath);

            //既存のzipファイルがある場合は削除
            try {
                File zipFile = new File(logPath);
                if (zipFile.exists()) {
                    zipFile.delete();
                }
            } catch (Exception e) {
                e.printStackTrace();
            }

            //圧縮先ファイルへのストリームを開く
            out = new ZipOutputStream(new FileOutputStream(logPath));

            //ファイル圧縮処理
            putEntryFile(out, logFile);

            out.flush();

        } catch (Exception e) {
            e.printStackTrace();
            logPath = "";

        } finally {
            if (out != null) {
                try {
                    //出力ストリームを閉じる
                    out.close();
                } catch (Exception e) {
                    e.printStackTrace();
                }
            }
        }
        return logPath;
    }

    /**
     * zipOutoutStreamへのファイル登録
     *
     * @param out
     * @param file
     * @throws FileNotFoundException
     * @throws IOException
     */
    private void putEntryFile(ZipOutputStream out, File file) throws FileNotFoundException, IOException {

        byte[] buf = new byte[10240];
        BufferedInputStream in = null;

        try {//圧縮元ファイルへのストリームを開く
            in = new BufferedInputStream(new FileInputStream(file));

            //エントリを作成する
            ZipEntry entry = new ZipEntry(getZipEntryName(file.getPath()));
            out.putNextEntry(entry);

            //データを圧縮して書き込む
            int size;
            while ((size = in.read(buf, 0, buf.length)) != -1) {
                out.write(buf, 0, size);
            }

        } catch (Exception e) {
            e.printStackTrace();
        } finally {
            //エントリと入力ストリームを閉じる
            if (out != null) {
                try {
                    out.closeEntry();
                } catch (Exception e) {
                    e.printStackTrace();
                }
            }
            if (in != null) {
                try {
                    in.close();
                } catch (Exception e) {
                    e.printStackTrace();
                }
            }
        }
    }

    /**
     * zipEntryを生成するパス
     *
     * @param filePath
     * @return
     */
    private String getZipEntryName(String filePath) {
        if (filePath == null) {
            //ファイル圧縮時
            return (new File(filePath)).getName();
        }
        String parentPath = (new File(filePath)).getParent();
        parentPath = removeLastSeparator(parentPath);
        return filePath.substring(parentPath.length() + 1);
    }

    /**
     * パスを後ろでセパレートして返す関数
     *
     * @param path
     * @return
     */
    private String removeLastSeparator(String path) {
        String separator = System.getProperty("file.separator");
        if (!path.endsWith(separator)) {
            return path;
        }
        return path.substring(0, path.length() - 1);
    }

    /**
     * 圧縮ファイル名を作成する
     *
     * @param fileName
     * @return
     */
    private String getCompressFileName(String fileName) {

        int tmp1 = fileName.lastIndexOf("\\");
        int tmp2 = fileName.lastIndexOf("/");

        //"\\"　と　"/"　の位置を比較、より後にくるほうを代入
        int compareIndex = tmp1 > tmp2 ? tmp1 : tmp2;
        int tmp3 = fileName.lastIndexOf(".");

        String zipName;

        if (compareIndex >= tmp3) {
            zipName = fileName + zipper;
        } else {
            zipName = fileName.substring(0, tmp3) + zipper;
        }
        return zipName;
    }
}
