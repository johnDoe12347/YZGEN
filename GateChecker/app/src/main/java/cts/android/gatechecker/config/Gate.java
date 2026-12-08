package cts.android.gatechecker.config;

public class Gate {
    private String gateName;
    private Printer printer1;
    private Printer printer2;

    public Gate(String gateName, Printer printer1, Printer printer2) {
        this.gateName = gateName;
        this.printer1 = printer1;
        this.printer2 = printer2;
    }

    public String getGateName() {
        return gateName;
    }

    public void setGateName(String gateName) {
        this.gateName = gateName;
    }

    public Printer getPrinter1() {
        return printer1;
    }

    public void setPrinter1(Printer printer1) {
        this.printer1 = printer1;
    }

    public Printer getPrinter2() {
        return printer2;
    }

    public void setPrinter2(Printer printer2) {
        this.printer2 = printer2;
    }
}
