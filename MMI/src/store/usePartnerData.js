import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_PARTNER_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_PARTNER_MM;
export const usePartnerData = create((set) => ({
  // partnerRawData: [],
  bannerItem: "",
  strategicMainTitle: "",
  strategicMiniTitle: "",
  strategicLists: [],
  partnerWorkMainTitle: "",
  partnerWorkMiniTitle: "",
  partnerWorkLists: [],
  partnerDownloadItems: [],
  partnerDownlaodLink: "",
  leftSideChooseZappItems: [],
  rightSideChooseZappItems: [],
  partnerSayItems: [],
  partnerSayMainTitle: "",
  faqItems: [],
  faqMainTitle: "",
  isLoading: false,
  error: null,
  actions: {
    fetchPartnerData: async (language) => {
      // 1. Fire up both local loading flags and our universal Layout blocker
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;
      try {
        const res = await fetch(url);
        if (!res.ok)
          throw new Error("Failed to pull Zapp Partner spreadsheet data");
        const resData = await res.json();
        const bannerItem = resData.find((item) => item.Section === "banner");
        // Strategic
        const strategicItems = resData.filter(
          (item) => item.Section === "strategic",
        );
        const strategicMainTitle = strategicItems.find(
          (item) => item.Type === "mainTitle",
        );
        const strategicMiniTitle = strategicItems.find(
          (item) => item.Type === "miniTitle",
        );
        const strategicLists = strategicItems.filter(
          (item) => item.Type === "text",
        );
        // partner work
        const partnerWorkItems = resData.filter(
          (item) => item.Section === "partnerWorks",
        );
        const partnerWorkMainTitle = partnerWorkItems.find(
          (item) => item.Type === "mainTitle",
        )
          ? partnerWorkItems[0].Title
          : "";
        const partnerWorkMiniTitle = partnerWorkItems.find(
          (item) => item.Type === "miniTitle",
        )
          ? partnerWorkItems[0].Title
          : "";
        const partnerWorkLists = partnerWorkItems.filter(
          (item) => item.Type === "step",
        );
        const partnerDownloadItems = partnerWorkItems.filter(
          (item) => item.Type === "downlaod",
        );
        const partnerDownlaodLink = partnerWorkItems.find(
          (item) => item.Type === "link",
        );

        // ChooseZapp
        const chooseZappItems = resData.filter(
          (item) => item.Section === "chooseZapp",
        );
        const leftSideChooseZappItems = chooseZappItems.filter(
          (item) => item.Type === "leftSide",
        );
        const rightSideChooseZappItems = chooseZappItems.filter(
          (item) => item.Type === "rightSide",
        );

        // partnerSay
        const partnerSaysData = resData.filter(
          (item) => item.Section === "partnerSay",
        );
        const partnerSayItems = partnerSaysData.filter(
          (item) => item.Type === "comments",
        );
        const partnerSayMainTitle = partnerSayItems.find(
          (item) => item.Type === "mainTitle",
        );
        // FAQ
        const faqData = resData.filter((item) => item.Section === "faq");
        const faqItems = faqData.filter((item) => item.Type === "text");
        const faqMainTitle = faqItems.find((item) => item.Type === "mainTitle");
        set({
          partnerRawData: resData,
          bannerItem,
          strategicMainTitle,
          strategicMiniTitle,
          strategicLists,
          partnerWorkMainTitle,
          partnerWorkMiniTitle,
          partnerWorkLists,
          partnerDownloadItems,
          partnerDownlaodLink,
          leftSideChooseZappItems,
          rightSideChooseZappItems,
          partnerSayItems,
          partnerSayMainTitle,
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
