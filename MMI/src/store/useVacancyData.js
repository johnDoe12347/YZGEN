import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_VACANCY_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_VACANCY_MM;
export const useVacancyData = create((set) => ({
  postsList: [], // Holds your job openings rows from the spreadsheet
  bannerItem: null,
  latestJobList: [],
  modernize: [],
  joinTeam: [],
  isLoading: false,
  error: null,

  actions: {
    fetchVacancyData: async (language) => {
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;

      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull Vacancy spreadsheet data");

        const resData = await res.json();

        // Parsing layout categories
        const bannerItem =
          resData.find((item) => item.Section === "banner") || null;
        const modernize = resData.filter(
          (item) => item.Section === "modernize",
        );
        const postsList = resData.filter((item) => item.Section === "posts");
        const joinTeam = resData.filter((item) => item.Section === "joinTeam");

        const latestJobData = resData.filter(
          (item) => item.Section === "latestJobs",
        );
        const latestJobList = latestJobData.filter(
          (item) => item.Type === "text",
        );

        // Save into global state
        set({
          postsList,
          bannerItem,
          latestJobList,
          modernize,
          joinTeam,
          isLoading: false,
        });
      } catch (error) {
        set({ error: error.message, isLoading: false });
        console.error("Error fetching sheet rows:", error);
      }
    },
  },
}));
