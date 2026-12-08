package cts.android.gatechecker.config;

public class OriginalContractor {
    private String OpId;
    private String OpCode;
    private String OPName;
    private String OPShortName;

    public String getOpId() {
        return OpId;
    }

    public void setOpId(String opId) {
        OpId = opId;
    }

    public String getOpCode() {
        return OpCode.trim();
    }

    public void setOpCode(String opCode) {
        OpCode = opCode;
    }

    public String getOPName() {
        return OPName;
    }

    public void setOPName(String OPName) {
        this.OPName = OPName;
    }

    public String getOPShortName() {
        return OPShortName;
    }

    public void setOPShortName(String OPShortName) {
        this.OPShortName = OPShortName;
    }
}
