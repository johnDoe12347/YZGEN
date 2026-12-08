package cts.android.gatechecker.activity;

import android.content.Intent;
import android.graphics.Color;
import android.os.Bundle;
import android.view.KeyEvent;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;

import androidx.fragment.app.FragmentManager;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.main.ReceiveMessageAdapter;
import cts.android.gatechecker.message.ContainerNoSearchConf;
import cts.android.gatechecker.message.GateOutWorkConf;
import cts.android.gatechecker.message.GatePlacardContainerReq;
import cts.android.gatechecker.message.GatePlacardReq;
import cts.android.gatechecker.socket.ErrorCode;

public class PlacardNoInputActivity extends BaseActivity {
    EditText edtCardNo;
    private Button btnSearch, btnChoice, btnClarkContact, btnSetting, btnLogout;
    private TextView tvContainerNo;
    private String cardNo;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_placard_no_input);
        btnSearch = findViewById(R.id.btnSearch);
        btnChoice = findViewById(R.id.btnChoice);
        btnClarkContact = findViewById(R.id.btnClarkContact);
        btnSetting = findViewById(R.id.btnSetting);
        btnLogout = findViewById(R.id.btnLogout);
        tvContainerNo = findViewById(R.id.tvContainerNO);
        edtCardNo = findViewById(R.id.edtCardNo);
        config = new ConfigurationManager(this);
        String gateNo = config.getGateNo();
        restoreDataFromIntent(getIntent());
        disableSoftInputKeyboardForEditTextControls();
        edtCardNo.requestFocus();

        btnSearch.setOnClickListener(c -> {
            String placardNo = edtCardNo.getText().toString().trim();

            if (placardNo.isBlank()) {
                showMessage(getString(R.string.placard_number_empty));
                return;
            }
            //send the gate and placard to the server with 14701
            searchContainerToServerWith14701(gateNo, placardNo);
        });

         btnChoice.setOnClickListener(c -> {
            String containerNo = tvContainerNo.getText().toString();
            String placardNo = edtCardNo.getText().toString();

             if (placardNo.isEmpty()) {
                 showMessage(getString(R.string.placard_number_empty));
                 return;
             }
             if (containerNo.isEmpty()) {
                 showMessage(getString(R.string.container_number_empty));
                 return;
             }
            queryToServerWith14702(gateNo, edtCardNo.getText().toString(), containerNo);
        });



        btnClarkContact.setOnClickListener(c -> {
            //uncomment when this function implement according to RD
            // Intent myIntent = new Intent(this, ClarkContactActivity.class);
            // this.startActivity(myIntent);
        });

        btnSetting.setOnClickListener(c -> {
            Intent myIntent = new Intent(this, DialogActivity.class);
            myIntent.putExtra("cardNo", edtCardNo.getText().toString().trim());
            myIntent.putExtra("containerNo", tvContainerNo.getText().toString().trim());
            this.startActivity(myIntent);
            finish(); // finish only if you don't want to keep it in back stack
        });


        //logout and get to login page
        btnLogout.setOnClickListener(v -> {
            mc.sendLogout(config.getTerminalId());
        });
        setReceiveMessageAdapter();
    }

    @Override
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        if (intent != null) {
            restoreDataFromIntent(intent);
        }
    }

    private void restoreDataFromIntent(Intent intent) {
        if (intent == null) return;

        String restoredCardNo = intent.getStringExtra("cardNo");
        String restoredContainerNo = intent.getStringExtra("containerNo");

        if (restoredCardNo != null && edtCardNo != null) {
            edtCardNo.setText(restoredCardNo);
            cardNo = restoredCardNo;
        }

        if (restoredContainerNo != null && tvContainerNo != null) {
            tvContainerNo.setText(restoredContainerNo);
        }
    }

    @Override
    protected Button getBackButton() {
        return btnLogout;
    }

    private void disableSoftInputKeyboardForEditTextControls() {
        disableSoftInputKeyboard(tvContainerNo);
        edtCardNo.setShowSoftInputOnFocus(false);
    }

    private void setReceiveMessageAdapter() {
        adapter = new ReceiveMessageAdapter() {

            /*ログアウトメッセージ受信(14002)
             */
            @Override
            public void onReceiveLogout(boolean isSucceed) {
                mc.disconnect(true);
                Intent intent = new Intent(PlacardNoInputActivity.this, LoginActivity.class);
                startActivity(intent);
                finish();
            }

            /* Receive search Container No by (14701)
             */
            @Override
            public void onReceiveContainerNoConf(ContainerNoSearchConf conf) {

                enableChoiceButton();

                if (conf.isSuccess()) {
                    cardNo = edtCardNo.getText().toString().trim();
                    tvContainerNo.setText(conf.getContainerNo().trim());

                    String gateOutForbitFlg = conf.getGateOutForbitFlg().trim().toString();

                    if("1".equals(gateOutForbitFlg)){
                        disableChoiceButton();

                        FragmentManager fm = getSupportFragmentManager();

                        if (!fm.isStateSaved()) {

                            String containerNo = tvContainerNo.getText().toString().trim();

                            GateOutForbidDialog dialog = GateOutForbidDialog.newInstance(containerNo);
                            dialog.show(fm, "GateOutForbidDialog");
                        }
                    }
                } else if (conf.getErrorCode() == ErrorCode.ERR_CONF_3147011) {
                    tvContainerNo.setText("");
                    showMessage(getString(R.string.error_14701_msg));
                } else {
                    //処理失敗
                    showMessage(getString(R.string.error_connection_failed_msg));
                }
            }

            /* Receive GateOutWork Conf by (14702)
             */
            @Override
            public void onReceiveGateoutWorkConf(GateOutWorkConf gateOutWorkconf) {
                if (gateOutWorkconf.isSuccess()) {
                    config.setGateOutWorkConfSetting(gateOutWorkconf);

                    Intent containerCheckActivityIntent = new Intent(PlacardNoInputActivity.this, ContainerCheckActivity.class);
                    containerCheckActivityIntent.putExtra("cardNo", edtCardNo.getText().toString().trim());
                    containerCheckActivityIntent.putExtra("containerNo", tvContainerNo.getText().toString().trim());
                    startActivity(containerCheckActivityIntent);
                } else if (gateOutWorkconf.getErrorCode() == ErrorCode.ERR_CONF_3147021) {
                    showMessage(getString(R.string.error_14702_msg));
                } else {
                    showMessage(getString(R.string.error_connection_failed_msg));
                }
            }
        };

        mc.setOnReceiveMessageListener(adapter);
    }

    private void queryToServerWith14702(String gateNo, String placardNo, String containerNo) {
        //prepare the model to send the 14702
        // MessageId - 14702 を送信するためのモデルを準備します
        GatePlacardContainerReq gatePlacardContainerReq = new GatePlacardContainerReq();
        gatePlacardContainerReq.setGateNo(gateNo);
        gatePlacardContainerReq.setPlacardNo(placardNo);
        gatePlacardContainerReq.setContainerNo(containerNo);
        //send the gate, placard and container no to the server with 14702
        // MessageId - 14702 でゲート番号、プラカード番号とコンテナ番号をサーバーに送信します
        mc.sendSearchGatePlaCardContainer(gatePlacardContainerReq);
    }

    private void searchContainerToServerWith14701(String gateNo, String placeCard) {
        GatePlacardReq gatePlacardReq = new GatePlacardReq();
        gatePlacardReq.setGateNo(gateNo);
        gatePlacardReq.setPlacardNo(placeCard);
        //send the gate and placard to the server with 14701
        mc.sendSearchGatePlaCard(gatePlacardReq);
    }

    @Override
    public boolean dispatchKeyEvent(KeyEvent event) {
        int keyAction = event.getAction();
        int keyCode = event.getKeyCode();

        if (keyCode == KeyEvent.KEYCODE_ENTER && keyAction == KeyEvent.ACTION_DOWN) {
            handleEnterKey();

            return true;
        }

        return super.dispatchKeyEvent(event);
    }

    private void handleEnterKey() {
        String etCardNo = edtCardNo.getText().toString().trim();
        String containerNo = tvContainerNo.getText().toString();

        if (!etCardNo.equals(cardNo)) {
            btnSearch.performClick();
        } else if (!etCardNo.isBlank() && !containerNo.isEmpty()) {
            btnChoice.performClick();
        }
    }

    private void enableChoiceButton() {
        btnChoice.setEnabled(true);
        btnChoice.setBackgroundColor(Color.parseColor("#A9A9A9"));
        btnChoice.setTextColor(Color.BLACK);
    }

    private void disableChoiceButton() {
        btnChoice.setEnabled(false);
        btnChoice.setBackgroundColor(Color.parseColor("#E0E0E0"));
        btnChoice.setTextColor(Color.parseColor("#9E9E9E"));
    }
}