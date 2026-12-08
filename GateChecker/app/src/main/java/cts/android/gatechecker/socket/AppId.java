package cts.android.gatechecker.socket;

/**
 * アプリケーションID
 */
public enum AppId {
    /**
     * None
     */
    None(0),
    /**
     * Y.O
     */
    APPL_YO(0x0100),
    /**
     * Data Base
     */
    APPL_DB(0x0200),
    /**
     * Host Gateway
     */
    APPL_HGW(0x0300),
    /**
     * A.A
     */
    APPL_AA(0x0400),
    /**
     * W.D
     */
    APPL_WD(0x0401),
    /**
     * D.C
     */
    APPL_DC(0x0500),
    /**
     * Y.O.S
     */
    APPL_YOS(0x0600),
    /**
     * Foreman
     */
    APPL_FO(0x0601),
    /**
     * Top Checker
     */
    APPL_TV(0x0602),
    /**
     * Side Checker
     */
    APPL_SV(0x0603),
    /**
     * Reefer Checker
     */
    APPL_RC(0x0604),
    /**
     * Yard Chassis
     */
    APPL_YC(0x0605),
    /**
     * Automotive Terminal Manager
     */
    APPL_CPC(0x0606),
    /**
     * Automotive Terminal (Transfer Crane)
     */
    APPL_TC(0x0607),
    /**
     * Automotive Terminal (Top Lifter)
     */
    APPL_TL(0x0608),
    /**
     * Vessel Planning
     */
    APPL_VP(0x0700),
    /**
     * Yard Planning
     */
    APPL_YP(0x0800),
    /**
     * Yard Planning (VAN Pool)
     */
    APPL_VANYP(0x0801),
    /**
     * Truck Gate System
     */
    APPL_TGS(0x0A00),
    /**
     * Clerk
     */
    APPL_CLK(0x0A02),
    /**
     * Gate Checker
     */
    APPL_GCK(0x0A03),
    /**
     * DLC
     */
    APPL_DLC(0x0B00),
    /**
     * C.M
     */
    APPL_CM(0x0C00);

    private int value;

    private AppId(int n) {
        this.value = n;
    }

    public int getValue() {
        return value;
    }
}