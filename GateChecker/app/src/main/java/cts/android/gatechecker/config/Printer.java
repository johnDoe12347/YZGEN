package cts.android.gatechecker.config;

public class Printer {
    private String printerName;

    public Printer(String printerName) {
        this.printerName = printerName;
    }

    public Printer() {

    }

    public String getPrinterName() {
        return printerName;
    }

    public void setPrinterName(String printerName) {
        this.printerName = printerName;
    }
}
