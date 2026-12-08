package cts.android.gatechecker.activity;

import android.annotation.SuppressLint;
import android.content.Intent;
import android.graphics.BitmapFactory;
import android.graphics.Color;
import android.os.Bundle;
import android.util.Pair;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.RelativeLayout;
import android.widget.Spinner;
import android.widget.TextView;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.config.DamageInfoOccurrence;
import cts.android.gatechecker.config.DamageLocation;
import cts.android.gatechecker.config.DamageType;
import cts.android.gatechecker.main.ReceiveMessageAdapter;
import cts.android.gatechecker.message.ContainerCheckReq;
import cts.android.gatechecker.message.DamageInfo;
import cts.android.gatechecker.message.GateOutWork;
import cts.android.gatechecker.message.GateOutWorkConf;
import cts.android.gatechecker.utility.CtsUtility;

public class DamageInputActivity extends BaseActivity implements View.OnClickListener, View.OnFocusChangeListener {
    private static final String[] DAMAGE_SCALES_ARRAY = {" *", "マイナー", "ヘビー"};
    private static final Map<String, Integer> DAMAGE_SCALE_MAP = new HashMap<>();

    static {
        DAMAGE_SCALE_MAP.put(" *", 3);
        DAMAGE_SCALE_MAP.put("マイナー", 1);
        DAMAGE_SCALE_MAP.put("ヘビー", 2);
    }

    private final int _maxDamageCount = 9;
    private final float _rectangleWidth = 120;
    private final float _rectangleHeight = 60;
    private final float _marginXOffset = _rectangleWidth / 2;
    private final float _marginYOffset = _rectangleHeight / 2;
    private final String leftDmgCode = "L";
    private final List<DamageInfo> _removedDamageInfoList = new ArrayList<>();
    Button btnDelete, btnX, btnSave, btnCancel;
    Button btnLeft, btnRight, btnRoof, btnBottomSurface, btnFrontDoor;
    Button btnMoveLeft, btnMoveRight;
    TextView tvSelectedDamageLOCCode, tvLeftImgTitle, tvRightImgTitle;
    ImageView imgDamageImage;
    EditText edtDamageRemark, edt1, edt2, edt3, edt4, edt5, edt6, edt7, edt8, edt9;
    Spinner spDamageTypes, spDamagescales;
    ConfigurationManager config;
    float textSizeInSp = 15f;
    float dmgBlockTextSizeInPx;
    BitmapFactory.Options options;
    private GateOutWorkConf _gateOutWorkConf;
    private DamageInfoOccurrence _damageInfoOccurrence;
    private FrameLayout frameLayout;
    private String _selectedDamageTypeCode = null;
    private String _selectedDamageScale = null;
    private String _selectedDamageLocCode = null;
    private List<DamageInfo> _damageInfos = null;
    private List<List<DamageInfo>> _tempDamageInfos = null;
    private List<DamageInfo> _initialDamgeInfoList = new ArrayList<>();
    private List<String> _currentSequenceDamageTypeCodes = null;
    private List<DamageLocation> _allDamageLocations = null;
    private int _xDamageCode, _yDamageCode;
    private int _maxSelectedDamageTypeCode = 0;
    private int _countforbutton = 0;
    private boolean _isAlreadyLeftMove = true;
    private boolean _isAlreadyRightMove = false;
    private boolean isCancelAction = false;
    private boolean _isSpinnerBeingSetProgrammatically = false;
    private float density;
    private EditText _currentFocusedEditText = null;

    @Override
    protected Button getBackButton() {
        return btnCancel;
    }

    @SuppressLint("ClickableViewAccessibility")
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_damage_input);
        config = new ConfigurationManager(this);

        options = new BitmapFactory.Options();
        options.inJustDecodeBounds = true;

        density = getResources().getDisplayMetrics().density;
        _currentSequenceDamageTypeCodes = new ArrayList<>();
        dmgBlockTextSizeInPx = textSizeInSp * density;

        btnDelete = findViewById(R.id.btnDelete);
        btnX = findViewById(R.id.btnX);
        btnSave = findViewById(R.id.btnSave);
        btnCancel = findViewById(R.id.btnCancel);
        btnLeft = findViewById(R.id.btnLeft);
        btnLeft.setOnClickListener(this);
        btnRight = findViewById(R.id.btnRight);
        btnRight.setOnClickListener(this);
        btnRoof = findViewById(R.id.btnRoof);
        btnRoof.setOnClickListener(this);
        btnBottomSurface = findViewById(R.id.btnBottomSurface);
        btnBottomSurface.setOnClickListener(this);
        btnFrontDoor = findViewById(R.id.btnFrontDoor);
        btnFrontDoor.setOnClickListener(this);
        frameLayout = findViewById(R.id.layoutWithImage);
        imgDamageImage = findViewById(R.id.imgDamageImage);
        imgDamageImage.setBackgroundResource(R.drawable.imgleft);
        setFrameLayoutSize(R.drawable.imgleft);

        btnMoveLeft = findViewById(R.id.btnMoveLeft);
        btnMoveRight = findViewById(R.id.btnMoveRight);
        edt1 = findViewById(R.id.edt1);
        edt2 = findViewById(R.id.edt2);
        edt3 = findViewById(R.id.edt3);
        edt4 = findViewById(R.id.edt4);
        edt5 = findViewById(R.id.edt5);
        edt6 = findViewById(R.id.edt6);
        edt7 = findViewById(R.id.edt7);
        edt8 = findViewById(R.id.edt8);
        edt9 = findViewById(R.id.edt9);
        makeReadOnly(edt1);
        makeReadOnly(edt2);
        makeReadOnly(edt3);
        makeReadOnly(edt4);
        makeReadOnly(edt5);
        makeReadOnly(edt6);
        makeReadOnly(edt7);
        makeReadOnly(edt8);
        makeReadOnly(edt9);
        edt1.setOnFocusChangeListener(this);
        edt2.setOnFocusChangeListener(this);
        edt3.setOnFocusChangeListener(this);
        edt4.setOnFocusChangeListener(this);
        edt5.setOnFocusChangeListener(this);
        edt6.setOnFocusChangeListener(this);
        edt7.setOnFocusChangeListener(this);
        edt8.setOnFocusChangeListener(this);
        edt9.setOnFocusChangeListener(this);

        tvSelectedDamageLOCCode = findViewById(R.id.tvSelectedDamageLOCCode);
        tvLeftImgTitle = findViewById(R.id.tvLeftImgTitle);
        tvRightImgTitle = findViewById(R.id.tvRightImgTitle);
        edtDamageRemark = findViewById(R.id.edtWidthHeightResult);
        disableSoftInputKeyboardForEditTextControls();
        spDamageTypes = findViewById(R.id.spDamageTypes);
        spDamagescales = findViewById(R.id.spDamagescales);
        spDamageTypes.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View selectedItemView, int position, long id) {
                if (_isSpinnerBeingSetProgrammatically) {
                    // Reset the flag and ignore this event
                    _isSpinnerBeingSetProgrammatically = false;
                    return;
                }
                Object b = parent.getItemAtPosition(position);
                String[] selectedDamageTypeCode = b.toString().split("/");
                if (position > 0) {
                    _selectedDamageTypeCode = selectedDamageTypeCode[0];

                    if (_currentFocusedEditText != null) {
                        String code = _currentFocusedEditText.getText().toString().trim();
                        if (!code.isEmpty()) {
                            tvSelectedDamageLOCCode.setText(code);
                        } else {
                            tvSelectedDamageLOCCode.setText(_selectedDamageTypeCode);
                        }
                    } else {
                        tvSelectedDamageLOCCode.setText(_selectedDamageTypeCode);
                    }
                    setLastEditedDamageInfoToOccurrenceTemp();

                } else {
                    tvSelectedDamageLOCCode.setText(null);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parentView) {
                // NOTHING
            }
        });

        spDamagescales.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View selectedItemView, int position, long id) {
                setLastEditedDamageInfoToOccurrenceTemp();
                String selectedItem = (String) parent.getItemAtPosition(position);
                _selectedDamageScale = String.valueOf(DAMAGE_SCALE_MAP.get(selectedItem));
            }

            @Override
            public void onNothingSelected(AdapterView<?> parentView) {
                // NOTHING
            }
        });
        //ダメージ情報の詳細を UI にバインドします
        bindDamageInfoDetailsToUi();
        //btnOk をクリックして、サーバーにメッセージ 14703 を送信するため、ダメージ情報を設定します
        btnSave.setOnClickListener(c -> {
            updateDamageInfo();
            sendToServer();
        });
        //コンテナチェックアクティビティに移動します
        btnCancel.setOnClickListener(c -> {
            isCancelAction = true;
            updateDamageInfo();
            sendToServer();
        });

        btnDelete.setOnClickListener(c -> {
            clearBindData();
        });

        imgDamageImage.setOnTouchListener((v, event) -> {
            if (null == _selectedDamageTypeCode || spDamageTypes.getSelectedItemPosition() == 0) {
                showMessage("ダメージタイプが選択されていません。");
                return false;
            }
            if (_currentSequenceDamageTypeCodes.size() == _maxDamageCount) {
                showMessage("ダメージ情報は最大9件しか設定できません。");
                return false;
            }
            dmgBlockTextSizeInPx = 15f * density;
            int displayWidth = imgDamageImage.getWidth();
            int displayHeight = imgDamageImage.getHeight();

            float displayWidthDp = CtsUtility.pxToDp(this, displayWidth);
            float displayHeightDp = CtsUtility.pxToDp(this, displayHeight);

            float scaleX = displayWidthDp / displayWidth;
            float scaleY = displayHeightDp / displayHeight;

            if (event.getAction() == MotionEvent.ACTION_DOWN) {
                int clickX = Math.round(event.getX() - _marginXOffset);
                int clickY = Math.round(event.getY() - _marginYOffset);

                clickX = clampCoordinate(clickX, _rectangleWidth, displayWidth);
                clickY = clampCoordinate(clickY, _rectangleHeight, displayHeight);

                int x = Math.round(clickX);
                int y = Math.round(clickY);

                int originalX = (int) (x * scaleX);
                int originalY = (int) (y * scaleY);

                if (!hasTextBlockAlreadyExistsAtPosition(x, y)) {
                    setLastEditedDamageInfoToOccurrenceTemp();
                    _xDamageCode = originalX;
                    _yDamageCode = originalY;

                    setAllDamageTypeSequenceBySelectedDamageTypeCode();
                    String getLastDamageType = _selectedDamageTypeCode + _maxSelectedDamageTypeCode;
                    tvSelectedDamageLOCCode.setText(getLastDamageType);
                    createDamageTextBlockByXYTypeCode(x, y, getLastDamageType);
                }
            }
            bindSequenceDamageTypesToEditTextControls();
            clearEditTextFocus();
            return false;
        });
        //幅と高さの間の X 値を設定します (例: 40x80)
        btnX.setOnClickListener(c -> {
            String width = edtDamageRemark.getText().toString();
            edtDamageRemark.setText(width + "x");
            edtDamageRemark.setSelection(edtDamageRemark.getText().length());
        });

        btnMoveRight.setOnClickListener(c -> {
            try {
                clearEditTextFocus();
                edtDamageRemark.setText("");
                _isAlreadyLeftMove = false;
                if (_isAlreadyRightMove) {
                    showMessage("右への移動はできません。");
                    return;
                }
                setLastEditedDamageInfoToOccurrenceTemp();
                _isAlreadyRightMove = true;
                moveRightSelectedChange();
                tvSelectedDamageLOCCode.setText(null);
            } catch (Exception e) {
                log.errorLog(e);
            }
        });

        btnMoveLeft.setOnClickListener(c -> {
            try {
                clearEditTextFocus();
                edtDamageRemark.setText("");
                _isAlreadyRightMove = false;
                if (_isAlreadyLeftMove) {
                    showMessage("左への移動はできません。");
                    return;
                }
                setLastEditedDamageInfoToOccurrenceTemp();
                _isAlreadyLeftMove = true;
                moveLeftSelectedChange();
                tvSelectedDamageLOCCode.setText(null);
            } catch (Exception e) {
                log.errorLog(e);
            }
        });

        setReceiveMessageAdapter();
    }

    private void setReceiveMessageAdapter() {
        adapter = new ReceiveMessageAdapter() {
            @Override
            public void onReceiveGateOutWork(boolean isSucceed, int errorCode) {
                if (!isSucceed) {
                    isCancelAction = false;
                    showMessage(getString(R.string.error_connection_failed_msg));
                } else {
                    _removedDamageInfoList.clear();
                    _initialDamgeInfoList = config.getGateOutWorkConfSetting().getDamageInfos();

                    _initialDamgeInfoList.forEach(dmgInfo ->
                            dmgInfo.setOriginalDmgTypeLabel(dmgInfo.getDmgTypeLabel())
                    );

                    _tempDamageInfos.forEach(damageList ->
                            damageList.forEach(damage ->
                                    damage.setOriginalDmgTypeLabel(damage.getDmgTypeLabel())
                            )
                    );
                    showMessage(getString(R.string.data_save_success_msg));

                    if (isCancelAction) {
                        navigateBackToPreviousScreen();
                    }
                }
            }
        };
        mc.setOnReceiveMessageListener(adapter);
    }

    private void navigateBackToPreviousScreen() {
        Intent intent = new Intent(this, ContainerCheckActivity.class);
        String cardNo = getIntent().getStringExtra("cardNo");
        String containerNo = getIntent().getStringExtra("containerNo");

        if (cardNo != null) intent.putExtra("cardNo", cardNo);
        if (containerNo != null) intent.putExtra("containerNo", containerNo);
        startActivity(intent);
        this.finish();
    }

    private void sendToServer() {
        try {
            ContainerCheckReq containerCheckReq = getContainerCheckReq();
            //send the server the edited gate out work request to by (14703)
            // 編集したゲートアウト作業リクエストをサーバーに送信します (MessageId - 14703)
            mc.sendContainerCheckByGateRegisterTypePrinterNoWorkOut(containerCheckReq);
        } catch (Exception e) {
            showMessage(getString(R.string.error_connection_failed_msg));
            log.errorLog(e);
        }
    }

    private ContainerCheckReq getContainerCheckReq() {
        String gateNo = config.getGateNo();
        String registerType = "0";
        String noPrinterNo = "";

        GateOutWorkConf gateOutWorkConf = config.getGateOutWorkConfSetting();
        List<DamageInfo> dmgInfoList = gateOutWorkConf.getDamageInfos();
        dmgInfoList.addAll(_removedDamageInfoList);

        GateOutWork gateOutWork = gateOutWorkConf.getGateOutWork();
        gateOutWork.setDamageCnt(Integer.toString(dmgInfoList.size()));

        gateOutWorkConf.setGateOutWork(gateOutWork);
        gateOutWorkConf.setDamageInfos(dmgInfoList);

        ContainerCheckReq containerCheckReq = new ContainerCheckReq();
        containerCheckReq.setGatNo(gateNo);
        containerCheckReq.setRegisterType(registerType);
        containerCheckReq.setPrinterNo(noPrinterNo);
        containerCheckReq.setGateOutWorkConf(gateOutWorkConf);

        return containerCheckReq;
    }

    private void updateDamageInfo() {
        setLastEditedDamageInfoToOccurrenceTemp();
        ArrayList<DamageInfo> damageInfos = collectDamageInfos();
        GateOutWorkConf gateOutWorkConf = config.getGateOutWorkConfSetting();
        GateOutWork gateOutWork = gateOutWorkConf.getGateOutWork();
        gateOutWork.setDamageScale(_selectedDamageScale);
        gateOutWorkConf.setDamageInfos(damageInfos);
        gateOutWorkConf.setGateOutWork(gateOutWork);
        gateOutWork.setDamageInfos(gateOutWorkConf.getDamageInfos());
        int dmgCount = gateOutWork.getDamageInfos().size();
        gateOutWork.setDamageCnt(String.valueOf(dmgCount));

        config.setGateOutWorkConfSetting(gateOutWorkConf);
    }

    private ArrayList<DamageInfo> collectDamageInfos() {
        ArrayList<DamageInfo> damageInfos = new ArrayList<>();
        _tempDamageInfos.forEach(damageInfos::addAll);

        Map<String, Integer> orderMap = new HashMap<>();
        for (int i = 0; i < _currentSequenceDamageTypeCodes.size(); i++) {
            orderMap.put(_currentSequenceDamageTypeCodes.get(i), i);
        }

        damageInfos.sort(Comparator.comparingInt(d ->
                orderMap.getOrDefault(d.getDmgTypeLabel(), Integer.MAX_VALUE)
        ));

        for (int i = 0; i < damageInfos.size(); i++) {
            damageInfos.get(i).setDmgOrder(i + 1);
        }

        for (int i = 0; i < damageInfos.size(); i++) {
            System.out.println(damageInfos.get(i).getDmgOrder());
        }

        return damageInfos;
    }

    private void bindSequenceDamageTypesToEditTextControls() {
        for (int i = 0; i < _currentSequenceDamageTypeCodes.size(); i++) {
            String damageLocationType = _currentSequenceDamageTypeCodes.get(i);//C1
            if (i == 0) edt1.setText(damageLocationType);
            else if (i == 1) edt2.setText(damageLocationType);
            else if (i == 2) edt3.setText(damageLocationType);
            else if (i == 3) edt4.setText(damageLocationType);
            else if (i == 4) edt5.setText(damageLocationType);
            else if (i == 5) edt6.setText(damageLocationType);
            else if (i == 6) edt7.setText(damageLocationType);
            else if (i == 7) edt8.setText(damageLocationType);
            else if (i == 8) edt9.setText(damageLocationType);
        }
    }

    private boolean hasTextBlockAlreadyExistsAtPosition(float x, float y) {
        List<DamageInfo> damageInfos = getTempDamageInfoByLocationCode(_selectedDamageLocCode);
        for (DamageInfo damageInfo : damageInfos) {
            float xValue = Math.abs(Float.parseFloat(damageInfo.getDmgPOSX()) - x);
            float yValue = Math.abs(Float.parseFloat(damageInfo.getDmgPOSY()) - y);
            if (xValue < 10 && yValue < 10) {
                return true;
            }
        }
        return false;
    }

    private void moveRightSelectedChange() {
        setDamageLocationButtonsText(2);
        changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false);
        bindEditTextControlsAndTextBlockBySelectedDamageLocCodeAndDamageInfos();
    }

    private void moveLeftSelectedChange() {
        setDamageLocationButtonsText(0);
        changeDamageLocationButtonsStatus(Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
        bindEditTextControlsAndTextBlockBySelectedDamageLocCodeAndDamageInfos();
    }

    private void disableSoftInputKeyboardForEditTextControls() {
        disableSoftInputKeyboard(edtDamageRemark);
        disableSoftInputKeyboard(edt1);
        disableSoftInputKeyboard(edt2);
        disableSoftInputKeyboard(edt3);
        disableSoftInputKeyboard(edt4);
        disableSoftInputKeyboard(edt5);
        disableSoftInputKeyboard(edt6);
        disableSoftInputKeyboard(edt7);
        disableSoftInputKeyboard(edt8);
        disableSoftInputKeyboard(edt9);
    }

    private void bindDamageInfoDetailsToUi() {
        //Sessionオブジェクトのcsv読み込みデータから全ダメージ箇所を取得します
        _allDamageLocations = config.getDamageLocationList();
        Collections.sort(_allDamageLocations);
        _tempDamageInfos = new ArrayList<>();
        //Sessionオブジェクトのcsv読み込みデータから全ダメージタイプを取得します
        List<String> damageCodeNames = new ArrayList<>();
        damageCodeNames.add("");
        List<DamageType> damageTypes = config.getDamageTypeList();
        Collections.sort(damageTypes);
        for (DamageType damageType : damageTypes) {
            damageCodeNames.add(damageType.getDmgTypeCode() + "/" + damageType.getDmgTypeName());
        }
        ArrayAdapter<String> adapter = new ArrayAdapter<>(this, R.layout.spinner_item, damageCodeNames);
        spDamageTypes.setAdapter(adapter);
        ArrayAdapter<String> damageScaleadapter = new ArrayAdapter<>(this, R.layout.spinner_item, DAMAGE_SCALES_ARRAY);
        spDamagescales.setAdapter(damageScaleadapter);
        //Session（共有設定）からダメージ情報を取得します
        _damageInfos = config.getGateOutWorkConfSetting().getDamageInfos();


        //Session（共有設定）からゲートアウト作業の設定を取得します
        _gateOutWorkConf = config.getGateOutWorkConfSetting();
        //ボタン（ダメージ位置）のバインディングを実施します
        setDamageLocationButtonsText(0);
        //サーバーデータから全ダメージ情報を取得します
        setTempDamageInfoFromServerData();
        setLeftDamageLocationButtonIsSelected();

        if (!_damageInfos.isEmpty()) {
            List<DamageInfo> leftDamages = new ArrayList<>();
            for (List<DamageInfo> dmgInfoList : _tempDamageInfos) {
                if (dmgInfoList.get(0).getDmgLocCode().equals(leftDmgCode)) {
                    leftDamages = dmgInfoList;
                    break;
                }
            }

            List<DamageInfo> AllDamageInfoList = new ArrayList<>();
            for (List<DamageInfo> infoList : _tempDamageInfos) {
                AllDamageInfoList.addAll(infoList);
            }
            getCountedDamageTypeCodes((ArrayList<DamageInfo>) AllDamageInfoList);
            List<String> orderedDmgTypeCodes = getDmgTypeCodesOrder(AllDamageInfoList);
            setSequenceDamageTypeCodesToEditTextControls(orderedDmgTypeCodes);

            if (!leftDamages.isEmpty()) {
                //「左側」ボタンが選択された状態に設定します
                List<String> sequenceDamageTypeCodesWithoutSorting = getCountedDamageTypeCodesWithoutSorting((ArrayList<DamageInfo>) leftDamages);
                setTextBlockByDamageInfosAndSequenceDamageTypeCodes(leftDamages, sequenceDamageTypeCodesWithoutSorting);
            }
        }

        // ゲートアウト作業に応じて、選択した値の ダメージ規模を設定します
        String damageScale = _gateOutWorkConf.getGateOutWork().getDamageScale();
        if (damageScale != null && !damageScale.isBlank()) {
            try {
                int dmgScale = Integer.parseInt(damageScale);
                String selectedKey = DAMAGE_SCALE_MAP.entrySet().stream()
                        .filter(entry -> entry.getValue() == dmgScale)
                        .map(Map.Entry::getKey)
                        .findFirst()
                        .orElse(null);

                if (selectedKey != null) {
                    int position = Arrays.asList(DAMAGE_SCALES_ARRAY).indexOf(selectedKey);
                    if (position >= 0) {
                        spDamagescales.setSelection(position);
                    }
                }
            } catch (NumberFormatException e) {
                log.errorLog(e);
            }
        }
    }

    private void setTextBlockByDamageInfosAndSequenceDamageTypeCodes(List<DamageInfo> dmgInfoList, List<String> sequenceDamageTypeCodes) {
        try {
            for (int i = 0; i < dmgInfoList.size(); i++) {
                DamageInfo info = dmgInfoList.get(i);

                Pair<Integer, Integer> imgDimensions = getImageWidthHeight(info.getDmgLocCode());
                int imgWidth = imgDimensions.first;
                int imgHeight = imgDimensions.second;

                int displayWidth = CtsUtility.dpToPx(this, imgWidth);
                int displayHeight = CtsUtility.dpToPx(this, imgHeight);

                int x = clampCoordinate(CtsUtility.dpToPx(this, Float.parseFloat(info.getDmgPOSX())), _rectangleWidth, displayWidth);
                int y = clampCoordinate(CtsUtility.dpToPx(this, Float.parseFloat(info.getDmgPOSY())), _rectangleHeight, displayHeight);

                createDamageTextBlockByXYTypeCode(x, y, sequenceDamageTypeCodes.get(i));
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    private void createDamageTextBlockByXYTypeCode(float x, float y, String damageTypeCode) {
        TextView textView = new TextView(DamageInputActivity.this);
        textView.setText(damageTypeCode);
        textView.setTextColor(Color.RED);
        textView.setBackgroundColor(Color.YELLOW);
        textView.setWidth((int) _rectangleWidth);
        textView.setHeight((int) _rectangleHeight);
        textView.setIncludeFontPadding(false);
        textView.setTextSize(TypedValue.COMPLEX_UNIT_PX, dmgBlockTextSizeInPx);
        textView.setGravity(Gravity.CENTER);
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(RelativeLayout.LayoutParams.WRAP_CONTENT, RelativeLayout.LayoutParams.WRAP_CONTENT);
        layoutParams.leftMargin = (int) x;
        layoutParams.topMargin = (int) y;
        frameLayout.addView(textView, layoutParams);
    }

    private void setTempDamageInfoFromServerData() {
        try {
            for (DamageLocation damageLocation : _allDamageLocations) {
                List<DamageInfo> damageInfos = getDamageInfoByCode(damageLocation.getDmgLocCode());

                if (!damageInfos.isEmpty()) {
                    for (DamageInfo dmgInfo : damageInfos) {
                        dmgInfo.setOriginalDmgTypeLabel(dmgInfo.getDmgTypeLabel());
                    }
                    _tempDamageInfos.add(damageInfos);
                    _initialDamgeInfoList.addAll(damageInfos);
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }

    }

    private void setDamageLocationButtonsText(int i) {
        for (; i < _allDamageLocations.size(); i++) {
            String damageLocName = _allDamageLocations.get(i).getDmgLocName().substring(0, 2);
            ++_countforbutton;
            if (1 == _countforbutton) btnLeft.setText(damageLocName);
            else if (2 == _countforbutton) btnRight.setText(damageLocName);
            else if (3 == _countforbutton) btnRoof.setText(damageLocName);
            else if (4 == _countforbutton) btnBottomSurface.setText(damageLocName);
            else if (5 == _countforbutton) btnFrontDoor.setText(damageLocName);
        }
    }

    private void setSequenceDamageTypeCodesToEditTextControls(List<String> sequenceDamageTypeCodes) {
        // Add damage type codes to _currentSequenceDamageTypeCodes without duplicates and without sorting
        for (String code : sequenceDamageTypeCodes) {
            if (!_currentSequenceDamageTypeCodes.contains(code)) {
                _currentSequenceDamageTypeCodes.add(code);
            }
        }

        // Set values to EditText controls in the order they appear
        for (int i = 0; i < _currentSequenceDamageTypeCodes.size(); i++) {
            String damageLocationType = _currentSequenceDamageTypeCodes.get(i);

            switch (i) {
                case 0:
                    edt1.setText(damageLocationType);
                    break;
                case 1:
                    edt2.setText(damageLocationType);
                    break;
                case 2:
                    edt3.setText(damageLocationType);
                    break;
                case 3:
                    edt4.setText(damageLocationType);
                    break;
                case 4:
                    edt5.setText(damageLocationType);
                    break;
                case 5:
                    edt6.setText(damageLocationType);
                    break;
                case 6:
                    edt7.setText(damageLocationType);
                    break;
                case 7:
                    edt8.setText(damageLocationType);
                    break;
                case 8:
                    edt9.setText(damageLocationType);
                    break;
            }
        }
    }

    private void clearEditTextFocus() {
        View currentFocusView = getCurrentFocus();
        if (currentFocusView instanceof EditText) {
            EditText focusedEditText = (EditText) currentFocusView;
            if (focusedEditText.isCursorVisible()) {
                focusedEditText.clearFocus();
            }
        }
    }

    private void handleCursorAndRemark(int edtNo) {
        int maxEdtCount = 9;

        if (edtNo > maxEdtCount) {
            clearEditTextFocus();
            edtDamageRemark.setText(null);
        } else {
            setCursorToEditTextControl(edtNo);
        }
    }

    private void setCursorToEditTextControl(int edtNo) {
        switch (edtNo) {
            case 1:
                edt1.requestFocus();
                break;
            case 2:
                edt2.requestFocus();
                break;
            case 3:
                edt3.requestFocus();
                break;
            case 4:
                edt4.requestFocus();
                break;
            case 5:
                edt5.requestFocus();
                break;
            case 6:
                edt6.requestFocus();
                break;
            case 7:
                edt7.requestFocus();
                break;
            case 8:
                edt8.requestFocus();
                break;
            case 9:
                edt9.requestFocus();
                break;
        }
    }

    private void setLeftDamageLocationButtonIsSelected() {
        imgDamageImage.setBackgroundResource(R.drawable.imgleft);
        setFrameLayoutSize(R.drawable.imgleft);

        _selectedDamageLocCode = getDamageLocationCodeByName(btnLeft.getText().toString().trim());
        changeDamageLocationButtonsStatus(Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
    }

    private void changeDamageLocationButtonsStatus(int leftColor, boolean leftFlag, int rightColor, boolean rightFlag, int roofColor, boolean roofFlag, int bottomColor, boolean bottomFlag, int frontDoorColor, boolean frontDoorFlag) {
        // フレーム レイアウトをリセットし、そのフレームに画像ビューを追加します
        frameLayout.removeAllViews();
        frameLayout.addView(imgDamageImage);

        btnLeft.setBackgroundColor(leftColor);
        btnLeft.setSelected(leftFlag);
        btnRight.setBackgroundColor(rightColor);
        btnRight.setSelected(rightFlag);
        btnRoof.setBackgroundColor(roofColor);
        btnRoof.setSelected(roofFlag);
        btnBottomSurface.setBackgroundColor(bottomColor);
        btnBottomSurface.setSelected(bottomFlag);
        btnFrontDoor.setBackgroundColor(frontDoorColor);
        btnFrontDoor.setSelected(frontDoorFlag);
        BindImageViewBySelectedButton();
    }

    private void BindImageViewBySelectedButton() {
        if (btnLeft.isSelected()) {
            _selectedDamageLocCode = getDamageLocationCodeByName(btnLeft.getText().toString().trim());
        } else if (btnRight.isSelected()) {
            _selectedDamageLocCode = getDamageLocationCodeByName(btnRight.getText().toString().trim());
        } else if (btnRoof.isSelected()) {
            _selectedDamageLocCode = getDamageLocationCodeByName(btnRoof.getText().toString().trim());
        } else if (btnBottomSurface.isSelected()) {
            _selectedDamageLocCode = getDamageLocationCodeByName(btnBottomSurface.getText().toString().trim());
        } else if (btnFrontDoor.isSelected()) {
            _selectedDamageLocCode = getDamageLocationCodeByName(btnFrontDoor.getText().toString().trim());
        }

        setDamageImageByLocationCode(_selectedDamageLocCode);
    }

    private void setDamageImageByLocationCode(String selectedDmgCode) {
        switch (selectedDmgCode) {
            case "L":
                setDamageImage(R.drawable.imgleft, false, false);
                break;
            case "R":
                setDamageImage(R.drawable.imgright, false, false);
                break;
            case "T":
                setDamageImage(R.drawable.imgtoproof, false, true);
                break;
            case "B":
                setDamageImage(R.drawable.imgbottomfloor, false, true);
                break;
            case "F":
                setDamageImage(R.drawable.imgfrontend, false, false);
                break;
            case "D":
                setDamageImage(R.drawable.imgrear, false, false);
                break;
            case "I":
                setDamageImage(R.drawable.imginside, false, false);
                break;
            default:
                break;
        }

    }

    private List<DamageInfo> getDamageInfoByCode(String damageCode) {
        return _damageInfos
                .stream()
                .filter(value -> damageCode.equals(value.getDmgLocCode()))
                .collect(Collectors.toList());
    }

    private List<DamageInfo> getTempDamageInfoByLocationCode(String damageLocationCode) {
        List<DamageInfo> collectedDamageInfos = new ArrayList<>();
        for (List<DamageInfo> damageInfos : _tempDamageInfos) {
            collectedDamageInfos.addAll(damageInfos
                    .stream()
                    .filter(value -> damageLocationCode.equals(value.getDmgLocCode()))
                    .collect(Collectors.toList()));
        }
        return collectedDamageInfos;
    }

    private int getTempDamageInfoIndexByLocationCode(String damageLocationCode) {
        int occurencedIndex = -1;
        List<DamageInfo> collectedDamageInfos = new ArrayList<>();
        for (int i = 0; i < _tempDamageInfos.size(); i++) {
            collectedDamageInfos = (_tempDamageInfos.get(i)
                    .stream()
                    .filter(value -> damageLocationCode.equals(value.getDmgLocCode()))
                    .collect(Collectors.toList()));
            if (!collectedDamageInfos.isEmpty()) {
                occurencedIndex = i;
                return occurencedIndex;
            }
        }
        return occurencedIndex;
    }

    private void setAllDamageTypeSequenceBySelectedDamageTypeCode() {
        List<DamageInfo> damageInfosByCode = getTempDamageInfoByLocationCode(_selectedDamageLocCode);
        int index = getTempDamageInfoIndexByLocationCode(_selectedDamageLocCode);
        List<DamageInfo> updatedDamageInfos = setDamageInfosToTempDamageInfos(index, damageInfosByCode);

        List<DamageInfo> allDamageInfoList = new ArrayList<>();
        for (List<DamageInfo> infoList : _tempDamageInfos) {
            allDamageInfoList.addAll(infoList);
        }

        List<String> sequenceDamageTypeCodes = getCountedDamageTypeCodes(new ArrayList<>(allDamageInfoList));

        if (sequenceDamageTypeCodes != null) {
            for (String code : sequenceDamageTypeCodes) {
                if (!_currentSequenceDamageTypeCodes.contains(code)) {
                    _currentSequenceDamageTypeCodes.add(code);
                }
            }
        }
    }

    private List<DamageInfo> setDamageInfosToTempDamageInfos(int index, List<DamageInfo> damageInfosByCode) {
        DamageInfo damageInfo = new DamageInfo();
        damageInfo.setDmgRemarks(edtDamageRemark.getText().toString());
        damageInfo.setDmgPOSX(String.valueOf(_xDamageCode));
        damageInfo.setDmgPOSY(String.valueOf(_yDamageCode));
        damageInfo.setDmgTypeCode(_selectedDamageTypeCode);
        damageInfo.setDmgLocCode(_selectedDamageLocCode);
        damageInfo.setDeleteFlag("0");
        String dmgTypeLabel = getDamageTypeLabel(_tempDamageInfos, _selectedDamageTypeCode);
        damageInfo.setDmgTypeLabel(dmgTypeLabel);
        List<DamageInfo> damageInfos = new ArrayList<>();

        if (-1 == index) {
            damageInfos.add(damageInfo);
            _tempDamageInfos.add(damageInfos);
            edtDamageRemark.setText(null);
            return damageInfos;
        } else {
            damageInfosByCode.add(damageInfo);
            _tempDamageInfos.set(index, damageInfosByCode);
            edtDamageRemark.setText(null);
            return damageInfosByCode;
        }
    }

    private String getDamageLocationCodeByName(String damageLocName) {
        //Sessionオブジェクトのcsv読み込みデータから全ダメージ箇所を取得します
        for (DamageLocation damageLocation : _allDamageLocations) {
            if (damageLocName.equals(damageLocation.getDmgLocName().substring(0, 2)))
                return damageLocation.getDmgLocCode();
        }
        return null;
    }

    private void clearBindData() {
        EditText tempEditText = null;
        String deletedDmgTypeCode = "";

        resetContainerAndDamageType();

        if (edt1.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt1.getText().toString())) {
            tempEditText = edt1;
        } else if (edt2.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt2.getText().toString())) {
            tempEditText = edt2;
        } else if (edt3.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt3.getText().toString())) {
            tempEditText = edt3;
        } else if (edt4.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt4.getText().toString())) {
            tempEditText = edt4;
        } else if (edt5.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt5.getText().toString())) {
            tempEditText = edt5;
        } else if (edt6.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt6.getText().toString())) {
            tempEditText = edt6;
        } else if (edt7.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt7.getText().toString())) {
            tempEditText = edt7;
        } else if (edt8.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt8.getText().toString())) {
            tempEditText = edt8;
        } else if (edt9.isFocused() && removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(edt9.getText().toString())) {
            tempEditText = edt9;
        }
        if (tempEditText == null || tempEditText.getText().length() == 0){
            return;
        } else {
            deletedDmgTypeCode = tempEditText.getText().toString();
            tempEditText.setText(null);
        }
        clearEditTextFocus();
        //ダメージタイプコードを削除した後、UI上にTextBlockを作成します
        List<DamageInfo> selectedDamageInfos = getTempDamageInfoByLocationCode(_selectedDamageLocCode);
        List<DamageInfo> AllDamageInfoList = new ArrayList<>();

        for (List<DamageInfo> infoList : _tempDamageInfos) {
            AllDamageInfoList.addAll(infoList);
        }

        List<String> sequenceDamageTypeCodes = getCountedDamageTypeCodes((ArrayList<DamageInfo>) AllDamageInfoList);

        if (null != sequenceDamageTypeCodes) {
            removeDmgCodeAndShift(_currentSequenceDamageTypeCodes, deletedDmgTypeCode);
            resetAllEditText10Controls();//edit text 10 control to null
            frameLayout.removeAllViews();
            frameLayout.addView(imgDamageImage);
            setSequenceDamageTypeCodesToEditTextControls(sequenceDamageTypeCodes);
            List<String> sequenceDamageTypeCodesWithoutSorting = getCountedDamageTypeCodesWithoutSorting((ArrayList<DamageInfo>) selectedDamageInfos);
            setTextBlockByDamageInfosAndSequenceDamageTypeCodes(selectedDamageInfos, sequenceDamageTypeCodesWithoutSorting);
            BindImageViewBySelectedButton();
        }
    }

    private void resetContainerAndDamageType() {

        spDamageTypes.setSelection(0);
        tvSelectedDamageLOCCode.setText(null);
        edtDamageRemark.setText(null);
    }

    private boolean removeDamageTypeCodeFromTempDamageInfoByDamageTypeCode(String removedDamageTypeCode) {
        try {
            removeDamageInfoByLabel(removedDamageTypeCode);
            removeTempDamageInfoByLocationAndCode(removedDamageTypeCode);
            return true;
        } catch (Exception e) {
            log.errorLog(e);
            return false;
        }
    }

    private void removeTempDamageInfoByLocationAndCode(String removedDmgTypeLabel) {
        try {
            //B1 .BG1
            int removedDmgLabelLength = removedDmgTypeLabel.length();
            String removedDmgCode = removedDmgTypeLabel.substring(0, removedDmgLabelLength - 1);
            int removedDmgCodeNo = Integer.parseInt(removedDmgTypeLabel.substring(removedDmgLabelLength - 1));

            for (List<DamageInfo> dmgInfoList : _tempDamageInfos) {
                Iterator<DamageInfo> iterator = dmgInfoList.iterator();
                while (iterator.hasNext()) {
                    DamageInfo dmgInfo = iterator.next();

                    String dmgLabel = dmgInfo.getDmgTypeLabel();
                    int dmgLabelLength = dmgLabel.length();
                    String dmgCode = dmgLabel.substring(0, dmgLabelLength - 1);
                    int dmgCodeNo = Integer.parseInt(dmgLabel.substring(dmgLabelLength - 1));

                    if (dmgCode.equals(removedDmgCode)) {
                        if (dmgCodeNo == removedDmgCodeNo) {
                            iterator.remove();
                        } else if (dmgCodeNo > removedDmgCodeNo) {
                            String newDmgCode = dmgCode + (dmgCodeNo - 1);
                            dmgInfo.setDmgTypeLabel(newDmgCode);
                        }
                    }
                }
            }
        } catch (Exception e) {
            log.errorLog(e);
        }
    }

    @Override
    public void onClick(View v) {
        int id = v.getId();
        clearEditTextFocus();
        setLastEditedDamageInfoToOccurrenceTemp();
        if (id == R.id.btnLeft) {
            changeDamageLocationButtonsStatus(Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
        } else if (id == R.id.btnRight) {
            changeDamageLocationButtonsStatus(Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
        } else if (id == R.id.btnRoof) {
            changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false);
        } else if (id == R.id.btnBottomSurface) {
            changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false);
        } else if (id == R.id.btnFrontDoor) {
            changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true);
        }
        bindEditTextControlsAndTextBlockBySelectedDamageLocCodeAndDamageInfos();
        tvSelectedDamageLOCCode.setText(null);
        clearEditTextFocus();
    }

    private void bindEditTextControlsAndTextBlockBySelectedDamageLocCodeAndDamageInfos() {
        edtDamageRemark.setText(null);
        tvSelectedDamageLOCCode.setText(null);

        if (null != _selectedDamageLocCode) {
            List<DamageInfo> damageInfosByCode = getTempDamageInfoByLocationCode(_selectedDamageLocCode);
            List<String> sequenceDamageTypeCodes = getCountedDamageTypeCodes((ArrayList<DamageInfo>) damageInfosByCode);
            if (!sequenceDamageTypeCodes.isEmpty()) {
                setSequenceDamageTypeCodesToEditTextControls(sequenceDamageTypeCodes);
                List<String> sequenceDamageTypeCodesWithoutSorting = getCountedDamageTypeCodesWithoutSorting((ArrayList<DamageInfo>) damageInfosByCode);
                setTextBlockByDamageInfosAndSequenceDamageTypeCodes(damageInfosByCode, sequenceDamageTypeCodesWithoutSorting);
            }
        }
    }

    private void resetAllEditText10Controls() {
        edt1.setText(null);
        edt2.setText(null);
        edt3.setText(null);
        edt4.setText(null);
        edt5.setText(null);
        edt6.setText(null);
        edt7.setText(null);
        edt8.setText(null);
        edt9.setText(null);
    }
    @Override
    public void onFocusChange(View v, boolean hasFocus) {
        if(hasFocus){
            setLastEditedDamageInfoToOccurrenceTemp();
            int id = v.getId();
            List<DamageType> damageTypes = config.getDamageTypeList();
            Collections.sort(damageTypes);
            String code = getCodeFromEditTextById(id);
            if (code != null && !code.isEmpty()) {
                getDamageTypeCodeTempDamageInfos(code);
                int index = getSpinnerIndexFromCode(code, damageTypes);
                _isSpinnerBeingSetProgrammatically = true;
                spDamageTypes.setSelection(index);
                tvSelectedDamageLOCCode.setText(code);
            } else {
                /*spDamageTypes.setSelection(0);*/
                tvSelectedDamageLOCCode.setText(null);
            }
        }else{
            _isSpinnerBeingSetProgrammatically = false;
        }
    }

    private String getCodeFromEditTextById(int id) {
        if (id == R.id.edt1) return edt1.getText().toString().trim();
        if (id == R.id.edt2) return edt2.getText().toString().trim();
        if (id == R.id.edt3) return edt3.getText().toString().trim();
        if (id == R.id.edt4) return edt4.getText().toString().trim();
        if (id == R.id.edt5) return edt5.getText().toString().trim();
        if (id == R.id.edt6) return edt6.getText().toString().trim();
        if (id == R.id.edt7) return edt7.getText().toString().trim();
        if (id == R.id.edt8) return edt8.getText().toString().trim();
        if (id == R.id.edt9) return edt9.getText().toString().trim();
        return null;
    }

    private int getSpinnerIndexFromCode(String code, List<DamageType> damageTypes) {
        if (code == null || code.isEmpty()) return 0; // default to blank
        String codePrefix = (code.length() == 3) ? code.substring(0, 2) : code.substring(0, 1);
        for (int i = 0; i < damageTypes.size(); i++) {
            if (codePrefix.equals(damageTypes.get(i).getDmgTypeCode())) {
                return i + 1; // +1 because index 0 is blank
            }
        }
        return 0; // default if not found
    }

    private boolean setDamageInfoWithRemarkChangeToTempDamageInfos(String damageRemark) {
        try {
            DamageInfo damageInfo = _damageInfoOccurrence.getDamageInfo();
            damageInfo.setDmgRemarks(damageRemark);
            _damageInfoOccurrence.setDamageInfo(damageInfo);
            List<DamageInfo> damageInfos = _damageInfoOccurrence.getDamageInfos();
            damageInfos.set(_damageInfoOccurrence.getOccurrenceIndex(), damageInfo);
            _damageInfoOccurrence.setDamageInfos(damageInfos);
            _tempDamageInfos.set(_damageInfoOccurrence.getTempLevelIndex(), _damageInfoOccurrence.getDamageInfos());
            return true;
        } catch (Exception e) {
            log.errorLog(e);
            return false;
        }
    }

    //仮ダメージ情報からダメージタイプとコードを取得します
    private boolean getDamageTypeCodeTempDamageInfos(String damageTypeCode) {
        try {

            _damageInfoOccurrence = getTempDamageInfoByLocationAndCode(damageTypeCode);
            String dmgLocCode = _damageInfoOccurrence.getDamageInfo().getDmgLocCode();

            if (dmgLocCode.equals("L")) {
                _isAlreadyRightMove = false;
                _isAlreadyLeftMove = true;
                setDamageLocationButtonsText(0);
                changeDamageLocationButtonsStatus(Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
            } else if (dmgLocCode.equals("R")) {
                _isAlreadyRightMove = false;
                _isAlreadyLeftMove = true;
                setDamageLocationButtonsText(0);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false);
            } else if (dmgLocCode.equals("T")) {
                _isAlreadyRightMove = false;
                _isAlreadyLeftMove = true;
                setDamageLocationButtonsText(0);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false, Color.GRAY, false);
            } else if (dmgLocCode.equals("B")) {
                _isAlreadyLeftMove = false;
                _isAlreadyRightMove = true;
                setDamageLocationButtonsText(2);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false);
            } else if (dmgLocCode.equals("F")) {
                _isAlreadyRightMove = false;
                _isAlreadyLeftMove = true;
                setDamageLocationButtonsText(0);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true);
            } else if (dmgLocCode.equals("D")) {
                _isAlreadyRightMove = false;
                _isAlreadyLeftMove = true;
                setDamageLocationButtonsText(0);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true, Color.GRAY, false);
            } else if (dmgLocCode.equals("I")) {
                _isAlreadyLeftMove = false;
                _isAlreadyRightMove = true;
                setDamageLocationButtonsText(2);
                changeDamageLocationButtonsStatus(Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.GRAY, false, Color.YELLOW, true);
            }
            bindEditTextControlsAndTextBlockBySelectedDamageLocCodeAndDamageInfos();

            if (!_damageInfoOccurrence.getDamageInfo().getDmgRemarks().isEmpty()) {
                edtDamageRemark.setText(_damageInfoOccurrence.getDamageInfo().getDmgRemarks());
            }

            return true;
        } catch (Exception e) {
            log.errorLog(e);
            return false;
        }
    }

    private DamageInfoOccurrence getTempDamageInfoByLocationAndCode(String dmgTypeLabel) {
        DamageInfoOccurrence damageInfoOccurence = new DamageInfoOccurrence();
        getTempDamageInfoByLocationCode(_selectedDamageLocCode);
        getTempDamageInfoIndexByLocationCode(_selectedDamageLocCode);
        int dmgInfoTemp = 0;

        for (List<DamageInfo> dmgInfoList : _tempDamageInfos) {
            int dmgOccurrenceIndex = 0;

            for (DamageInfo dmgInfo : dmgInfoList) {
                if (dmgInfo.getDmgTypeLabel().equals(dmgTypeLabel)) {
                    damageInfoOccurence.setTempLevelIndex(dmgInfoTemp);//index of temp
                    damageInfoOccurence.setDamageInfos(dmgInfoList);//all of damage info
                    damageInfoOccurence.setOccurrenceIndex(dmgOccurrenceIndex);//occurrence of edit item
                    damageInfoOccurence.setDamageInfo(dmgInfo);//occurrence damage to bind to ui.
                    return damageInfoOccurence;
                }
                dmgOccurrenceIndex++;
            }
            dmgInfoTemp++;
        }

        return null;
    }

    //入力されたダメージ備考を仮ダメージ情報に設定します
    private void setLastEditedDamageInfoToOccurrenceTemp() {
        _countforbutton = 0;
        String remark = edtDamageRemark.getText().toString();

        if (!remark.isEmpty() && null != _damageInfoOccurrence)
            if (setDamageInfoWithRemarkChangeToTempDamageInfos(remark)) {
                _damageInfoOccurrence = null;
                edtDamageRemark.setText(null);
            }
    }

    private void setFrameLayoutSize(int resId) {
        BitmapFactory.Options options = new BitmapFactory.Options();
        options.inJustDecodeBounds = true;
        BitmapFactory.decodeResource(getResources(), resId, options);
        int imgWidth = CtsUtility.dpToPx(this, options.outWidth);
        int imgHeight = CtsUtility.dpToPx(this, options.outHeight);

        ViewGroup.LayoutParams frameParams = frameLayout.getLayoutParams();
        frameParams.width = imgWidth;
        frameParams.height = imgHeight;
        frameLayout.setLayoutParams(frameParams);
    }

    private void setDamageImage(int imageResource, boolean leftTitleVisible, boolean rightTitleVisible) {
        imgDamageImage.setBackgroundResource(imageResource);
        tvLeftImgTitle.setVisibility(leftTitleVisible ? View.VISIBLE : View.INVISIBLE);
        tvRightImgTitle.setVisibility(rightTitleVisible ? View.VISIBLE : View.INVISIBLE);
        setFrameLayoutSize(imageResource);
    }


    private String getDamageTypeLabel(List<List<DamageInfo>> damageInfos, String
            dmgTypeCode) {
        List<String> sequenceDamageTypeCodes = new ArrayList<>();
        List<String> allDamageTypeCodes = new ArrayList<>();

        for (List<DamageInfo> dmginfoList : damageInfos) {
            for (DamageInfo dmgInfo : dmginfoList) {
                allDamageTypeCodes.add(dmgInfo.getDmgTypeCode());
            }
        }
        Set<String> hs = new HashSet<>(allDamageTypeCodes);
        List<String> ls = new ArrayList<>(hs);

        for (int i = 0; i < ls.size(); i++) {
            int occurrences = Collections.frequency(allDamageTypeCodes, ls.get(i));
            String occurrenceDamageTypeCode = ls.get(i);
            for (int j = 1; j <= occurrences; j++) {
                sequenceDamageTypeCodes.add(occurrenceDamageTypeCode + j);
            }
        }
        int nextDmgNo = Collections.frequency(allDamageTypeCodes, _selectedDamageTypeCode) + 1;
        return dmgTypeCode + nextDmgNo;
    }

    private List<String> getCountedDamageTypeCodes(ArrayList<DamageInfo> damageInfos) {
        List<String> sequenceDamageTypeCodes = new ArrayList<>();
        List<String> allDamageTypeCodes = new ArrayList<>();

        for (DamageInfo dmgInfo : damageInfos) {
            allDamageTypeCodes.add(dmgInfo.getDmgTypeCode());
            sequenceDamageTypeCodes.add(dmgInfo.getDmgTypeLabel());
        }
        _maxSelectedDamageTypeCode = Collections.frequency(allDamageTypeCodes, _selectedDamageTypeCode);

        return sequenceDamageTypeCodes;
    }

    private List<String> getDmgTypeCodesOrder(List<DamageInfo> damageInfos) {
        return damageInfos.stream()
                .sorted(Comparator.comparingInt(DamageInfo::getDmgOrder))
                .map(DamageInfo::getDmgTypeLabel)
                .collect(Collectors.toList());
    }

    private List<String> getCountedDamageTypeCodesWithoutSorting(ArrayList<DamageInfo> damageInfos) {
        List<String> sequenceDamageTypeCodes = new ArrayList<>();
        List<String> allDamageTypeCodes = new ArrayList<>();

        for (int i = 0; i < damageInfos.size(); i++) {
            allDamageTypeCodes.add(damageInfos.get(i).getDmgTypeCode());
            sequenceDamageTypeCodes.add(damageInfos.get(i).getDmgTypeLabel());
        }
        _maxSelectedDamageTypeCode = Collections.frequency(allDamageTypeCodes, _selectedDamageTypeCode);

        return sequenceDamageTypeCodes;
    }

    private int getFocusedEditTextIndex() {
        int totalCount = 0;

        if (_tempDamageInfos != null) {
            for (List<DamageInfo> infoList : _tempDamageInfos) {
                totalCount += infoList.size();
            }
        }
        totalCount++;

        return totalCount;
    }

    public void removeDamageInfoByLabel(String dmgLabel) {
        DamageInfo removedDmgInfo = getDmgInfoByDmgLabel(dmgLabel);

        if (removedDmgInfo != null) {
            Iterator<DamageInfo> iterator = _initialDamgeInfoList.iterator();
            while (iterator.hasNext()) {
                DamageInfo dmgInfo = iterator.next();
                String removedDmgLabel = removedDmgInfo.getOriginalDmgTypeLabel();

                if (removedDmgLabel != null) {
                    boolean isRemovable = removedDmgInfo.getOriginalDmgTypeLabel().
                            equals(dmgInfo.getOriginalDmgTypeLabel());

                    if (isRemovable) {
                        DamageInfo copiedDmgInfo = getCopyDamageInfo(dmgInfo);
                        _removedDamageInfoList.add(copiedDmgInfo);
                        iterator.remove();
                        return;
                    }
                }
            }
        }
    }

    private DamageInfo getCopyDamageInfo(DamageInfo dmgInfo) {
        DamageInfo copiedDmgInfo = new DamageInfo();
        copiedDmgInfo.setOriginalDmgTypeLabel(dmgInfo.getOriginalDmgTypeLabel());
        copiedDmgInfo.setDmgPOSX(dmgInfo.getDmgPOSX());
        copiedDmgInfo.setDmgPOSY(dmgInfo.getDmgPOSY());
        copiedDmgInfo.setDmgRemarks(dmgInfo.getDmgRemarks());
        copiedDmgInfo.setDmgTypeCode(dmgInfo.getDmgTypeCode());
        copiedDmgInfo.setDmgLocCode(dmgInfo.getDmgLocCode());
        copiedDmgInfo.setDmgTypeLabel(dmgInfo.getOriginalDmgTypeLabel());
        copiedDmgInfo.setDeleteFlag("1");

        return copiedDmgInfo;
    }

    public DamageInfo getDmgInfoByDmgLabel(String dmgLabel) {
        if (_tempDamageInfos != null) {
            for (List<DamageInfo> dmgInfoList : _tempDamageInfos) {
                for (DamageInfo dmgInfo : dmgInfoList) {
                    if (dmgInfo.getDmgTypeLabel().equals(dmgLabel)) {
                        return dmgInfo;
                    }
                }
            }
        }

        return null;
    }

    private int clampCoordinate(float coordinate, Float rectSize, int imageSize) {
        if (coordinate + rectSize > imageSize)
            coordinate = imageSize - rectSize - 2;
        if (coordinate < 0)
            coordinate = 0;

        return (int) coordinate;
    }

    private Pair<Integer, Integer> getImageWidthHeight(String dmgCode) {
        BitmapFactory.Options options = new BitmapFactory.Options();
        options.inJustDecodeBounds = true;

        int resId = getDrawableResourceId(dmgCode);
        if (resId != 0) {
            BitmapFactory.decodeResource(getResources(), resId, options);
        }

        return new Pair<>(options.outWidth, options.outHeight);
    }

    private int getDrawableResourceId(String dmgCode) {
        switch (dmgCode) {
            case "L":
                return R.drawable.imgleft;
            case "R":
                return R.drawable.imgright;
            case "T":
                return R.drawable.imgtoproof;
            case "B":
                return R.drawable.imgbottomfloor;
            case "F":
                return R.drawable.imgfrontend;
            case "D":
                return R.drawable.imgrear;
            case "I":
                return R.drawable.imginside;
            default:
                return 0;
        }
    }

    private void removeDmgCodeAndShift(List<String> damageCodes, String dmgCodeToRemove) {
        String prefix = dmgCodeToRemove.replaceAll("\\d", "");
        String numberPart = dmgCodeToRemove.substring(prefix.length());
        int removeNum = Integer.parseInt(numberPart);

        damageCodes.remove(dmgCodeToRemove);
        for (int i = 0; i < damageCodes.size(); i++) {
            String dmgCode = damageCodes.get(i);
            if (dmgCode.matches(prefix + "[1-9]+")) {
                int num = Integer.parseInt(dmgCode.substring(prefix.length()));
                if (num > removeNum) {
                    damageCodes.set(i, prefix + (num - 1));
                }
            }
        }
    }

    private void makeReadOnly(EditText e) {
        e.setFocusable(true);
        e.setFocusableInTouchMode(true);
        e.setCursorVisible(true);
        e.setLongClickable(false);
        e.setTextIsSelectable(false);
        e.setOnKeyListener((v, keyCode, event) -> true);
        e.setKeyListener(null);
    }
}
