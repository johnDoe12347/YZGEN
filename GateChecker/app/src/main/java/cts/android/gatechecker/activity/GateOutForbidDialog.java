package cts.android.gatechecker.activity;

import android.app.AlertDialog;
import android.app.Dialog;
import android.os.Bundle;
import androidx.annotation.NonNull;
import androidx.fragment.app.DialogFragment;
import cts.android.gatechecker.R;

public class GateOutForbidDialog extends DialogFragment {

    private static final String KEY_CONTAINER_NO = "container_no";

    public static GateOutForbidDialog newInstance(String containerNo) {

        GateOutForbidDialog dialog = new GateOutForbidDialog();

        Bundle args = new Bundle();
        args.putString(KEY_CONTAINER_NO, containerNo);

        dialog.setArguments(args);

        return dialog;
    }

    @NonNull
    @Override
    public Dialog onCreateDialog(Bundle savedInstanceState) {

        String containerNo = "";

        if (getArguments() != null) {
            containerNo = getArguments().getString(KEY_CONTAINER_NO, "");
        }

        AlertDialog dialog = new AlertDialog.Builder(requireContext())
                .setTitle(getString(R.string.lbl_error))
                .setMessage(String.format(getString(R.string.error_147040_msg),containerNo))
                .setPositiveButton(getString(R.string.ok), null)
                .setCancelable(false)
                .create();

        return dialog;
    }
}