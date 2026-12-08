package cts.android.gatechecker.activity;

import static cts.android.gatechecker.socket.ErrorCode.*;

import android.content.Intent;
import android.graphics.Color;
import android.os.Bundle;
import android.text.InputFilter;
import android.view.View;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.TextView;

import java.util.ArrayList;
import java.util.List;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.config.DialogSetting;
import cts.android.gatechecker.config.EirPrinter;
import cts.android.gatechecker.config.Gate;
import cts.android.gatechecker.config.OriginalContractor;
import cts.android.gatechecker.config.ResealReason;
import cts.android.gatechecker.main.ReceiveMessageAdapter;
import cts.android.gatechecker.message.ContainerCheckReq;
import cts.android.gatechecker.message.GateOutWork;
import cts.android.gatechecker.message.GateOutWorkConf;
import cts.android.gatechecker.socket.ErrorCode;
import cts.android.gatechecker.utility.AllCapsInputFilter;

public class ContainerCheckActivity extends BaseActivity {
    private final String EIR_TYPE = "1";
    private final String REG_TYPE = "0";
    private Button btnDamage, btnCancel, btnSave, btnEIRLeft, btnEIRRight;
    private TextView tvContainer, tvFruit, tvShippingCd, tvCtrSize, tvCtrType, tvCtrHeight, tvContractor;
    private EditText etNotes, etSealNo1Reason, etSealNo2Reason, etSealNo3Reason;
    private Spinner spSealNo1, spSealNo2, spSealNo3;
    private CheckBox chkSpSealNo1, chkSpSealNo2, chkSpSealNo3, chkSealNo1Reason, chkSealNo2Reason, chkSealNo3Reason, chkCircle;
    private ConfigurationManager config;
    private GateOutWork _gateOutWork = new GateOutWork();
    private final List<String> spSealNo1List = new ArrayList<>();
    private final List<String> spSealNo2List = new ArrayList<>();
    private final List<String> spSealNo3List = new ArrayList<>();
    private List<EirPrinter> eirPrinterList = new ArrayList<>();
    private final String checkedValue = "1";
    private String selectedSealReason1 = "";
    private String selectedSealReason2 = "";
    private String selectedSealReason3 = "";
    private boolean isCancelAction = false;
    private boolean isEirAction = false;
    private boolean isApiCalling = false;
    private ArrayAdapter<String> spSealNo1Adapter, spSealNo2Adapter, spSealNo3Adapter;
    private final InputFilter[] filters = new InputFilter[]{
            new AllCapsInputFilter(),   // Converts input to uppercase
            new InputFilter.LengthFilter(15) // Limits input to 15 characters
    };

    @Override
    protected Button getBackButton() {
        return btnCancel;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_container_check);
        config = new ConfigurationManager(this);
        btnDamage = findViewById(R.id.btnDamage);
        btnCancel = findViewById(R.id.btnCancel);
        btnSave = findViewById(R.id.btnSave);
        btnEIRLeft = findViewById(R.id.btnEIRLeft);
        btnEIRRight = findViewById(R.id.btnEIRRight);

        etNotes = findViewById(R.id.edtNotes);
        etSealNo1Reason = findViewById(R.id.et_seal_no_1_reason);
        etSealNo1Reason.setFilters(filters);
        etSealNo2Reason = findViewById(R.id.et_seal_no2_reason);
        etSealNo2Reason.setFilters(filters);
        etSealNo3Reason = findViewById(R.id.et_seal_no3_reason);
        etSealNo3Reason.setFilters(filters);

        tvContainer = findViewById(R.id.tvContainer);
        tvFruit = findViewById(R.id.tvFruit);
        tvShippingCd = findViewById(R.id.tvShippingCd);
        tvCtrSize = findViewById(R.id.tv_ctr_size);
        tvCtrType = findViewById(R.id.tv_ctr_type);
        tvCtrHeight = findViewById(R.id.tv_ctr_height);
        tvContractor = findViewById(R.id.tv_contractor);

        spSealNo3 = findViewById(R.id.spSealNo3);
        spSealNo1 = findViewById(R.id.spSealNo1);
        spSealNo2 = findViewById(R.id.spSealNo2);

        chkSpSealNo1 = findViewById(R.id.chkSpSealNo1);
        chkSpSealNo2 = findViewById(R.id.chkSpSealNo2);
        chkSpSealNo3 = findViewById(R.id.chkSpSealNo3);
        chkSealNo1Reason = findViewById(R.id.chkSealNo1Reason);
        chkSealNo2Reason = findViewById(R.id.chkSealNo2Reason);
        chkSealNo3Reason = findViewById(R.id.chkSealNo3Reason);
        chkCircle = findViewById(R.id.chkCircle);
        String selectedGate = getSelectedGate();
        bindEIR3Buttons(selectedGate);
        disableSoftInputKeyboardForEditTextControls();
        bindGateOutWorkToUiControls();

        chkSpSealNo1.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            setSealNo1CheckChange(isChecked);
        });

        chkSealNo1Reason.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            if (isChecked) {
                chkSpSealNo1.setChecked(false);
                etSealNo1Reason.setEnabled(true);
                etSealNo1Reason.setTextColor(Color.BLACK);
            } else {
                etSealNo1Reason.setEnabled(false);
                etSealNo1Reason.setTextColor(Color.BLACK);
            }
        });

        chkSpSealNo2.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            setSealNo2CheckChange(isChecked);
        });

        chkSealNo2Reason.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            if (isChecked) {
                chkSpSealNo2.setChecked(false);
                etSealNo2Reason.setEnabled(true);
                etSealNo2Reason.setTextColor(Color.BLACK);
            } else {
                etSealNo2Reason.setEnabled(false);
                etSealNo2Reason.setTextColor(Color.BLACK);
            }
        });

        chkSpSealNo3.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            setSealNo3CheckChange(isChecked);
        });

        chkSealNo3Reason.setOnCheckedChangeListener((compoundButton, isChecked) -> {
            if (isChecked) {
                chkSpSealNo3.setChecked(false);
                etSealNo3Reason.setEnabled(true);
                etSealNo3Reason.setTextColor(Color.BLACK);

            } else {
                etSealNo3Reason.setEnabled(false);
                etSealNo3Reason.setTextColor(Color.BLACK);
            }
        });

        btnDamage.setOnClickListener(v -> {
            setGateOutWorkFromUI();
            Intent damageInputIntent = new Intent(this, DamageInputActivity.class);
            String cardNo = getIntent().getStringExtra("cardNo");
            String containerNo = getIntent().getStringExtra("containerNo");
            damageInputIntent.putExtra("cardNo", cardNo);
            damageInputIntent.putExtra("containerNo", containerNo);
            this.startActivity(damageInputIntent);
            finish();
        });

        btnSave.setOnClickListener(v -> {
            String gateNo = config.getGateNo();
            sendToServer(gateNo, REG_TYPE);
        });

        btnCancel.setOnClickListener(v -> {
            isCancelAction = true;
            String gateNo = config.getGateNo();
            sendToServer(gateNo, REG_TYPE);
        });

        btnEIRLeft.setOnClickListener(v -> {
            btnEIRLeft.setEnabled(false);
            String printerName = btnEIRLeft.getText().toString();
            EirPrinter eirPrinter = eirPrinterList.stream().filter(e -> e.getPrinterName().equals(printerName)).findAny().get();
            isEirAction = true;
            sendToServer(eirPrinter.getGateNumber(), EIR_TYPE, eirPrinter.getGatePrinterNumber());
        });

        btnEIRRight.setOnClickListener(v -> {
            btnEIRRight.setEnabled(false);
            String printerName = btnEIRRight.getText().toString();
            EirPrinter eirPrinter = eirPrinterList.stream().filter(e -> e.getPrinterName().equals(printerName)).findAny().get();
            isEirAction = true;
            sendToServer(eirPrinter.getGateNumber(), EIR_TYPE, eirPrinter.getGatePrinterNumber());
        });
        setReceiveMessageAdapter();
    }

    private void disableSoftInputKeyboardForEditTextControls() {
        disableSoftInputKeyboard(etSealNo1Reason);
        disableSoftInputKeyboard(etSealNo2Reason);
        disableSoftInputKeyboard(etSealNo3Reason);
        disableSoftInputKeyboard(etNotes);
    }

    private void setReceiveMessageAdapter() {
        adapter = new ReceiveMessageAdapter() {
            @Override
            public void onReceiveGateOutWork(boolean isSucceed,int errorCode) {
                isApiCalling = false;
                if (!isSucceed) {
                    btnEIRLeft.setEnabled(true);
                    btnEIRRight.setEnabled(true);
                    isCancelAction = false;
                    showMessage(getErrorMessage(errorCode));
                } else {
                    if (isEirAction) {
                        showMessage(getString(R.string.eir_success_msg));
                        navigateBackToPreviousScreen();
                    } else {
                        showMessage(getString(R.string.data_save_success_msg));
                        if (isCancelAction) {
                            navigateBackToPreviousScreen();
                        }
                    }
                }
            }
        };
        mc.setOnReceiveMessageListener(adapter);
    }

    private void navigateBackToPreviousScreen() {
        if (isEirAction) {
            Intent placardNoInputIntent = new Intent(this, PlacardNoInputActivity.class);
            this.startActivity(placardNoInputIntent);
            this.finish();

        } else {
            showMessage(getString(R.string.data_save_success_msg));
            if (isCancelAction) {
                Intent intent = new Intent(this, PlacardNoInputActivity.class);
                String cardNo = getIntent().getStringExtra("cardNo");
                String containerNo = getIntent().getStringExtra("containerNo");

                if (cardNo != null) intent.putExtra("cardNo", cardNo);
                if (containerNo != null) intent.putExtra("containerNo", containerNo);

                startActivity(intent);
                finish();
            }

        }
    }

    private String getContractorNameByCode(String code) {
        if (code == null) return "";
        return switch (code.trim()) {
            case "IK" -> "伊勢湾海運";
            case "SW" -> "住友倉庫";
            case "SK" -> "山九";
            case "DK" -> "第一港運";
            case "NT" -> "日本通運";
            default -> ""; // blank if unknown
        };
    }

    private String getContractorCodeByName(String name) {
        if (name == null) return "";
        return switch (name.trim()) {
            case "伊勢湾海運" -> "IK";
            case "住友倉庫" -> "SW";
            case "山九" -> "SK";
            case "第一港運" -> "DK";
            case "日本通運" -> "NT";
            default -> ""; // blank if unknown
        };
    }

    private void bindGateOutWorkToUiControls() {
        //get the gate out gateOutWork results from the session (Shared Preference)
        _gateOutWork = config.getGateOutWorkConfSetting().getGateOutWork();
        GateOutWork gateOutWork = _gateOutWork;
        tvContainer.setText(gateOutWork.getContainerNo());

        if ("E".equals(gateOutWork.getFrightStatusId())) {
            tvFruit.setText("空");
        } else {
            tvFruit.setText("実");
        }

        tvCtrSize.setText(gateOutWork.getContainerSize());
        tvCtrType.setText(gateOutWork.getContainerType());
        tvCtrHeight.setText(gateOutWork.getContainerHeight());

        List<String[]> resealSeasonList = config.getResealReasonList();
        List<ResealReason> resealReasons = getResealReasons(resealSeasonList);
        List<String> resealReasonsNameList = new ArrayList<>();
        resealReasonsNameList.add("");

        for (ResealReason resealReason : resealReasons) {
            resealReasonsNameList.add(resealReason.getResealReasonCode());
        }
        spSealNo1Adapter = new ArrayAdapter<>(
                this,
                R.layout.spinner_item,
                spSealNo1List
        );
        spSealNo1.setAdapter(spSealNo1Adapter);
        spSealNo1.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                selectedSealReason1 = String.valueOf(position + 1);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {
                // Handle nothing selected
            }
        });

        boolean isReseal1 = "1".equals(gateOutWork.getIsResaL1());
        boolean isSealEdit1 = "1".equals(gateOutWork.getIsSealEdit1());

        if (isReseal1) {
            chkSpSealNo1.setChecked(true);
            chkSealNo1Reason.setChecked(false);
            etSealNo1Reason.setEnabled(true);
            etSealNo1Reason.setTextColor(Color.BLACK);
        } else if (isSealEdit1) {
            chkSpSealNo1.setChecked(false);
            chkSealNo1Reason.setChecked(true);
            etSealNo1Reason.setEnabled(true);
            etSealNo1Reason.setTextColor(Color.BLACK);
        } else {
            chkSpSealNo1.setChecked(false);
            chkSealNo1Reason.setChecked(false);
            etSealNo1Reason.setEnabled(false);
            etSealNo1Reason.setTextColor(Color.BLACK);
        }
        etSealNo1Reason.setText(gateOutWork.getSeal1().trim());
        spSealNo2Adapter = new ArrayAdapter<>(
                this,
                R.layout.spinner_item,
                spSealNo2List
        );

        spSealNo2.setAdapter(spSealNo2Adapter);
        spSealNo2.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                selectedSealReason2 = String.valueOf(position + 1);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {
                // Handle nothing selected
            }
        });

        boolean isReseal2 = "1".equals(gateOutWork.getIsResaL2());
        boolean isSealEdit2 = "1".equals(gateOutWork.getIsSealEdit2());

        if (isReseal2) {
            chkSpSealNo2.setChecked(true);
            chkSealNo2Reason.setChecked(false);
            etSealNo2Reason.setEnabled(true);
            etSealNo2Reason.setTextColor(Color.BLACK);
        } else if (isSealEdit2) {
            chkSpSealNo2.setChecked(false);
            chkSealNo2Reason.setChecked(true);
            etSealNo2Reason.setEnabled(true);
            etSealNo2Reason.setTextColor(Color.BLACK);

        } else {
            chkSpSealNo2.setChecked(false);
            chkSealNo2Reason.setChecked(false);
            etSealNo2Reason.setEnabled(false);
            etSealNo2Reason.setTextColor(Color.BLACK);
        }
        etSealNo2Reason.setText(gateOutWork.getSeal2().trim());
        spSealNo3Adapter = new ArrayAdapter<>(
                this,
                R.layout.spinner_item,
                spSealNo3List
        );
        spSealNo3.setAdapter(spSealNo3Adapter);
        spSealNo3.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                selectedSealReason3 = String.valueOf(position + 1);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {
                // Handle nothing selected
            }
        });

        boolean isReseal3 = "1".equals(gateOutWork.getIsResaL3());
        boolean isSealEdit3 = "1".equals(gateOutWork.getIsSealEdit3());

        if (isReseal3) {
            chkSpSealNo3.setChecked(true);
            chkSealNo3Reason.setChecked(false);
            etSealNo3Reason.setEnabled(true);
            etSealNo3Reason.setTextColor(Color.BLACK);
        } else if (isSealEdit3) {
            chkSpSealNo3.setChecked(false);
            chkSealNo3Reason.setChecked(true);
            etSealNo3Reason.setEnabled(true);
            etSealNo3Reason.setTextColor(Color.BLACK);
        } else {
            chkSpSealNo3.setChecked(false);
            chkSealNo3Reason.setChecked(false);
            etSealNo3Reason.setEnabled(false);
            etSealNo3Reason.setTextColor(Color.BLACK);
        }
        etSealNo3Reason.setText(gateOutWork.getSeal3().trim());
        boolean isDomesticProduct = gateOutWork.getDomesticProduct().equals(checkedValue);
        chkCircle.setChecked(isDomesticProduct);
        etNotes.setText(gateOutWork.getGateRemarks().trim());
        String contractorCode = gateOutWork.getOriginalContractorCD().trim();
        tvContractor.setText(getContractorNameByCode(contractorCode));
        tvShippingCd.setText(gateOutWork.getShippingCD());

        String reasonCode1 = gateOutWork.getResealReasonCode1().trim();
        if (!reasonCode1.isBlank() && chkSpSealNo1.isChecked()) {
            int code1 = Integer.parseInt(reasonCode1) - 1;
            setSealNo1CheckChange(true);
            spSealNo1.setSelection(code1);
        }

        String reasonCode2 = gateOutWork.getResealReasonCode2().trim();
        if (!reasonCode2.isBlank() && chkSpSealNo2.isChecked()) {
            int code2 = Integer.parseInt(reasonCode2) - 1;
            setSealNo2CheckChange(true);
            spSealNo2.setSelection(code2);
        }

        String reasonCode3 = gateOutWork.getResealReasonCode3().trim();
        if (!reasonCode3.isBlank() && chkSpSealNo3.isChecked()) {
            int code3 = Integer.parseInt(reasonCode3) - 1;
            setSealNo3CheckChange(true);
            spSealNo3.setSelection(code3);
        }
    }

    /// /再シールの理由を取得し、リストにバインドします
    private List<ResealReason> getResealReasons(List<String[]> csvResealReasonsData) {
        List<ResealReason> resealReasons = new ArrayList<>();
        for (String[] line : csvResealReasonsData) {
            ResealReason resealReason = new ResealReason();
            resealReason.setResealReasonId(getResealReasonID(line));
            resealReason.setResealReasonCode(getResealReasonCode(line));
            resealReason.setResealReasonName(getResealReasonName(line));
            resealReasons.add(resealReason);
        }
        return resealReasons;
    }

    private void sendToServer(String gateNo, String registerType, String printerNo) {
        try {
            if (isApiCalling) return;

            isApiCalling = true;

            setGateOutWork();
            ContainerCheckReq containerCheckReq = getContainerCheckReq(gateNo, registerType, printerNo);

            //send the server the edited gate out work request to by (14703)
            // 編集したゲートアウト作業リクエストをサーバーに送信します (MessageId - 14703)
            mc.sendContainerCheckByGateRegisterTypePrinterNoWorkOut(containerCheckReq);
        } catch (Exception e) {
            isApiCalling = false;
            showMessage(getString(R.string.error_connection_failed_msg));
            log.errorLog(e);
        }
    }


    private void sendToServer(String gateNo, String registerType) {
        String noPrinterNo = "";
        isEirAction = false;
        sendToServer(gateNo, registerType, noPrinterNo);
    }

    private ContainerCheckReq getContainerCheckReq(String gateNo, String registerType, String printerNo) {
        GateOutWorkConf gateOutWorkConf = config.getGateOutWorkConfSetting();
        ContainerCheckReq containerCheckReq = new ContainerCheckReq();
        containerCheckReq.setGatNo(gateNo);
        containerCheckReq.setRegisterType(registerType);
        containerCheckReq.setPrinterNo(printerNo);
        containerCheckReq.setGateOutWorkConf(gateOutWorkConf);

        return containerCheckReq;
    }

    private void setGateOutWork() {
        _gateOutWork = config.getGateOutWorkConfSetting().getGateOutWork();
        _gateOutWork.setDamageInfos(config.getGateOutWorkConfSetting().getDamageInfos());
        int dmgCount = _gateOutWork.getDamageInfos().size();
        _gateOutWork.setDamageCnt(String.valueOf(dmgCount));
        setGateOutWorkFromUI(); // Presuming this updates the _gateOutWork with UI values
    }

    private void setGateOutWorkFromUI() {
        _gateOutWork.setResealReasonCode1(selectedSealReason1);
        _gateOutWork.setResealReasonCode2(selectedSealReason2);
        _gateOutWork.setResealReasonCode3(selectedSealReason3);

        _gateOutWork.setIsResaL1(chkSpSealNo1.isChecked() ? "1" : "0");
        _gateOutWork.setIsResaL2(chkSpSealNo2.isChecked() ? "1" : "0");
        _gateOutWork.setIsResaL3(chkSpSealNo3.isChecked() ? "1" : "0");

        _gateOutWork.setIsSealEdit1(chkSealNo1Reason.isChecked() ? "1" : "0");
        _gateOutWork.setIsSealEdit2(chkSealNo2Reason.isChecked() ? "1" : "0");
        _gateOutWork.setIsSealEdit3(chkSealNo3Reason.isChecked() ? "1" : "0");

        _gateOutWork.setDomesticProduct(chkCircle.isChecked() ? "1" : "0");
        _gateOutWork.setOriginalContractorCD(getContractorCodeByName(tvContractor.getText().toString()));
        _gateOutWork.setGateRemarks(etNotes.getText().toString());
        _gateOutWork.setShippingCd(tvShippingCd.getText().toString());
        _gateOutWork.setSeal1(etSealNo1Reason.getText().toString());
        _gateOutWork.setSeal2(etSealNo2Reason.getText().toString());
        _gateOutWork.setSeal3(etSealNo3Reason.getText().toString());
        GateOutWorkConf gateOutWorkConf = config.getGateOutWorkConfSetting();
        gateOutWorkConf.setGateOutWork(_gateOutWork);
        config.setGateOutWorkConfSetting(gateOutWorkConf);
    }

    private void setSealNo1CheckChange(boolean isChecked){
        if (isChecked) {
            chkSealNo1Reason.setChecked(false);
            etSealNo1Reason.setEnabled(true);
            spSealNo1List.clear();
            List<String[]> resealSeasonList = config.getResealReasonList();
            List<ResealReason> resealReasons = getResealReasons(resealSeasonList);
            List<String> resealReasonsNameList = new ArrayList<>();
            for (ResealReason resealReason : resealReasons) {
                resealReasonsNameList.add(resealReason.getResealReasonCode());
            }
            spSealNo1List.addAll(resealReasonsNameList);
            spSealNo1Adapter.notifyDataSetChanged();
        } else {
            etSealNo1Reason.setEnabled(false);
            spSealNo1List.clear();
            spSealNo1Adapter.notifyDataSetChanged();
        }
    }

    private void setSealNo2CheckChange(boolean isChecked) {
        if (isChecked) {
            chkSealNo2Reason.setChecked(false);
            etSealNo2Reason.setEnabled(true);
            spSealNo2List.clear();
            List<String[]> resealSeasonList = config.getResealReasonList();
            List<ResealReason> resealReasons = getResealReasons(resealSeasonList);
            List<String> resealReasonsNameList = new ArrayList<>();
            for (ResealReason resealReason : resealReasons) {
                resealReasonsNameList.add(resealReason.getResealReasonCode());
            }
            spSealNo2List.addAll(resealReasonsNameList);
            spSealNo2Adapter.notifyDataSetChanged();
        } else {
            etSealNo2Reason.setEnabled(false);
            spSealNo2List.clear();
            spSealNo2Adapter.notifyDataSetChanged();
        }
    }

    private void setSealNo3CheckChange(boolean isChecked) {
        if (isChecked) {
            chkSealNo3Reason.setChecked(false);
            etSealNo3Reason.setEnabled(true);
            spSealNo3List.clear();
            List<String[]> resealSeasonList = config.getResealReasonList();
            List<ResealReason> resealReasons = getResealReasons(resealSeasonList);
            List<String> resealReasonsNameList = new ArrayList<>();
            for (ResealReason resealReason : resealReasons) {
                resealReasonsNameList.add(resealReason.getResealReasonCode());
            }
            spSealNo3List.addAll(resealReasonsNameList);
            spSealNo3Adapter.notifyDataSetChanged();
        } else {
            etSealNo3Reason.setEnabled(false);
            spSealNo3List.clear();
            spSealNo3Adapter.notifyDataSetChanged();
        }
    }

    private void bindEIR3Buttons(String selectedGate) {
        String leftButtonText = null;
        String rightButtonText = null;

        DialogSetting dialogSetting = config.getDialogSetting();
        eirPrinterList = dialogSetting.getEirPrinterList();
        Gate selectedGateObj = config.getGate(selectedGate);

        if (selectedGateObj == null) {
            if (selectedGate.equals("A1")) {
                leftButtonText = "EIR3";
                rightButtonText = "EIR4";
            } else {
                leftButtonText = "EIR9";
                rightButtonText = "EIR10";
            }
        } else {
            leftButtonText = selectedGateObj.getPrinter1().getPrinterName();
            rightButtonText = selectedGateObj.getPrinter2().getPrinterName();
        }

        if (leftButtonText == null) {
            btnEIRLeft.setVisibility(View.INVISIBLE);
        } else {
            btnEIRLeft.setVisibility(View.VISIBLE);
            btnEIRLeft.setText(leftButtonText);
        }

        if (rightButtonText == null) {
            btnEIRRight.setVisibility(View.INVISIBLE);
        } else {
            btnEIRRight.setVisibility(View.VISIBLE);
            btnEIRRight.setText(rightButtonText);
        }
    }

    private String getSelectedGate() {
        return config.getGateNo();
    }

    public String getOPIDFromLine(String[] line) {
        if (line.length > 0) {
            return line[0];
        }
        return null;
    }

    public String getOPCodeFromLine(String[] line) {
        if (line.length > 1) {
            return line[1];
        }
        return null;
    }

    public String getOPNAMEFromLine(String[] line) {
        if (line.length > 2) {
            return line[2];
        }
        return null;
    }

    public String getOpShortNameFromLine(String[] line) {
        if (line.length > 3) {
            return line[3];
        }
        return null;
    }

    public String getResealReasonID(String[] line) {
        if (line.length > 0) {
            return line[0];
        }
        return null;
    }

    public String getResealReasonCode(String[] line) {
        if (line.length > 1) {
            return line[1];
        }
        return null;
    }

    public String getResealReasonName(String[] line) {
        if (line.length > 2) {
            return line[2];
        }
        return null;
    }

    public String getErrorMessage(int errorCode){
        return switch (errorCode) {
            case ERR_CONF_3147031 -> getString(R.string.error_147031_msg);
            case ERR_CONF_3147032 -> getString(R.string.error_147032_msg);
            case ERR_CONF_3147033 -> getString(R.string.error_147033_msg);
            case ERR_CONF_3147034 -> getString(R.string.error_147034_msg);
            case ERR_CONF_3147035 -> getString(R.string.error_147035_msg);
            case ERR_CONF_3147036 -> getString(R.string.error_147036_msg);
            case ERR_CONF_3147037 -> getString(R.string.error_147037_msg);
            case ERR_CONF_3147038 -> getString(R.string.error_147038_msg);
            case ERR_CONF_3147039 -> getString(R.string.error_147039_msg);
            default -> getString(R.string.error_connection_failed_msg);
        };
    }
}
