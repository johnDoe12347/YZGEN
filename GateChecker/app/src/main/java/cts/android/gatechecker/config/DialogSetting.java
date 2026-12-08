package cts.android.gatechecker.config;

import java.util.List;
import java.util.stream.Collectors;

public class DialogSetting {
    private List<String> printNos;
    private List<String> gateNos;
    private List<String> eirNos;
    private List<EirPrinter> eirPrinterList;

    public List<String> getPrintNos() {
        return printNos;
    }

    public void setPrintNos(List<String> printNos) {
        this.printNos = printNos;
    }

    public List<String> getGateNos() {
        return gateNos;
    }

    public void setGateNos(List<String> gateNos) {
        this.gateNos = gateNos;
    }

    public List<String> getEirNos() {
        return eirNos;
    }

    public void setEirNos(List<String> eirNos) {
        this.eirNos = eirNos;
    }

    public List<EirPrinter> getEirPrinterList() {
        return this.eirPrinterList;
    }

    public void setEirPrinterList(List<EirPrinter> eirPrinterList) {
        this.eirPrinterList = eirPrinterList;
    }

    public List<String> getPrinterNamesByGate(String gateNumber) {
        return this.eirPrinterList.stream()
                .filter(printer -> printer.getGateNumber().equals(gateNumber))
                .map(EirPrinter::getPrinterName)
                .collect(Collectors.toList());
    }
}
