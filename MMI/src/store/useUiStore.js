import { create } from "zustand";

export const useUiStore = create((set) => ({
  isPageLoading: false,
  setPageLoading: (status) => set({ isPageLoading: status }),
}));
