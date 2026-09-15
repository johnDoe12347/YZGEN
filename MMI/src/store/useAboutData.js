import { create } from "zustand";
import { useUiStore } from "./useUiStore";
const SHEET_URL = import.meta.env.VITE_SHEET_URL_ABOUT_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_ABOUT_MM;
export const useAboutData = create((set) => ({
  aboutRawData: [],
  isLoading: false,
  error: null,
  bannerContent: { text: "", longtext: "" },
  integrityContent: [],
  whoWeAreTexts: { title: "Who We Are", firstText: "", secondText: "" },
  servicesList: [],
  drivingHeading: {
    line1: "What Drives Us",
    line2: "Forward In Serving Our",
    line3: "Clients And Community?",
  },
  missionVisionList: [],
  coreValueText: "",
  miniTitle: "",
  leftSideData: [],
  timeLineItems: [],
  actions: {
    fetchAboutData: async (language) => {
      // 1. Fire up both local loading flags and our universal Layout blocker
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;

      try {
        const res = await fetch(url);
        if (!res.ok)
          throw new Error("Failed to pull About Us spreadsheet data");
        const resData = await res.json();

        //  Map Banner node
        const bannerItem = resData.find((item) => item.Section === "banner");
        // core value
        const coreValueText = resData
          .filter((item) => item.Section === "coreValue")
          .map((item) => item.Text)
          .join(" ");
        //Map Integrity array node
        const integrityItems = resData
          .filter((item) => item.Section === "integrity")
          .map((item, index) => ({
            img: item.Img || "/AboutUsPageImg/Vector (1).svg",
            title: item.Title || "",
            text: item.Text || "",
            delay: 0.2 + index * 0.1,
          }));
        // 3. Process Who We Are Main Content Blocks
        const whoweareRows = resData.filter(
          (item) => item.Section === "whoweare",
        );
        const whoWeAreTexts = {
          title: whoweareRows[0]?.Title || "Who We Are",
          firstText: whoweareRows[0]?.Text || "",
          img: whoweareRows[0]?.Img,
          secondText: whoweareRows[1]?.Text || "",
        };

        // 4. Process Services Checklist Checklist Strings
        const servicesList = whoweareRows
          .filter((item) => item.Type === "services")
          .map((item) => item.Title); // Fallback depending on your column filling

        // 5. Process Driving Section Headline Texts
        const line1 =
          whoweareRows.find((item) => item.Type === "firstLine")?.Title ||
          "What Drives Us";
        const line2 =
          whoweareRows.find((item) => item.Type === "secondLine")?.Title ||
          "Forward In Serving Our";
        const line3 =
          whoweareRows.find((item) => item.Type === "thirdLine")?.Title ||
          "Clients And Community?";

        // 6. Process Mission / Vision Component Cards
        const missionVisionList = whoweareRows
          .filter((item) => item.Type === "missionVision")
          .map((item) => ({
            title: item.Title || "",
            text: item.Text || "",
          }));
        // time line data
        const timeLineData = resData.filter(
          (item) => item.Section === "timeline",
        );
        const timeLineItems = timeLineData
          .filter((item) => item.Type === "rightSide")
          .map((item) => ({
            year: item.Title || "",
            text: item.Text || "",
            img: item.Img || "/AboutUsPageImg/Vector (1).svg",
          }));
        const miniTitle =
          timeLineData.find((item) => item.Type === "miniTitle")?.Title || "";
        const leftSideData = timeLineData
          .filter((item) => item.Type === "leftSide")
          .map((item) => ({
            title: item.Title || "",
            text: item.Text || "",
          }));

        // Save state atomically
        set({
          aboutRawData: resData,
          bannerContent: {
            text: bannerItem?.Title || "",
            longtext: bannerItem?.Text || "",
          },
          integrityContent: integrityItems,
          whoWeAreTexts,
          servicesList,
          drivingHeading: { line1, line2, line3 },
          missionVisionList,
          coreValueText,
          miniTitle,
          leftSideData,
          timeLineItems,
          isLoading: false,
        });
      } catch (err) {
        set({ error: err.message, isLoading: false });
      }
    },
  },
}));
