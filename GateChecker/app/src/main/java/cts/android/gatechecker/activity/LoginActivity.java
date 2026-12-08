package cts.android.gatechecker.activity;

import static cts.android.gatechecker.utility.SharedConstants.GATE_CHECKER_CSV_DIR;
import static cts.android.gatechecker.utility.Utility.deleteDirectory;
import static cts.android.gatechecker.utility.Utility.isAppUpdated;

import android.Manifest;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.content.res.Resources;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Environment;
import android.os.StrictMode;
import android.provider.Settings;
import android.util.Log;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.annotation.NonNull;
import androidx.appcompat.app.AlertDialog;
import androidx.core.app.ActivityCompat;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

import cts.android.gatechecker.BuildConfig;
import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.config.DamageLocation;
import cts.android.gatechecker.config.DamageType;
import cts.android.gatechecker.config.DialogSetting;
import cts.android.gatechecker.config.EirPrinter;
import cts.android.gatechecker.main.ReceiveMessageAdapter;
import cts.android.gatechecker.utility.Utility;

public class LoginActivity extends BaseActivity {
    private static final int STORAGE_PERMISSION_CODE = 100;
    private final String EIR_PRINTER_CSV = "eirprinters.csv";
    private final String RESEAL_REASONS_CSV = "resealreasons.csv";
    private final String ORIGINAL_CONTRACTORS_CSV = "originalcontractors.csv";
    private final String DAMAGE_TYPE_CSV = "damagetype.csv";
    private final String DAMAGE_LOCATION_CSV = "damagelocation.csv";
    private final Charset shiftJsCharset = Charset.forName("Shift-JIS");
    private final Charset utfCharset = StandardCharsets.UTF_8;
    private EditText etOperatorId;
    private Button btnExit;
    private ActivityResultLauncher<Intent> launcher;

    @Override
    protected Button getBackButton() {
        return btnExit;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_login);
        btnExit = findViewById(R.id.btn_exit);
        etOperatorId = findViewById(R.id.et_operator_id);
        disableSoftInputKeyboard(etOperatorId);
        config = new ConfigurationManager(this);

        launcher = registerForActivityResult(
                new ActivityResultContracts.StartActivityForResult(),
                result -> {
                    if (result.getResultCode() == RESULT_OK) {
                        setOperatorId();
                    }
                }
        );

        setOperatorId();
        setReceiveAdapter();

        Button settingButton = findViewById(R.id.btn_setting);
        settingButton.setOnClickListener(v -> {
            Intent intent = new Intent(getApplication(), TerminalSettingsActivity.class);
            launcher.launch(intent);
        });

        Button loginButton = findViewById(R.id.btn_login);
        loginButton.setOnClickListener(v -> {
            log.writeLog("******Login Button Click Start******");
            try {
                String operatorId = etOperatorId.getText().toString();

                if (operatorId.isEmpty()) {
                    return;
                }
                config.setOperatorId(operatorId);
                mc.setHealthCheckTime(30000);

                String ip = config.getIpAddress();
                String port = config.getPortNo();
                String operator = config.getOperatorId();
                String terminal = config.getTerminalId();

                StrictMode.ThreadPolicy policy = new StrictMode.ThreadPolicy.Builder().permitAll().build();
                StrictMode.setThreadPolicy(policy);

                mc.setContextToSocketClient(this);
                int ret = mc.connetToServer(ip, port);
                switch (ret) {
                    case 0:
                        // 接続成功
                        try {
                            log.writeLog("Connect Successful");
                            log.writeLog(String.format("Try Login[%s][%s]", operator, terminal));
                            //送信直前の無線強度をログに出力
                            log.writeLog("******GetWifiInfoLine Start******");
                            checkWifiInfo();
                            log.writeLog("******GetWifiInfoLine End******");
                            //ログイン要求を送信する
                            mc.sendLogin(operator, terminal);
                        } catch (Exception e) {
                            log.errorLog(e);
                        }
                        break;

                    case -1:
                        // 接続失敗
                        log.writeLog("Connect Failed");
                        showMessage("サーバに接続できません。");
                        break;
                    default:
                        break;
                }
            } catch (Exception ex) {
                log.errorLog(ex);
            }
            log.writeLog("******Login Button Click End******");
        });

        btnExit.setOnClickListener(v -> {
            startLogUpload();
            this.finishAffinity();
        });

        if (!Utility.checkPermission(this)) {
            requestPermission();
        }

        if (isAppUpdated(this))
            writeCsvFilesToGateCheckerFolder();
    }

    @Override
    protected void onResume() {
        super.onResume();
    }

    private void setOperatorId() {
        etOperatorId.setText(config.getOperatorId());
    }

    private void setReceiveAdapter() {
        adapter = new ReceiveMessageAdapter() {
            /**
             * ログインメッセージ受信コールバックメソッド
             */
            @Override
            public void onReceiveLogin(boolean isSucceed) {
                log.writeLog("******OnReceiveLogin Method Start******");
                if (isSucceed) {
                    log.writeLog("Login Successful");

                    if (!saveEirPrinterCsv() || !saveResealReasonCsv()
                            || !saveOriginalContractorCsv() || !saveDamageLocationCsv() || !saveDamageTypeCsv()) {
                        return;
                    }

                    Intent intent = new Intent(LoginActivity.this, PlacardNoInputActivity.class);
                    intent.addFlags(Intent.FLAG_ACTIVITY_REORDER_TO_FRONT);
                    startActivity(intent);
                    finish();
                } else {
                    log.writeLog("Login Failed");
                    showMessage("ログイン出来ませんでした。");
                    mc.disconnect(true);
                }
                log.writeLog("******OnReceiveLogin Method End******");
            }
        };
        mc.setOnReceiveMessageListener(adapter);
    }

    private void writeCsvFilesToGateCheckerFolder() {
        Resources res = this.getResources();
        int[] rawResourceFileIds = {R.raw.damagetype, R.raw.eirprinters, R.raw.originalcontractors, R.raw.damagelocation, R.raw.resealreasons};

        if (GATE_CHECKER_CSV_DIR.exists()) {
            deleteDirectory(GATE_CHECKER_CSV_DIR);
        }

        if (!GATE_CHECKER_CSV_DIR.mkdirs()) {
            Toast.makeText(this, R.string.FailedToCreateFolder, Toast.LENGTH_SHORT).show();
            return;
        }

        for (int rawFileId : rawResourceFileIds) {
            InputStream inputStream = res.openRawResource(rawFileId);
            String fileNameWithExtension = res.getResourceEntryName(rawFileId) + ".csv";
            File outputFile = new File(GATE_CHECKER_CSV_DIR, fileNameWithExtension);

            try {
                FileOutputStream fos = new FileOutputStream(outputFile);
                byte[] buffer = new byte[1024];
                int length;
                while ((length = inputStream.read(buffer)) > 0) {
                    fos.write(buffer, 0, length);
                }
                fos.flush();
                fos.close();
                inputStream.close();
            } catch (IOException ex) {
                Log.e("TAG", "Error writing file to external storage", ex);
            }
        }

    }

    private void requestPermission() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            try {
                Intent intent = new Intent();
                intent.setAction(Settings.ACTION_MANAGE_APP_ALL_FILES_ACCESS_PERMISSION);
                Uri uri = Uri.fromParts("package", this.getPackageName(), null);
                intent.setData(uri);
                storageActivityResultLauncher.launch(intent);
            } catch (Exception ex) {
                log.errorLog(ex);
            }
        } else {
            ActivityCompat.requestPermissions(
                    this,
                    new String[]{Manifest.permission.WRITE_EXTERNAL_STORAGE, Manifest.permission.READ_EXTERNAL_STORAGE}
                    , STORAGE_PERMISSION_CODE);
        }
    }

    private void startLogUpload() {
        try {
            String ftpPackageName = BuildConfig.GC_FTP_PACKAGE;
            String ftpClassName = "cts.android.gatecheckerftp.FTPClientActivity";

            Intent intent = new Intent();
            intent.setClassName(ftpPackageName, ftpClassName);
            intent.putExtra("FTPClientMode", 1);
            startActivity(intent);
        } catch (Exception ex) {
            ex.printStackTrace();
        }
    }


    @Override
    public void onRequestPermissionsResult(int requestCode, @NonNull String[] permissions, @NonNull int[] granResults) {
        super.onRequestPermissionsResult(requestCode, permissions, granResults);
        if (requestCode == STORAGE_PERMISSION_CODE) {
            if (granResults.length > 0) {
                boolean write = granResults[0] == PackageManager.PERMISSION_GRANTED;
                boolean read = granResults[1] == PackageManager.PERMISSION_GRANTED;

                if (write && read) {
                    writeCsvFilesToGateCheckerFolder();
                } else {
                    new AlertDialog.Builder(LoginActivity.this)
                            .setTitle(R.string.PermissionTitle)
                            .setMessage(R.string.PermissionDeniedMessage)
                            .show();
                }
            }
        }
    }

    public boolean saveEirPrinterCsv() {
        boolean isSaveSuccess = false;
        DialogSetting dialogSetting = new DialogSetting();
        List<String> printNos = new ArrayList<>();
        List<String> gateNos = new ArrayList<>();
        List<String> eirNos = new ArrayList<>();

        List<String[]> dialogSettingList = readCsvFile(EIR_PRINTER_CSV);
        List<EirPrinter> eirPrinterList = new ArrayList<>();
        if (!dialogSettingList.isEmpty()) {
            for (String[] line : dialogSettingList) {
                printNos.add(line[0]);
                gateNos.add(line[1]);
                eirNos.add(line[2]);
                eirPrinterList.add(new EirPrinter(line[0], line[1], line[2]));
            }
            dialogSetting.setPrintNos(printNos);
            dialogSetting.setGateNos(gateNos);
            dialogSetting.setEirNos(eirNos);
            dialogSetting.setEirPrinterList(eirPrinterList);
            config.setDialogSetting(dialogSetting);
            isSaveSuccess = true;
        }

        return isSaveSuccess;
    }

    public boolean saveResealReasonCsv() {
        boolean isSaveSuccess = false;
        List<String[]> resealReasonList = readCsvFile(RESEAL_REASONS_CSV);
        if (!resealReasonList.isEmpty()) {
            config.setResealReasonList(resealReasonList);
            isSaveSuccess = true;
        }

        return isSaveSuccess;
    }

    public boolean saveOriginalContractorCsv() {
        boolean isSaveSuccess = false;
        List<String[]> originalContractorList = readCsvFile(ORIGINAL_CONTRACTORS_CSV);
        if (!originalContractorList.isEmpty()) {
            config.setOriginalContractorList(originalContractorList);
            isSaveSuccess = true;
        }

        return isSaveSuccess;
    }

    public boolean saveDamageTypeCsv() {
        boolean isSaveSuccess = false;

        List<String[]> dmgTypeStringList = readCsvFile(DAMAGE_TYPE_CSV);
        List<DamageType> damageTypeList = new ArrayList<>();

        if (!dmgTypeStringList.isEmpty()) {
            for (String[] dmgObj : dmgTypeStringList) {
                String dmgTypeCode = dmgObj[0];
                String dmgTypeName = dmgObj[1];
                String dmgTypeNameEn = dmgObj[2];
                String disOrder = dmgObj[3];

                DamageType dmgType = new DamageType(dmgTypeCode, dmgTypeName, dmgTypeNameEn, disOrder);
                damageTypeList.add(dmgType);
            }
            config.setDamageTypeList(damageTypeList);
            isSaveSuccess = true;
        }

        return isSaveSuccess;
    }

    public boolean saveDamageLocationCsv() {
        boolean isSaveSuccess = false;

        List<String[]> dmgLocationStringList = readCsvFile(DAMAGE_LOCATION_CSV);
        List<DamageLocation> damageLocationList = new ArrayList<>();

        if (!dmgLocationStringList.isEmpty()) {
            for (String[] dmgObj : dmgLocationStringList) {
                String dmgLocCode = dmgObj[0];
                String dmgLocName = dmgObj[1];
                String dmgLocNamEn = dmgObj[2];
                String disOrder = dmgObj[3];

                DamageLocation dmgLocation = new DamageLocation(dmgLocCode, dmgLocName, dmgLocNamEn, disOrder);
                damageLocationList.add(dmgLocation);
            }
            config.setDamageLocationList(damageLocationList);
            isSaveSuccess = true;
        }

        return isSaveSuccess;
    }

    private List<String[]> readCsvFile(String fileName) {
        File csvFile = new File(GATE_CHECKER_CSV_DIR, fileName);

        List<String[]> csvData = new ArrayList<>();

        if (!Utility.checkPermission(this)) {
            new AlertDialog.Builder(this)
                    .setTitle(R.string.PermissionTitle)
                    .setMessage(R.string.PermissionDeniedMessage)
                    .show();

            return csvData;
        }

        if (csvFile.exists()) {
            try {
                csvData = Files.lines(Paths.get(csvFile.getPath()), shiftJsCharset)
                        .map(line -> line.split(","))
                        .collect(Collectors.toList());
            } catch (Exception e) {
                try {
                    csvData = Files.lines(Paths.get(csvFile.getPath()), utfCharset)
                            .map(line -> line.split(","))
                            .collect(Collectors.toList());
                } catch (IOException ex) {
                    Log.e("Exception", "File read failed: " + e);
                }
            }
        } else {
            String message = fileName + " " + getString(R.string.FileNotFound);
            new AlertDialog.Builder(this)
                    .setTitle(R.string.FileNotFoundTitle)
                    .setMessage(message)
                    .show();
        }

        return csvData;
    }

    private final ActivityResultLauncher<Intent> storageActivityResultLauncher = registerForActivityResult(
            new ActivityResultContracts.StartActivityForResult(),
            o -> {
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
                    if (Environment.isExternalStorageManager()) {
                        writeCsvFilesToGateCheckerFolder();
                    } else {
                        new AlertDialog.Builder(LoginActivity.this)
                                .setTitle(R.string.PermissionTitle)
                                .setMessage(R.string.PermissionMessage)
                                .setPositiveButton(android.R.string.ok, (dialog, which) -> requestPermission())
                                .show();
                    }
                }
            }
    );
}
