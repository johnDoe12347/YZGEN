package cts.android.gatechecker.socket.message;

import cts.android.gatechecker.socket.SocketCommon;

/**
 * Send CTSVehicleStatus Request(14007)
 */
public class CTSVehicleStatusReq extends SocketMessageBase {

    private byte[] terminalId = new byte[MessageLength.TERMINAL_ID];
    private byte[] vehicleId = new byte[MessageLength.VECHICLE_ID];
    private byte[] operatorId = new byte[MessageLength.OPERATOR_ID];
    private byte[] vehicleStatusCode = new byte[MessageLength.VECHICLE_STATUS_CD];
    private byte[] selectStatus = new byte[MessageLength.SELECT_STATUS];
    private byte[] vesselId = new byte[MessageLength.VESSEL_ID];
    private byte[] etaDt = new byte[MessageLength.ETA];
    private byte[] dsVoyageNo = new byte[MessageLength.VOYAGE_NO];
    private byte[] ldVoyageNo = new byte[MessageLength.VOYAGE_NO];
    private byte[] alterGantryCraneId = new byte[MessageLength.GANTRY_CLANE_ID];
    private byte[] planningGroupNo = new byte[MessageLength.PLANNING_GROUP_NO];

    public CTSVehicleStatusReq() {
        SocketCommon.initByteArray(terminalId, ' ');
        SocketCommon.initByteArray(vehicleId, ' ');
        SocketCommon.initByteArray(operatorId, ' ');
        SocketCommon.initByteArray(vehicleStatusCode, ' ');
        SocketCommon.initByteArray(selectStatus, ' ');
        SocketCommon.initByteArray(vesselId, ' ');
        SocketCommon.initByteArray(etaDt, ' ');
        SocketCommon.initByteArray(dsVoyageNo, ' ');
        SocketCommon.initByteArray(ldVoyageNo, ' ');
        SocketCommon.initByteArray(alterGantryCraneId, ' ');
        SocketCommon.initByteArray(planningGroupNo, ' ');
    }

    /**
     * 本船の選択状態を初期化する
     */
    public void resetSelectVessel() {
        setSelectStatus("0");
        SocketCommon.initByteArray(vesselId, ' ');
        SocketCommon.initByteArray(etaDt, ' ');
        SocketCommon.initByteArray(dsVoyageNo, ' ');
        SocketCommon.initByteArray(ldVoyageNo, ' ');
        SocketCommon.initByteArray(alterGantryCraneId, ' ');
    }

    /**
     * 選択本船情報をセットします
     *
     * @param vesselId
     * @param eta
     * @param dsVoyageNo
     * @param ldVoyageNo
     */
    public void setSelectVessel(byte[] vesselId, byte[] eta, byte[] dsVoyageNo, byte[] ldVoyageNo) {
        setSelectVessel(vesselId, eta, dsVoyageNo, ldVoyageNo, null);
    }

    /**
     * 選択本船情報をセットします
     *
     * @param vesselId
     * @param eta
     * @param dsVoyageNo
     * @param ldVoyageNo
     * @param alterGcId
     */
    public void setSelectVessel(byte[] vesselId, byte[] eta, byte[] dsVoyageNo, byte[] ldVoyageNo, byte[] alterGcId) {
        setSelectStatus("1");
        if (null != vesselId) {
            SocketCommon.copyByteArray(vesselId, this.vesselId, 0);
        }
        if (null != eta) {
            SocketCommon.copyByteArray(eta, this.etaDt, 0);
        }
        if (null != dsVoyageNo) {
            SocketCommon.copyByteArray(dsVoyageNo, this.dsVoyageNo, 0);
        }
        if (null != ldVoyageNo) {
            SocketCommon.copyByteArray(ldVoyageNo, this.ldVoyageNo, 0);
        }
        if (null != alterGcId) {
            SocketCommon.copyByteArray(alterGcId, this.alterGantryCraneId, 0);
        }
    }

    /**
     * @return the terminalId
     */
    public String getTerminalId() {
        String buf = SocketCommon.convertBytesToString(terminalId);
        return buf;
    }

    /**
     * @param terminalId the terminalId to set
     */
    public void setTerminalId(String terminalId) {
        byte[] buf = SocketCommon.convertStringToBytes(terminalId, this.terminalId.length);
        this.terminalId = buf;
    }

    /**
     * @return the vechicleId
     */
    public String getVehicleId() {
        String buf = SocketCommon.convertBytesToString(vehicleId);
        return buf;
    }

    /**
     * @param vehicleId the vehicleId to set
     */
    public void setVechicleId(String vehicleId) {
        byte[] buf = SocketCommon.convertStringToBytes(vehicleId, this.vehicleId.length);
        this.vehicleId = buf;
    }

    /**
     * @return the operatorId
     */
    public String getOperatorId() {
        String buf = SocketCommon.convertBytesToString(operatorId);
        return buf;
    }

    /**
     * @param operatorId the operatorId to set
     */
    public void setOperatorId(String operatorId) {
        byte[] buf = SocketCommon.convertStringToBytes(operatorId, this.operatorId.length);
        this.operatorId = buf;
    }

    /**
     * @return the vehicleStatusCode
     */
    public String getVehicleStatusCode() {
        String buf = SocketCommon.convertBytesToString(vehicleStatusCode);
        return buf;
    }

    /**
     * @param vehicleStatusCode the vehicleStatusCode to set
     */
    public void setVehicleStatusCode(String vehicleStatusCode) {
        byte[] buf = SocketCommon.convertStringToBytes(vehicleStatusCode, this.vehicleStatusCode.length);
        this.vehicleStatusCode = buf;
    }

    /**
     * @return the selectStatus
     */
    public String getSelectStatus() {
        String buf = SocketCommon.convertBytesToString(selectStatus);
        return buf;
    }

    /**
     * @param selectStatus the selectStatus to set
     */
    public void setSelectStatus(String selectStatus) {
        byte[] buf = SocketCommon.convertStringToBytes(selectStatus, this.selectStatus.length);
        this.selectStatus = buf;
    }

    /**
     * @return the vesselId
     */
    public String getVesselId() {
        String buf = SocketCommon.convertBytesToString(vesselId);
        return buf;
    }

    /**
     * @param vesselId the vesselId to set
     */
    public void setVesselId(String vesselId) {
        byte[] buf = SocketCommon.convertStringToBytes(vesselId, this.vesselId.length);
        this.vesselId = buf;
    }

    /**
     * @return the etaDt
     */
    public String getEtaDt() {
        String buf = SocketCommon.convertBytesToString(etaDt);
        return buf;
    }

    /**
     * @param etaDt the etaDt to set
     */
    public void setEtaDt(String etaDt) {
        byte[] buf = SocketCommon.convertStringToBytes(etaDt, this.etaDt.length);
        this.etaDt = buf;
    }

    /**
     * @return the dsVoyageNo
     */
    public String getDsVoyageNo() {
        String buf = SocketCommon.convertBytesToString(dsVoyageNo);
        return buf;
    }

    /**
     * @param dsVoyageNo the dsVoyageNo to set
     */
    public void setDsVoyageNo(String dsVoyageNo) {
        byte[] buf = SocketCommon.convertStringToBytes(dsVoyageNo, this.dsVoyageNo.length);
        this.dsVoyageNo = buf;
    }

    /**
     * @return the ldVoyageNo
     */
    public String getLdVoyageNo() {
        String buf = SocketCommon.convertBytesToString(ldVoyageNo);
        return buf;
    }

    /**
     * @param ldVoyageNo the ldVoyageNo to set
     */
    public void setLdVoyageNo(String ldVoyageNo) {
        byte[] buf = SocketCommon.convertStringToBytes(ldVoyageNo, this.ldVoyageNo.length);
        this.ldVoyageNo = buf;
    }

    /**
     * @return the alterGantryCraneId
     */
    public String getAlterGantryCraneId() {
        String buf = SocketCommon.convertBytesToString(alterGantryCraneId);
        return buf;
    }

    /**
     * @param alterGantryCraneId the alterGantryCraneId to set
     */
    public void setAlterGantryCraneId(String alterGantryCraneId) {
        byte[] buf = SocketCommon.convertStringToBytes(alterGantryCraneId, this.alterGantryCraneId.length);
        this.alterGantryCraneId = buf;
    }

    /**
     * @return the planningGroupNo
     */
    public String getPlanningGroupNo() {
        String buf = SocketCommon.convertBytesToString(planningGroupNo);
        return buf;
    }

    /**
     * @param planningGroupNo the planningGroupNo to set
     */
    public void setPlanningGroupNo(String planningGroupNo) {
        byte[] buf = SocketCommon.convertStringToBytes(planningGroupNo, this.planningGroupNo.length);
        this.planningGroupNo = buf;
    }

    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(terminalId));
        sb.append(SocketCommon.convertBytesToString(vehicleId));
        sb.append(SocketCommon.convertBytesToString(operatorId));
        sb.append(SocketCommon.convertBytesToString(vehicleStatusCode));
        sb.append(SocketCommon.convertBytesToString(selectStatus));
        sb.append(SocketCommon.convertBytesToString(vesselId));
        sb.append(SocketCommon.convertBytesToString(etaDt));
        sb.append(SocketCommon.convertBytesToString(dsVoyageNo));
        sb.append(SocketCommon.convertBytesToString(ldVoyageNo));
        sb.append(SocketCommon.convertBytesToString(alterGantryCraneId));
        sb.append(SocketCommon.convertBytesToString(planningGroupNo));
        return sb.toString();
    }

}
