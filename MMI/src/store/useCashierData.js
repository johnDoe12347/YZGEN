import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_CASHIER_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_CASHIER_MM;
export const useCashierData = create((set) => ({
  cashierRawData: [],
  bannerItem: null,
  qrPaymentMiniTitle: null,
  qrPaymentMainTitle: null,
  qrPaymentLists: [],
  useZappCashierMainTitle: null,
  useZappCashierMiniTitle: null,
  useZappCashierStepLists: [],
  cashierDownload: [],
  cashierDownloadLink: null,
  leftSideChooseZapp: [],
  rightSideChooseZapp: [],
  modernizeData: null,
  partnerMainTitle: null,
  partnerComments: [],
  faqItems: [],
  faqMainTitle: null,
  isLoading: false,
  error: null,

  actions: {
    fetchCashierData: async (language) => {
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;
      try {
        const res = await fetch(url);
        if (!res.ok)
          throw new Error("Failed to pull Zapp Cashier spreadsheet data");
        const resData = await res.json();

        const bannerItem = resData.find((item) => item.Section === "banner");

        // qrPayment
        const qrPaymentData = resData.filter(
          (item) => item.Section === "qrPayment",
        );
        const qrPaymentMiniTitle = qrPaymentData.find(
          (item) => item.Type === "miniTitle",
        );
        const qrPaymentMainTitle = qrPaymentData.find(
          (item) => item.Type === "mainTitle",
        );
        const qrPaymentLists = qrPaymentData.filter(
          (item) => item.Type === "text",
        );

        // useZappCashier
        const useZappCashierData = resData.filter(
          (item) => item.Section === "useZappCashier",
        );
        const useZappCashierMainTitle = useZappCashierData.find(
          (item) => item.Type === "mainTitle",
        );
        const useZappCashierMiniTitle = useZappCashierData.find(
          (item) => item.Type === "miniTitle",
        );
        const useZappCashierStepLists = useZappCashierData.filter(
          (item) => item.Type === "step",
        );
        const cashierPartnerWorks = resData.filter(
          (item) => item.Section === "partnerWorks",
        );
        const cashierDownload = cashierPartnerWorks.find(
          (item) => item.Type === "download",
        );
        const cashierDownloadLink = cashierPartnerWorks.find(
          (item) => item.Type === "link",
        );

        // Choose zapp
        const chooseZappData = resData.filter(
          (item) => item.Section === "chooseZapp",
        );
        const leftSideChooseZapp = chooseZappData.filter(
          (item) => item.Type === "leftSide",
        );
        const rightSideChooseZapp = chooseZappData.filter(
          (item) => item.Type === "rightSide",
        );

        // modernize
        const modernizeData = resData.find(
          (item) => item.Section === "modernize",
        );

        // partner say (FIXED: Changed '=' to '===')
        const partnerSayData = resData.filter(
          (item) => item.Section === "partnerSay",
        );
        const partnerMainTitle = partnerSayData.find(
          (item) => item.Type === "mainTitle",
        );
        const partnerComments = partnerSayData.filter(
          (item) => item.Type === "comments",
        );

        // faq (FIXED: Corrected filter structure logic)
        const faqData = resData.filter((item) => item.Section === "faq");
        const faqMainTitle = faqData.find((item) => item.Type === "mainTitle");
        const faqItems = faqData.filter((item) => item.Type === "text");

        set({
          bannerItem,
          qrPaymentMiniTitle,
          qrPaymentMainTitle,
          qrPaymentLists,
          useZappCashierMainTitle,
          useZappCashierMiniTitle,
          useZappCashierStepLists,
          cashierDownload,
          cashierDownloadLink,
          leftSideChooseZapp,
          rightSideChooseZapp,
          modernizeData,
          partnerMainTitle,
          partnerComments,
          faqItems,
          faqMainTitle,
          isLoading: false,
        });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
