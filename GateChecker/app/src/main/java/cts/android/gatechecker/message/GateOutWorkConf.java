package cts.android.gatechecker.message;

import java.util.ArrayList;
import java.util.List;

import cts.android.gatechecker.socket.message.ConfMessageBase;

public class GateOutWorkConf extends ConfMessageBase {
    private byte[] damageCnt = new byte[2];
    //for loop process damage count
    private int damageInfoCount = 0;
    private GateOutWork gateOutWork;
    private List<DamageInfo> damageInfos;

    public GateOutWorkConf() {
    }

    /**
     * コンストラクタ
     *
     * @param data
     */
    public GateOutWorkConf(byte[] data) {
        super(data);

        int index = super.length;
        //passing for gate work out from message and then bind to model
        gateOutWork = new GateOutWork(index, data);
        index = gateOutWork.length + super.length;
        damageInfoCount = gateOutWork.getDamageCnt().isBlank() ? 0 : Integer.parseInt(gateOutWork.getDamageCnt().trim());

        damageInfos = new ArrayList<DamageInfo>();
        DamageInfo damageInfo = null;
        for (int i = 1; i <= damageInfoCount; i++) {
            damageInfo = new DamageInfo(index, data);
            damageInfo.setDmgOrder(i);
            damageInfos.add(damageInfo);

            index += damageInfo.getLength();
        }
        //set the damage info list to the Gate Out Work Object >> one-to-many
        gateOutWork.setDamageInfos(damageInfos);
    }

    public GateOutWork getGateOutWork() {
        return gateOutWork;
    }

    public void setGateOutWork(GateOutWork gateOutWork) {
        this.gateOutWork = gateOutWork;
    }

    public List<DamageInfo> getDamageInfos() {
        return damageInfos;
    }

    public void setDamageInfos(List<DamageInfo> damageInfos) {
        this.damageInfos = damageInfos;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(gateOutWork);
        for (DamageInfo damageInfo : damageInfos) {
            sb.append(damageInfo);
        }
        return sb.toString();
    }
}
