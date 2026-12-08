package cts.android.gatechecker.config;

public class EirPrinter {
    private String gatePrinterNumber;
    private String gateNumber;
    private String printerName;

    public EirPrinter(String gatePrinterNumber, String gateNumber, String printerName) {
        this.gatePrinterNumber = gatePrinterNumber;
        this.gateNumber = gateNumber;
        this.printerName = printerName;
    }

    public String getGatePrinterNumber() {
        return gatePrinterNumber;
    }

    public void setGatePrinterNumber(String gatePrinterNumber) {
        this.gatePrinterNumber = gatePrinterNumber;
    }

    public String getGateNumber() {
        return gateNumber;
    }

    public void setGateNumber(String gateNumber) {
        this.gateNumber = gateNumber;
    }

    public String getPrinterName() {
        return printerName;
    }

    public void setPrinterName(String printerName) {
        this.printerName = printerName;
    }
}
