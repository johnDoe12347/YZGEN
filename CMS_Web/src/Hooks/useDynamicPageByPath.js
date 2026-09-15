// // src/Hooks/useDynamicPageData.js
// import { useQuery } from "@tanstack/react-query";
// import { useTranslation } from "react-i18next";
// import { pageApi } from "../api/pageApi";
// import { useMenuItems } from "./useMenuItems";
// import { findMenuItemIdByPath } from "../utils/findMenuItemIdByPath";

// export const useDynamicPageData = (currentPath) => {
//   const { i18n } = useTranslation();
//   const { data: menuApiResponse } = useMenuItems();
//   const currentLang = i18n.language || "en";

//   // Check if we need to fetch the Home payload (null) or lookup a dynamic inner slug ID
//   const isHomePath = currentPath === "/" || currentPath === "/home";
//   const targetMenuItemId = isHomePath
//     ? "null"
//     : findMenuItemIdByPath(menuApiResponse?.data, currentPath);
//   // console.log(" Dynamic Router Engine Path Check:", {
//   //   currentPath,
//   //   isHomePath,
//   //   targetMenuItemId,
//   // });
//   return useQuery({
//     queryKey: ["pages-stream", targetMenuItemId, currentLang],
//     queryFn: async () => {
//       // Fires /page/menu_item_id/null when targetMenuItemId is "null"
//       return pageApi.getPageByMenuItemId(targetMenuItemId, {
//         lng: currentLang,
//       });
//     },
//     // Only fire if it's the home page, or we successfully found a mapped inner menu item ID
//     enabled: isHomePath || !!targetMenuItemId,
//     staleTime: 5 * 60 * 1000,
//     select: (apiResponse) => {
//       if (apiResponse?.success && Array.isArray(apiResponse.data)) {
//         return apiResponse.data;
//       }
//       return [];
//     },
//   });
// };

// src/Hooks/useDynamicPageData.js
import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { pageApi } from "../api/pageApi";
import { useMenuItems } from "./useMenuItems";
import { findMenuItemIdByPath } from "../utils/findMenuItemIdByPath";

export const useDynamicPageData = (
  currentPath,
  isPreview = false,
  explicitId = null,
) => {
  const { i18n } = useTranslation();
  const { data: menuApiResponse } = useMenuItems();
  const currentLang = i18n.language || "en";

  let targetMenuItemId = null;

  if (isPreview) {
    // In preview mode, use the explicit ID passed from the route parameter
    targetMenuItemId = explicitId;
  } else {
    // Live routing path parsing engine logic
    const isHomePath = currentPath === "/" || currentPath === "/home";
    targetMenuItemId = isHomePath
      ? "null"
      : findMenuItemIdByPath(menuApiResponse?.data, currentPath);
  }

  return useQuery({
    queryKey: [
      "pages-stream",
      targetMenuItemId,
      currentLang,
      isPreview ? "preview" : "live",
    ],
    queryFn: async () => {
      if (isPreview) {
        return pageApi.getPreviewPageByMenuItemId(targetMenuItemId, {
          lng: currentLang,
        });
      }
      return pageApi.getPageByMenuItemId(targetMenuItemId, {
        lng: currentLang,
      });
    },
    enabled: isPreview
      ? targetMenuItemId !== undefined
      : currentPath === "/" || currentPath === "/home" || !!targetMenuItemId,
    staleTime: isPreview ? 0 : 5 * 60 * 1000,

    // ADJUST SELECT TO HANDLE BOTH ARRAYS AND OBJECT PAYLOADS
    select: (apiResponse) => {
      // 1. Standard Response wrapper matching your live framework array
      if (apiResponse?.success && Array.isArray(apiResponse.data)) {
        return apiResponse.data;
      }

      // 2. Direct Root Array Response
      if (Array.isArray(apiResponse)) {
        return apiResponse;
      }

      // 3. Fallback for Sandbox Objects: Detect direct singular block profiles (e.g. template_no: 11)
      const potentialBlock = apiResponse?.data || apiResponse;
      if (
        potentialBlock &&
        typeof potentialBlock === "object" &&
        "template_no" in potentialBlock
      ) {
        return [potentialBlock]; // Normalize it by packing it into an iterable array
      }

      return [];
    },
  });
};
