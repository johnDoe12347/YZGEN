import { create } from "zustand";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";
const SHEET_URL = import.meta.env.VITE_SHEET_URL_HOME_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_HOME_MM;
export const useHomeData = create((set) => ({
  // rawData: [],
  isLoading: false,
  error: null,
  // Initialized structural nodes
  hero: { title: "", text: "", img: "" },
  future: { mainTitle: "", subTitle: "", listData: [] },
  service: { subTitle: "", solutionList: [] },
  business: {
    mainTitle: "",
    subTitle: "",
    description: "",
    btnText: "",
    shopList: [],
    lastSixShops: [],
  },
  threeSteps: [],

  actions: {
    fetchHomeData: async (language) => {
      set({ isPageLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;

      try {
        const res = await fetch(url);
        if (!res.ok)
          throw new Error("Failed to pull spreadsheet configurations");
        const resData = await res.json();

        // 1. Process Hero (Grab the absolute first item matching 'hero')
        const heroItem = resData.find((item) => item.Section === "hero");

        // 2. Process Future ('trustedPartner')
        const futureData = resData.filter(
          (item) => item.Section === "trustedPartner",
        );
        // Row index 0 is Main Title, Row index 1 is Sub Title, remainder are features
        const futureList = futureData.filter((item) => item.Type !== "text");
        // Safer fallback if types aren't uniform: use slicing relative to your schema
        const mainTitleItem = futureData[0];
        const subTitleItem = futureData[1];
        const listDataItems = futureData.slice(2);

        // 3. Process Service ('solution')
        const solutionData = resData.filter(
          (item) => item.Section === "solution",
        );
        const serviceSubTitle = solutionData.find(
          (item) => item.Type === "secondTitle",
        );
        const servicesList = solutionData.filter(
          (item) => item.Type === "services",
        );

        // 4. Process Business ('mmBranch')
        const mmBranch = resData.filter((item) => item.Section === "mmBranch");
        const merchantsShops = mmBranch.filter((item) => item.Type === "shop");
        const merchantBtn = mmBranch.find((item) => item.Type === "btn");

        // 5. Process Three Steps ('steps')
        // Exclude the configuration header row to grab only actionable steps
        const stepsItems = resData.filter(
          (item) => item.Section === "steps" && item.Type !== "title",
        );

        // Atomic update to apply values globally
        set({
          rawData: resData,
          isPageLoading: false,
          hero: {
            title: heroItem?.Title || "",
            text: heroItem?.Text || "",
            img: heroItem?.Img || "",
          },
          future: {
            mainTitle: mainTitleItem?.Title || "",
            subTitle: subTitleItem?.Title || "",
            listData: listDataItems,
            img: mainTitleItem?.Img || "",
          },
          service: {
            subTitle: serviceSubTitle?.Title || "",
            solutionList: servicesList,
          },
          business: {
            mainTitle: mmBranch[0]?.Title || "",
            subTitle: mmBranch[1]?.Title || "",
            description: mmBranch[1]?.Text || "",
            btnText: merchantBtn?.Title || "",
            shopList: merchantsShops,
            lastSixShops: merchantsShops.slice(-8),
          },
          threeSteps: stepsItems,
        });
      } catch (err) {
        set({ error: err.message, isPageLoading: false });
      }
    },
  },
}));
