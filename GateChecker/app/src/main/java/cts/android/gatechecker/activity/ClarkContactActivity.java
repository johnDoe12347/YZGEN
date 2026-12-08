package cts.android.gatechecker.activity;

import android.content.Intent;
import android.os.Bundle;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.Spinner;
import android.widget.TextView;

import cts.android.gatechecker.R;


public class ClarkContactActivity extends BaseActivity {
    Spinner spCheckImage;
    Button btnphotograph, btnok, btnCancel;

    @Override
    protected Button getBackButton() {
        return null;
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_clark_contact);
        spCheckImage = findViewById(R.id.spCheckImage);
        btnphotograph = findViewById(R.id.btnphotograph);
        btnok = findViewById(R.id.btnok);
        btnCancel = findViewById(R.id.btnCancel);
        btnok.setOnClickListener(v -> {
            Intent myIntent = new Intent(this, PlacardNoInputActivity.class);
            this.startActivity(myIntent);
        });

        Spinner spinner = findViewById(R.id.spCheckImage);
        ArrayAdapter<CharSequence> adapter = ArrayAdapter.createFromResource(
                this,
                R.array.planets_array,
                R.layout.spinner_item // Use the custom layout
        );

        ImageView imageView = findViewById(R.id.btnRemove1);
        imageView.setOnClickListener(v -> {
            TextView imgValue1 = findViewById(R.id.imgValue1);
            imgValue1.setText("");
        });

        ImageView imageView2 = findViewById(R.id.btnRemove2);
        imageView2.setOnClickListener(v -> {
            TextView imgValue2 = findViewById(R.id.imgValue2);
            imgValue2.setText("");
        });

        ImageView imageView3 = findViewById(R.id.btnRemove3);
        imageView3.setOnClickListener(v -> {
            TextView imgValue3 = findViewById(R.id.imgValue3);
            imgValue3.setText("");
        });

        ImageView imageView4 = findViewById(R.id.btnRemove4);
        imageView4.setOnClickListener(v -> {
            TextView imgValue4 = findViewById(R.id.imgValue4);
            imgValue4.setText("");
        });

        ImageView imageView5 = findViewById(R.id.btnRemove5);
        imageView5.setOnClickListener(v -> {
            TextView imgValue5 = findViewById(R.id.imgValue5);
            imgValue5.setText("");
        });

        adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        spinner.setAdapter(adapter);
        spinner.setSelection(adapter.getPosition("Your Default Value"));
    }
}