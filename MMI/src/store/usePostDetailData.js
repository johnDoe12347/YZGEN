import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_POST_DETAILS_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_POST_DETAILS_MM;

export const usePostDetailData = create((set) => ({
  postDetails: null,
  isLoading: false,
  error: null,

  actions: {
    fetchPostDetailData: async (language, targetPostKey) => {
      if (!targetPostKey) return;

      set({ isLoading: true, error: null, postDetails: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;

      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull dynamic Post Detail data");
        const resData = await res.json();

        // 1. Gather all dynamic layout blocks sharing the same PostKey
        const matchedPostRows = resData.filter(
          (item) =>
            item.Section === "postDetails" &&
            String(item.PostKey) === String(targetPostKey),
        );

        // 2. Locate the core mainTitle row configuration block
        const mainTitleRow = matchedPostRows.find(
          (item) => item.Type === "mainTitle",
        );

        if (!mainTitleRow) {
          throw new Error(
            `No post configuration found for key: "${targetPostKey}"`,
          );
        }

        // 3. Setup structural frontend target data tree
        const assembledDetails = {
          postKey: targetPostKey,
          title: mainTitleRow.Title || "",
          meta: mainTitleRow.Text || "", // e.g. "Jun 30, 2026"
          img: mainTitleRow.Img || "",
          video: mainTitleRow.Video || "",
          contentBlocks: [],
        };

        // 4. Group rows sequentially into their respective content types
        matchedPostRows.forEach((row) => {
          if (row.Type.startsWith("paragraph")) {
            // Add standalone paragraphs
            assembledDetails.contentBlocks.push({
              type: "paragraph",
              text: row.Text || "",
              img: row.Img || "",
            });
          } else if (row.Type === "list") {
            // Find if the previous block is already a list group to combine list items together
            const lastBlock =
              assembledDetails.contentBlocks[
                assembledDetails.contentBlocks.length - 1
              ];

            if (lastBlock && lastBlock.type === "listGroup") {
              lastBlock.items.push(row.Text || "");
            } else {
              // Create a brand new list group block
              assembledDetails.contentBlocks.push({
                type: "listGroup",
                items: [row.Text || ""],
              });
            }
          }
        });

        set({ postDetails: assembledDetails, isLoading: false });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
