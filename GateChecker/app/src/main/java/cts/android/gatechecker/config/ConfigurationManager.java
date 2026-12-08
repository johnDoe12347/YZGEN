package cts.android.gatechecker.config;

import android.app.Activity;
import android.content.Context;
import android.content.SharedPreferences;

import com.google.gson.Gson;
import com.google.gson.reflect.TypeToken;

import java.lang.reflect.Type;
import java.util.List;

import cts.android.gatechecker.R;
import cts.android.gatechecker.message.GateOutWorkConf;

public class ConfigurationManager {
    private final String GATE_OUT_WORK_DATA = "gateoutworkConf";
    private final Context context;
    private final SharedPreferences sharedPref;
    private final SharedPreferences.Editor editor;

    public ConfigurationManager(Activity activity) {
        this.context = activity.getApplicationContext();
        sharedPref = activity.getSharedPreferences(context.getPackageName(), Context.MODE_PRIVATE);
        editor = sharedPref.edit();
    }

    public GateOutWorkConf getGateOutWorkConfSetting() {
        Gson gson = new Gson();
        String json = sharedPref.getString(GATE_OUT_WORK_DATA, "");
        GateOutWorkConf gateOutWorkConf = gson.fromJson(json, GateOutWorkConf.class);
        return gateOutWorkConf;
    }

    public void setGateOutWorkConfSetting(GateOutWorkConf gateOutWorkConf) {
        Gson gson = new Gson();
        String json = gson.toJson(gateOutWorkConf);
        editor.putString(GATE_OUT_WORK_DATA, json);
        editor.apply();
    }

    public DialogSetting getDialogSetting() {
        Gson gson = new Gson();
        String json = sharedPref.getString("DialogSetting", "");
        DialogSetting dialogSetting = gson.fromJson(json, DialogSetting.class);
        return dialogSetting;
    }

    public void setDialogSetting(DialogSetting dialogSetting) {
        Gson gson = new Gson();
        String json = gson.toJson(dialogSetting);
        editor.putString("DialogSetting", json);
        editor.apply();
    }

    public void setGate(Gate gate) {
        Gson gson = new Gson();
        String json = gson.toJson(gate);
        String gateName = gate.getGateName();
        editor.putString(gateName, json);
        editor.apply();
    }

    public Gate getGate(String gateName) {
        Gson gson = new Gson();
        String json = sharedPref.getString(gateName, null);
        Gate gate = gson.fromJson(json, Gate.class);

        return gate;
    }

    public String getGateNo() {
        String defaultGateNo = "A1";
        String gateNo = sharedPref.getString(context.getString(R.string.gateNo), defaultGateNo);

        return gateNo;
    }

    public void setGateNo(String gateNo) {
        editor.putString(context.getString(R.string.gateNo), gateNo);
        editor.apply();
    }

    public String getOperatorId() {
        String defaultOperatorId = "0";
        String operatorId = sharedPref.getString(context.getString(R.string.operatorId), defaultOperatorId);

        return operatorId;
    }

    public void setOperatorId(String operatorId) {
        editor.putString(context.getString(R.string.operatorId), operatorId);
        editor.apply();
    }

    public String getTerminalId() {
        String defaultTerminalId = "0";
        String terminalId = sharedPref.getString(context.getString(R.string.terminalId), defaultTerminalId);

        return terminalId;
    }

    public void setTerminalId(String terminalId) {
        editor.putString(context.getString(R.string.terminalId), terminalId);
        editor.apply();
    }

    public String getIpAddress() {
        String defaultIpAddress = "0";
        String ipAddress = sharedPref.getString(context.getString(R.string.ipAddress), defaultIpAddress);

        return ipAddress;
    }

    public void setIpAddress(String ipAddress) {
        editor.putString(context.getString(R.string.ipAddress), ipAddress);
        editor.apply();
    }

    public String getPortNo() {
        String defaultPortNo = "0";
        String portNo = sharedPref.getString(context.getString(R.string.portNo), defaultPortNo);

        return portNo;
    }

    public void setPortNo(String portNo) {
        editor.putString(context.getString(R.string.portNo), portNo);
        editor.apply();
    }

    public String getType() {
        String type = sharedPref.getString("Type", "");

        return type;
    }

    public void setType(String type) {
        editor.putString("Type", type);
        editor.apply();
    }

    public List<String[]> getResealReasonList() {
        Gson gson = new Gson();
        String json = sharedPref.getString(context.getString(R.string.resealReason), null);
        Type type = new TypeToken<List<String[]>>() {
        }.getType();

        return gson.fromJson(json, type);
    }

    public void setResealReasonList(List<String[]> resealReasonList) {
        Gson gson = new Gson();
        String json = gson.toJson(resealReasonList);
        editor.putString(context.getString(R.string.resealReason), json);
        editor.apply();
    }

    public List<String[]> getOriginalContractorList() {
        Gson gson = new Gson();
        String json = sharedPref.getString(context.getString(R.string.originalContractor), null);
        Type type = new TypeToken<List<String[]>>() {
        }.getType();

        return gson.fromJson(json, type);
    }

    public void setOriginalContractorList(List<String[]> originalContractorList) {
        Gson gson = new Gson();
        String json = gson.toJson(originalContractorList);
        editor.putString(context.getString(R.string.originalContractor), json);
        editor.apply();
    }

    public List<DamageType> getDamageTypeList() {
        Gson gson = new Gson();
        String json = sharedPref.getString(context.getString(R.string.damageType), null);
        Type type = new TypeToken<List<DamageType>>() {
        }.getType();

        return gson.fromJson(json, type);
    }

    public void setDamageTypeList(List<DamageType> dmgTypeList) {
        Gson gson = new Gson();
        String json = gson.toJson(dmgTypeList);
        editor.putString(context.getString(R.string.damageType), json);
        editor.apply();
    }

    public List<DamageLocation> getDamageLocationList() {
        Gson gson = new Gson();
        String json = sharedPref.getString(context.getString(R.string.damageLocation), null);
        Type type = new TypeToken<List<DamageLocation>>() {
        }.getType();

        return gson.fromJson(json, type);
    }

    public void setDamageLocationList(List<DamageLocation> dmgLocationList) {
        Gson gson = new Gson();
        String json = gson.toJson(dmgLocationList);
        editor.putString(context.getString(R.string.damageLocation), json);
        editor.apply();
    }

    public boolean isReceiveFO() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveFO), true);
    }

    public boolean isReceiveLD() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveLD), true);
    }

    public boolean isReceiveSO() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveSO), true);
    }

    public boolean isReceiveFI() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveFI), true);
    }

    public boolean isReceiveDS() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveDS), true);
    }

    public boolean isReceiveSI() {
        return sharedPref.getBoolean(context.getString(R.string.keyReceiveSI), true);
    }

    public long getAppVersionCode() {
        long defaultVersionCode = -1;
        long versionCode = sharedPref.getLong(context.getString(R.string.version_code), defaultVersionCode);

        return versionCode;
    }

    public void setAppVersionCode(long versionCode) {
        editor.putLong(context.getString(R.string.version_code), versionCode);
        editor.apply();
    }
}
