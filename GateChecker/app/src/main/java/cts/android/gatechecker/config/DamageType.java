package cts.android.gatechecker.config;

public class DamageType implements Comparable<DamageType> {
    private String dmgTypeCode;
    private String dmgTypeName;
    private String dmgTypeNameEn;
    private String disOrder;

    public DamageType(String dmgTypeCode, String dmgTypeName, String dmgTypeNameEn, String disOrder) {
        this.dmgTypeCode = dmgTypeCode;
        this.dmgTypeName = dmgTypeName;
        this.dmgTypeNameEn = dmgTypeNameEn;
        this.disOrder = disOrder;
    }

    public String getDmgTypeCode() {
        return dmgTypeCode;
    }

    public void setDmgTypeCode(String dmgTypeCode) {
        this.dmgTypeCode = dmgTypeCode;
    }

    public String getDmgTypeName() {
        return dmgTypeName;
    }

    public void setDmgTypeName(String dmgTypeName) {
        this.dmgTypeName = dmgTypeName;
    }

    public String getDmgTypeNameEn() {
        return dmgTypeNameEn;
    }

    public void setDmgTypeNameEn(String dmgTypeNameEn) {
        this.dmgTypeNameEn = dmgTypeNameEn;
    }

    public String getDisOrder() {
        return disOrder;
    }

    public void setDisOrder(String disOrder) {
        this.disOrder = disOrder;
    }

    @Override
    public int compareTo(DamageType damageType) {
        return Integer.parseInt(disOrder) < Integer.parseInt(damageType.getDisOrder()) ? -1 : Integer.parseInt(disOrder) > Integer.parseInt(damageType.getDisOrder()) ? 1 : 0;
    }
}
