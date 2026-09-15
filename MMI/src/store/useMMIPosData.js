import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_MMI_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_MMI_MM;
export const useMMIPosData = create((set) => ({
  mmiPosRawData: [],
  bannerItem: null,
  qrPaymentMiniTitle: null,
  qrPaymentMainTitle: null,
  qrPaymentLists: [],
  builtBusinessMainTitle: null,
  builtBusinessMiniTitle: null,
  builtBusinessLists: [],
  mmiPosDownloadItems: [],
  chooseMMILeftSideItems: [],
  chooseMMIRightSideItems: [],
  howItWorksMainTitle: null,
  howItWorksSetup: [],
  modernizeData: null,
  partnerSayMainTitle: null,
  partnerSayItems: [],
  faqMainTitle: null,
  faqItems: [],
  isLoading: false,
  error: null,

  actions: {
    fetchMMIPosData: async (language) => {
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;
      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull MMI POS data");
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

        // buildBusiness
        const builtBusinessData = resData.filter(
          (item) => item.Section === "builtBusiness",
        );
        const builtBusinessMainTitle = builtBusinessData.find(
          (item) => item.Type === "mainTitle",
        );
        const builtBusinessMiniTitle = builtBusinessData.find(
          (item) => item.Type === "miniTitle",
        );
        const builtBusinessLists = builtBusinessData.filter(
          (item) => item.Type === "step",
        );
        const mmiPosDownloadItems = builtBusinessData.filter(
          (item) => item.Type === "download",
        );

        // choose MMI
        const chooseMMIData = resData.filter(
          (item) => item.Section === "chooseMMI",
        );
        const chooseMMILeftSideItems = chooseMMIData.filter(
          (item) => item.Type === "leftSide",
        );
        const chooseMMIRightSideItems = chooseMMIData.filter(
          (item) => item.Type === "rightSide",
        );

        // how it works
        const howItWorksData = resData.filter(
          (item) => item.Section === "howItWorks",
        );
        const howItWorksMainTitle = howItWorksData.find(
          (item) => item.Type === "mainTitle",
        );
        const howItWorksSetup = howItWorksData.filter(
          (item) => item.Type === "setup",
        );

        // modernize
        const modernizeData = resData.find(
          (item) => item.Section === "modernize",
        );

        // partnerSay
        const partnerSaysData = resData.filter(
          (item) => item.Section === "partnerSay",
        );
        const partnerSayMainTitle = partnerSaysData.find(
          (item) => item.Type === "mainTitle",
        );
        const partnerSayItems = partnerSaysData.filter(
          (item) => item.Type === "comments",
        );

        // FAQ
        const faqData = resData.filter((item) => item.Section === "faq");
        const faqMainTitle = faqData.find((item) => item.Type === "mainTitle");
        const faqItems = faqData.filter((item) => item.Type === "text");

        set({
          mmiPosRawData: resData,
          bannerItem,
          qrPaymentMiniTitle,
          qrPaymentMainTitle,
          qrPaymentLists,
          builtBusinessMainTitle,
          builtBusinessMiniTitle,
          builtBusinessLists,
          mmiPosDownloadItems,
          chooseMMILeftSideItems,
          chooseMMIRightSideItems,
          howItWorksMainTitle,
          howItWorksSetup,
          modernizeData,
          partnerSayMainTitle,
          partnerSayItems,
          faqMainTitle,
          faqItems,
          isLoading: false,
        });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
