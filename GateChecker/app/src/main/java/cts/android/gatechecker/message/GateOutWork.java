package cts.android.gatechecker.message;

import androidx.annotation.NonNull;

import cts.android.gatechecker.socket.SocketCommon;
import cts.android.gatechecker.socket.message.MessageLength;
import cts.android.gatechecker.socket.message.SocketMessageBase;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

public class GateOutWork extends SocketMessageBase implements Serializable {
    protected int length = 0;
    private byte[] dbSeq = new byte[MessageLength.DB_SEQ];
    private byte[] placardNo = new byte[MessageLength.PLACARD_NO];
    private byte[] containerNo = new byte[MessageLength.CONTAINER_NO];
    private byte[] containerType = new byte[MessageLength.CONTAINER_TYPE];
    private byte[] containerSize = new byte[MessageLength.CONTAINER_SIZE];
    private byte[] containerHeight = new byte[MessageLength.CONTAINER_HEIGHT];
    private byte[] frightStatusId = new byte[MessageLength.FREIGHT_STATUS_ID];
    private byte[] shippingCd = new byte[MessageLength.SHIPPING_CD];
    private byte[] originalContractorCD = new byte[MessageLength.ORGNL_CONTRACTOR_CD];
    private byte[] domesticProduct = new byte[MessageLength.DOMESTIC_PRODUCT];
    private byte[] gateRemarks = new byte[MessageLength.GATE_REMARKS];
    private byte[] seal1 = new byte[MessageLength.SEAL1];
    private byte[] isSealEdit1 = new byte[MessageLength.IS_SEAL_EDIT1];
    private byte[] isResaL1 = new byte[MessageLength.IS_RESEAL1];
    private byte[] resealReasonCode1 = new byte[MessageLength.RESEAL_REASON_CODE1];
    private byte[] seal2 = new byte[MessageLength.SEAL2];
    private byte[] isSealEdit2 = new byte[MessageLength.IS_SEAL_EDIT2];
    private byte[] isResaL2 = new byte[MessageLength.IS_RESEAL2];
    private byte[] resealReasonCode2 = new byte[MessageLength.RESEAL_REASON_CODE2];
    private byte[] seal3 = new byte[MessageLength.SEAL3];
    private byte[] isSealEdit3 = new byte[MessageLength.IS_SEAL_EDIT3];
    private byte[] isResaL3 = new byte[MessageLength.IS_RESEAL3];
    private byte[] resealReasonCode3 = new byte[MessageLength.RESEAL_REASON_CODE3];
    private byte[] damageScale = new byte[MessageLength.DAMAGE_SCALE];
    //for damage info list process
    private byte[] damageCnt = new byte[MessageLength.DAMAGE_CNT];
    private byte[] dmgTypeCode = new byte[MessageLength.DMGTYPE_CODE];
    private List<DamageInfo> damageInfos;

    public GateOutWork() {
        damageInfos = new ArrayList<DamageInfo>();
    }

    /**
     * Constructor
     *
     * @param data Receive data
     */
    public GateOutWork(int startIndex, byte[] data) {
        mapData(startIndex, data);
    }

    /**
     * @param startIndex message pass from byte[] to digit counts
     * @param data
     */
    private void mapData(int startIndex, byte[] data) {
        int index = startIndex;
        index = SocketCommon.copyByteArray(data, index, dbSeq);
        index = SocketCommon.copyByteArray(data, index, placardNo);
        index = SocketCommon.copyByteArray(data, index, containerNo);
        index = SocketCommon.copyByteArray(data, index, containerSize);
        index = SocketCommon.copyByteArray(data, index, containerType);
        index = SocketCommon.copyByteArray(data, index, containerHeight);
        index = SocketCommon.copyByteArray(data, index, frightStatusId);
        index = SocketCommon.copyByteArray(data, index, shippingCd);
        index = SocketCommon.copyByteArray(data, index, originalContractorCD);
        index = SocketCommon.copyByteArray(data, index, domesticProduct);
        index = SocketCommon.copyByteArray(data, index, gateRemarks);
        index = SocketCommon.copyByteArray(data, index, seal1);
        index = SocketCommon.copyByteArray(data, index, isSealEdit1);
        index = SocketCommon.copyByteArray(data, index, isResaL1);
        index = SocketCommon.copyByteArray(data, index, resealReasonCode1);
        index = SocketCommon.copyByteArray(data, index, seal2);
        index = SocketCommon.copyByteArray(data, index, isSealEdit2);
        index = SocketCommon.copyByteArray(data, index, isResaL2);
        index = SocketCommon.copyByteArray(data, index, resealReasonCode2);
        index = SocketCommon.copyByteArray(data, index, seal3);
        index = SocketCommon.copyByteArray(data, index, isSealEdit3);
        index = SocketCommon.copyByteArray(data, index, isResaL3);
        index = SocketCommon.copyByteArray(data, index, resealReasonCode3);
        index = SocketCommon.copyByteArray(data, index, damageScale);
        index = SocketCommon.copyByteArray(data, index, damageCnt);
        this.length = index - startIndex;
    }

    public String getDbSeq() {
        return SocketCommon.convertBytesToString(dbSeq);
    }

    public void setDbSeq(String seq) {
        this.dbSeq = SocketCommon.convertStringToBytes(seq, this.dbSeq.length);
    }

    /**
     * @return the containerNo
     */
    public String getContainerNo() {
        return SocketCommon.convertBytesToString(containerNo);
    }

    /**
     * @param containerNo the containerNo to set
     */
    public void setContainerNo(String containerNo) {
        this.containerNo = SocketCommon.convertStringToBytes(containerNo, this.containerNo.length);
    }

    /**
     * @return the containerType
     */
    public String getContainerType() {
        return SocketCommon.convertBytesToString(containerType);
    }

    /**
     * @param containerType the containerType to set
     */
    public void setContainerType(String containerType) {
        this.containerType = SocketCommon.convertStringToBytes(containerType, this.containerType.length);
    }

    /**
     * @return the containerSize
     */
    public String getContainerSize() {
        return SocketCommon.convertBytesToString(containerSize);
    }

    /**
     * @param containerSize the containerSize to set
     */
    public void setContainerSize(String containerSize) {
        this.containerSize = SocketCommon.convertStringToBytes(containerSize, this.containerSize.length);
    }

    public String getShippingCD() {
        return SocketCommon.convertBytesToString(shippingCd);
    }

    public void setShippingCd(String shippingCd) {
        this.shippingCd = SocketCommon.convertStringToBytes(shippingCd, this.shippingCd.length);
    }

    public String getOriginalContractorCD() {
        return SocketCommon.convertBytesToString(originalContractorCD);
    }

    public void setOriginalContractorCD(String s) {
        this.originalContractorCD = SocketCommon.convertStringToBytes(s, this.originalContractorCD.length);
    }

    public String getPlacardNo() {
        return SocketCommon.convertBytesToString(placardNo);
    }

    public void setPlacardNo(String placardNo) {
        this.placardNo = SocketCommon.convertStringToBytes(placardNo, this.placardNo.length);
        ;
    }

    public String getContainerHeight() {
        return SocketCommon.convertBytesToString(containerHeight);
    }

    public void setContainerHeight(String containerHeight) {
        this.containerHeight = SocketCommon.convertStringToBytes(containerHeight, this.containerHeight.length);
        ;
    }

    public String getFrightStatusId() {
        return SocketCommon.convertBytesToString(frightStatusId);
    }

    public void setFrightStatusId(String frightStatusId) {
        this.frightStatusId = SocketCommon.convertStringToBytes(frightStatusId, this.frightStatusId.length);
        ;
    }

    public String getDomesticProduct() {
        return SocketCommon.convertBytesToString(domesticProduct);
    }

    public void setDomesticProduct(String domesticProduct) {
        this.domesticProduct = SocketCommon.convertStringToBytes(domesticProduct, this.domesticProduct.length);
        ;
    }

    public String getGateRemarks() {
        return SocketCommon.convertBytesToString(gateRemarks);
    }

    public void setGateRemarks(String gateRemarks) {
        this.gateRemarks = SocketCommon.convertStringToBytes(gateRemarks, this.gateRemarks.length);
        ;
    }

    public String getSeal1() {
        return SocketCommon.convertBytesToString(seal1);
    }

    public void setSeal1(String seal1) {
        this.seal1 = SocketCommon.convertStringToBytes(seal1, this.seal1.length);
        ;
    }

    public String getIsSealEdit1() {
        return SocketCommon.convertBytesToString(isSealEdit1);
    }

    public void setIsSealEdit1(String isSealEdit1) {
        this.isSealEdit1 = SocketCommon.convertStringToBytes(isSealEdit1, this.isSealEdit1.length);
        ;
    }

    public String getIsResaL1() {
        return SocketCommon.convertBytesToString(isResaL1);
    }

    public void setIsResaL1(String isResaL1) {
        this.isResaL1 = SocketCommon.convertStringToBytes(isResaL1, this.isResaL1.length);
        ;
    }

    public String getResealReasonCode1() {
        return SocketCommon.convertBytesToString(resealReasonCode1);
    }

    public void setResealReasonCode1(String resealReasonCode1) {
        this.resealReasonCode1 = SocketCommon.convertStringToBytes(resealReasonCode1, this.resealReasonCode1.length);
        ;
    }

    public String getSeal2() {
        return SocketCommon.convertBytesToString(seal2);
    }

    public void setSeal2(String seal2) {
        this.seal2 = SocketCommon.convertStringToBytes(seal2, this.seal2.length);
        ;
    }

    public String getIsSealEdit2() {
        return SocketCommon.convertBytesToString(isSealEdit2);
    }

    public void setIsSealEdit2(String isSealEdit2) {
        this.isSealEdit2 = SocketCommon.convertStringToBytes(isSealEdit2, this.isSealEdit2.length);
        ;
    }

    public String getIsResaL2() {
        return SocketCommon.convertBytesToString(isResaL2);
    }

    public void setIsResaL2(String isResaL2) {
        this.isResaL2 = SocketCommon.convertStringToBytes(isResaL2, this.isResaL2.length);
        ;
    }

    public String getResealReasonCode2() {
        return SocketCommon.convertBytesToString(resealReasonCode2);
    }

    public void setResealReasonCode2(String resealReasonCode2) {
        this.resealReasonCode2 = SocketCommon.convertStringToBytes(resealReasonCode2, this.resealReasonCode2.length);
        ;
    }

    public String getSeal3() {
        return SocketCommon.convertBytesToString(seal3);
    }

    public void setSeal3(String seal3) {
        this.seal3 = SocketCommon.convertStringToBytes(seal3, this.seal3.length);
        ;
    }

    public String getIsSealEdit3() {
        return SocketCommon.convertBytesToString(isSealEdit3);
    }

    public void setIsSealEdit3(String isSealEdit3) {
        this.isSealEdit3 = SocketCommon.convertStringToBytes(isSealEdit3, this.isSealEdit3.length);
        ;
    }

    public String getIsResaL3() {
        return SocketCommon.convertBytesToString(isResaL3);
    }

    public void setIsResaL3(String isResaL3) {
        this.isResaL3 = SocketCommon.convertStringToBytes(isResaL3, this.isResaL3.length);
        ;
    }

    public String getResealReasonCode3() {
        return SocketCommon.convertBytesToString(resealReasonCode3);
    }

    public void setResealReasonCode3(String resealReasonCode3) {
        this.resealReasonCode3 = SocketCommon.convertStringToBytes(resealReasonCode3, this.resealReasonCode3.length);
    }

    public String getDamageCnt() {
        return SocketCommon.convertBytesToString(damageCnt);
    }

    public void setDamageCnt(String damageCnt) {
        this.damageCnt = SocketCommon.convertStringToBytes(damageCnt, this.damageCnt.length);
    }

    public String getDamageScale() {
        return SocketCommon.convertBytesToString(damageScale);
    }

    public void setDamageScale(String damageScale) {
        this.damageScale = SocketCommon.convertStringToBytes(damageScale, this.damageScale.length);
    }

    public String getDmgTypeCode() {
        return SocketCommon.convertBytesToString(dmgTypeCode);
    }

    public void setDmgTypeCode(String dmgTypeCode) {
        this.dmgTypeCode = SocketCommon.convertStringToBytes(dmgTypeCode, this.dmgTypeCode.length);
    }

    public List<DamageInfo> getDamageInfos() {
        return damageInfos;
    }

    public void setDamageInfos(List<DamageInfo> damageInfos) {
        this.damageInfos = damageInfos;
    }

    @NonNull
    @Override
    public String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(SocketCommon.convertBytesToString(dbSeq));
        sb.append(SocketCommon.convertBytesToString(placardNo));
        sb.append(SocketCommon.convertBytesToString(containerNo));
        sb.append(SocketCommon.convertBytesToString(containerSize));
        sb.append(SocketCommon.convertBytesToString(containerType));
        sb.append(SocketCommon.convertBytesToString(containerHeight));
        sb.append(SocketCommon.convertBytesToString(frightStatusId));
        sb.append(SocketCommon.convertBytesToString(shippingCd));
        sb.append(SocketCommon.convertBytesToString(originalContractorCD));
        sb.append(SocketCommon.convertBytesToString(domesticProduct));
        sb.append(SocketCommon.convertBytesToString(gateRemarks));
        sb.append(SocketCommon.convertBytesToString(seal1));
        sb.append(SocketCommon.convertBytesToString(isSealEdit1));
        sb.append(SocketCommon.convertBytesToString(isResaL1));
        sb.append(SocketCommon.convertBytesToString(resealReasonCode1));
        sb.append(SocketCommon.convertBytesToString(seal2));
        sb.append(SocketCommon.convertBytesToString(isSealEdit2));
        sb.append(SocketCommon.convertBytesToString(isResaL2));
        sb.append(SocketCommon.convertBytesToString(resealReasonCode2));
        sb.append(SocketCommon.convertBytesToString(seal3));
        sb.append(SocketCommon.convertBytesToString(isSealEdit3));
        sb.append(SocketCommon.convertBytesToString(isResaL3));
        sb.append(SocketCommon.convertBytesToString(resealReasonCode3));
        sb.append(SocketCommon.convertBytesToString(damageScale));
        sb.append(SocketCommon.convertBytesToString(damageCnt));
        return sb.toString();
    }
}
