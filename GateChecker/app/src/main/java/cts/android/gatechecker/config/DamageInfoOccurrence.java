package cts.android.gatechecker.config;

import cts.android.gatechecker.message.DamageInfo;

import java.util.List;

public class DamageInfoOccurrence {
    private int tempLevelIndex;
    private List<DamageInfo> damageInfos;
    private int occurrenceIndex;
    private DamageInfo damageInfo;

    public DamageInfo getDamageInfo() {
        return damageInfo;
    }

    public void setDamageInfo(DamageInfo damageInfo) {
        this.damageInfo = damageInfo;
    }

    public int getTempLevelIndex() {
        return tempLevelIndex;
    }

    public void setTempLevelIndex(int tempLevelIndex) {
        this.tempLevelIndex = tempLevelIndex;
    }

    public List<DamageInfo> getDamageInfos() {
        return damageInfos;
    }

    public void setDamageInfos(List<DamageInfo> damageInfos) {
        this.damageInfos = damageInfos;
    }

    public int getOccurrenceIndex() {
        return occurrenceIndex;
    }

    public void setOccurrenceIndex(int occurrenceIndex) {
        this.occurrenceIndex = occurrenceIndex;
    }
}
