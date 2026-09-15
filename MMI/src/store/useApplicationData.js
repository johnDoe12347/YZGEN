import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_JOB_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_JOB_MM;

export const useJobApplicationData = create((set) => ({
  bannerItem: null,
  jobDetails: null,
  isLoading: false,
  error: null,

  actions: {
    fetchJobApplicationData: async (Language, targetJobRef) => {
      // If no reference is provided, don't run the fetch logic
      if (!targetJobRef) return;

      set({ isLoading: true, error: null, jobDetails: null });
      const url = Language === "mm" ? MM_SHEET_URL : SHEET_URL;

      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull Job Application data");
        const resData = await res.json();

        // 1. Grab global components
        const bannerItem =
          resData.find((item) => item.Section === "banner") || null;

        const leftSideData = resData.filter(
          (item) => item.Section === "leftSide",
        );
        const skills = leftSideData.filter((item) => item.Type === "skills");
        const contactLinks = leftSideData.filter(
          (item) => item.Type === "contactLink",
        );

        // 2. Filter rightSide details matching your new unique 'JobRef' column
        // We look inside the row's 'Key' column (or 'JobRef' column if it falls back there)
        const matchedJobRows = resData.filter(
          (item) =>
            item.Section === "rightSide" &&
            (item.JobRef === targetJobRef || item.JobRef === targetJobRef),
        );

        // Find the main row inside the matched rows to extract the title context
        const mainTitleRow = matchedJobRows.find(
          (item) => item.Type === "mainTitle",
        );

        if (!mainTitleRow) {
          throw new Error(
            `No job details found matching Reference ID: "${targetJobRef}"`,
          );
        }

        // 3. Assemble our clean frontend object data structure
        const assembledDetails = {
          ref: targetJobRef,
          title: mainTitleRow.Title || "",
          companyMeta: mainTitleRow.Text || "",
          description: "",
          responsibilities: [],
          requirements: [],
          requiredSkills: skills.map((s) => s.Title || s.Text).filter(Boolean),
          contacts: contactLinks.map((link) => ({
            name: link.Title || "Link",
            url: link.Text || "#",
            icon: link.Img || null,
          })),
        };

        // 4. Map the rest of the matched rows into their respective fields
        matchedJobRows.forEach((row) => {
          if (row.Type === "description") {
            assembledDetails.description = row.Text || "";
          } else if (
            row.Type === "responsibilities" &&
            row.Text &&
            row.Text !== "Key Responsibilities"
          ) {
            assembledDetails.responsibilities.push(row.Text);
          } else if (
            row.Type === "requirements" &&
            row.Text &&
            row.Text !== "Requirements"
          ) {
            assembledDetails.requirements.push(row.Text);
          }
        });

        set({ bannerItem, jobDetails: assembledDetails, isLoading: false });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
