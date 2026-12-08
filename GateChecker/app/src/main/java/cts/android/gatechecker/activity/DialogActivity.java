package cts.android.gatechecker.activity;


import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.Spinner;
import android.widget.Toast;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;

import cts.android.gatechecker.R;
import cts.android.gatechecker.config.ConfigurationManager;
import cts.android.gatechecker.config.DialogSetting;
import cts.android.gatechecker.config.Gate;
import cts.android.gatechecker.config.Printer;


public class DialogActivity extends BaseActivity {
    private Button btnOk, btnCancel;
    private Spinner spGates, spPrinter1, spPrinter2;
    private String selectedType;
    private ArrayAdapter<String> printer1Adapter, printer2Adapter;
    private final List<String> printer1EirNos = new ArrayList<>();
    private final List<String> printer2EirNos = new ArrayList<>();

    @Override
    protected Button getBackButton() {
        return btnCancel;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_dialog);
        btnOk = findViewById(R.id.btnok);
        btnCancel = findViewById(R.id.btnCancel);
        spGates = findViewById(R.id.spGates);
        spPrinter1 = findViewById(R.id.spPrinter1);
        spPrinter2 = findViewById(R.id.spPrinter2);

        config = new ConfigurationManager(this);
        DialogSetting dialogSetting = config.getDialogSetting();
        selectedType = config.getType();

        List<String> uniqueGateNos = new ArrayList<>(new HashSet<>(dialogSetting.getGateNos()));
        ArrayAdapter<String> adapter = new ArrayAdapter<>(this, R.layout.dialog_spinner_item, uniqueGateNos);
        spGates.setAdapter(adapter);
        spGates.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> adapterView, View view, int i, long l) {
                String selectedGate = adapterView.getItemAtPosition(i).toString();
                Gate selectedGateObj = config.getGate(selectedGate);

                List<String> printerNamesList = dialogSetting.getPrinterNamesByGate(selectedGate);
                String noSpecification = getString(R.string.sp_item_no_specification);

                printer1EirNos.clear();
                printer1EirNos.add(noSpecification);
                printer1EirNos.addAll(printerNamesList);
                printer1Adapter.notifyDataSetChanged();

                printer2EirNos.clear();
                printer2EirNos.add(noSpecification);
                printer2EirNos.addAll(printerNamesList);
                printer2Adapter.notifyDataSetChanged();

                if (selectedGateObj != null) {
                    int printerNo1SelectedPosition = printer1Adapter.getPosition(selectedGateObj.getPrinter1().getPrinterName());
                    spPrinter1.setSelection(printerNo1SelectedPosition);

                    int printerNo2SelectedPosition = printer2Adapter.getPosition(selectedGateObj.getPrinter2().getPrinterName());
                    spPrinter2.setSelection(printerNo2SelectedPosition);
                } else {
                    if (selectedGate.equals("A1")) {
                        int printerNo1SelectedPosition = printer1Adapter.getPosition("EIR3");
                        spPrinter1.setSelection(printerNo1SelectedPosition);

                        int printerNo2SelectedPosition = printer2Adapter.getPosition("EIR4");
                        spPrinter2.setSelection(printerNo2SelectedPosition);
                    } else {
                        int printerNo1SelectedPosition = printer1Adapter.getPosition("EIR9");
                        spPrinter1.setSelection(printerNo1SelectedPosition);

                        int printerNo2SelectedPosition = printer2Adapter.getPosition("EIR10");
                        spPrinter2.setSelection(printerNo2SelectedPosition);
                    }
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> adapterView) {
            }
        });

        String gateNo = config.getGateNo();
        int gateNoPosition = adapter.getPosition(gateNo);
        spGates.setSelection(gateNoPosition);

        printer1Adapter = new ArrayAdapter<>(this, R.layout.dialog_spinner_item, printer1EirNos);
        spPrinter1.setAdapter(printer1Adapter);

        printer2Adapter = new ArrayAdapter<>(this, R.layout.dialog_spinner_item, printer2EirNos);
        spPrinter2.setAdapter(printer2Adapter);

        btnOk.setOnClickListener(v -> {
            int printer1SelectedPosition = spPrinter1.getSelectedItemPosition();
            int printer2SelectedPosition = spPrinter2.getSelectedItemPosition();

            if (printer1SelectedPosition == 0 && printer2SelectedPosition == 0) {
                Toast.makeText(this, R.string.choose_printer, Toast.LENGTH_SHORT).show();
                return;
            }

            String selectedGate = spGates.getSelectedItem().toString();
            config.setGateNo(selectedGate);

            Printer printer1 = new Printer();
            if (printer1SelectedPosition > 0) {
                String selectedPrinter1Name = spPrinter1.getSelectedItem().toString();
                printer1 = new Printer(selectedPrinter1Name);
            }

            Printer printer2 = new Printer();
            if (spPrinter2.getSelectedItemPosition() > 0) {
                String selectedPrinter2Name = spPrinter2.getSelectedItem().toString();
                printer2 = new Printer(selectedPrinter2Name);
            }

            Gate gateObj = new Gate(selectedGate, printer1, printer2);
            config.setGate(gateObj);
            navigateToPlacardScreen();
        });

        btnCancel.setOnClickListener(v -> {
            navigateToPlacardScreen();
        });
    }

    private void navigateToPlacardScreen() {
        Intent intent = new Intent(this, PlacardNoInputActivity.class);

        String cardNo = getIntent().getStringExtra("cardNo");
        String containerNo = getIntent().getStringExtra("containerNo");

        if (cardNo != null) intent.putExtra("cardNo", cardNo);
        if (containerNo != null) intent.putExtra("containerNo", containerNo);

        startActivity(intent);
        finish();
    }
}