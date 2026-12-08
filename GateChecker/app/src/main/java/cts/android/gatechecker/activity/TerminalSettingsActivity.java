package cts.android.gatechecker.activity;

import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.utility.Utility;

public class TerminalSettingsActivity extends BaseActivity {
    private EditText etOperatorId, etTerminalId, etIpAddress, etPortNo;
    private TextView tvVersionName;
    private Button btnBack;

    @Override
    protected Button getBackButton() {
        return btnBack;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_terminal_settings);

        config = new ConfigurationManager(this);
        etOperatorId = findViewById(R.id.et_operator_id);
        etTerminalId = findViewById(R.id.et_terminal_id);
        etIpAddress = findViewById(R.id.et_ip_address);
        etPortNo = findViewById(R.id.et_port_no);
        tvVersionName = findViewById(R.id.tv_version_name);
        btnBack = findViewById(R.id.btn_back);

        disableSoftKeyboard();
        loadSetting();

        btnBack.setOnClickListener(v -> finish());

        Button saveButton = findViewById(R.id.btn_save);
        saveButton.setOnClickListener(v -> {
            saveSetting();
            setResult(RESULT_OK);
            finish();
        });

        String versionName = getString(R.string.version_name) + " " + Utility.getVersionName(this);
        tvVersionName.setText(versionName);
    }

    private void disableSoftKeyboard() {
        disableSoftInputKeyboard(etOperatorId);
        disableSoftInputKeyboard(etTerminalId);
        disableSoftInputKeyboard(etIpAddress);
        disableSoftInputKeyboard(etPortNo);
    }

    private void saveSetting() {
        config.setOperatorId(etOperatorId.getText().toString());
        config.setTerminalId(etTerminalId.getText().toString());
        config.setIpAddress(etIpAddress.getText().toString());
        config.setPortNo(etPortNo.getText().toString());
    }

    private void loadSetting() {
        etOperatorId.setText(config.getOperatorId());
        etTerminalId.setText(config.getTerminalId());
        etIpAddress.setText(config.getIpAddress());
        etPortNo.setText(config.getPortNo());
    }
}