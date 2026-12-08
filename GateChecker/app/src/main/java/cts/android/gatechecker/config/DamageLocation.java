package cts.android.gatechecker.config;

public class DamageLocation implements Comparable<DamageLocation> {
    private String dmgLocCode;
    private String dmgLocName;
    private String dmgLocNamEn;
    private String disOrder;

    public DamageLocation(String dmgLocCode, String dmgLocName, String dmgLocNamEn, String disOrder) {
        this.dmgLocCode = dmgLocCode;
        this.dmgLocName = dmgLocName;
        this.dmgLocNamEn = dmgLocNamEn;
        this.disOrder = disOrder;
    }

    public String getDmgLocCode() {
        return dmgLocCode.trim();
    }

    public void setDmgLocCode(String dmgLocCode) {
        this.dmgLocCode = dmgLocCode;
    }

    public String getDmgLocName() {
        return dmgLocName.trim();
    }

    public void setDmgLocName(String dmgLocName) {
        this.dmgLocName = dmgLocName;
    }

    public String getDmgLocNamEn() {
        return dmgLocNamEn.trim();
    }

    public void setDmgLocNamEn(String dmgLocNamEn) {
        this.dmgLocNamEn = dmgLocNamEn;
    }

    public String getDisOrder() {
        return disOrder.trim();
    }

    public void setDisOrder(String disOrder) {
        this.disOrder = disOrder;
    }

    @Override
    public int compareTo(DamageLocation damageLocation) {
        return Integer.parseInt(disOrder) < Integer.parseInt(damageLocation.getDisOrder()) ? -1 : Integer.parseInt(disOrder) > Integer.parseInt(damageLocation.getDisOrder()) ? 1 : 0;
    }
}
