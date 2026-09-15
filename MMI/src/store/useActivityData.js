import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_ACTIVITY_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_ACTIVITY_MM;
export const useActivityData = create((set) => ({
  activityRawData: [],
  bannerItem: null,
  heroSectionItem: null,
  categories: [],
  posts: [],
  joinTeamItem: null,
  isLoading: false,
  error: null,

  actions: {
    fetchActivityData: async (language) => {
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;
      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull activities data");
        const resData = await res.json();

        // 1. Core items extraction
        const bannerItem = resData.find((item) => item.Section === "banner");

        // Hero Section (Usually just one headline item)
        const heroSectionItem = resData.find(
          (item) => item.Section === "heroSection",
        );

        // Multi-item collections
        const categories = resData.filter(
          (item) => item.Section === "categories",
        );
        const posts = resData.filter((item) => item.Section === "posts");

        // Bottom CTA block
        const joinTeamItem = resData.find(
          (item) => item.Section === "joinTeam",
        );

        // 2. Commit extracted blocks to global context store
        set({
          activityRawData: resData,
          bannerItem,
          heroSectionItem,
          categories,
          posts,
          joinTeamItem,
          isLoading: false,
        });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
