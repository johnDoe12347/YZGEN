import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { pageApi } from "../api/pageApi";

export const pageQueryKeys = {
  all: ["pages"],
  byMenuItem: (menuItemId, params) => [
    ...pageQueryKeys.all,
    menuItemId,
    params,
  ],
};

export const useHomeData = (menuItemId, params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: pageQueryKeys.byMenuItem(menuItemId, queryParams),
    queryFn: () => pageApi.getPageByMenuItemId(menuItemId, queryParams),
    enabled: !!menuItemId,
    staleTime: 5 * 60 * 1000,
    placeholderData: (previousData) => previousData,

    // 2. Filter down to only get the object where menu name is "Home"
    select: (apiResponse) => {
      if (!apiResponse?.data) return null;

      // Find the specific item matching your home menu definition
      return (
        apiResponse.data.find(
          (page) =>
            page.menu?.name?.toLowerCase() === "/" ||
            page.is_show_on_home === 1,
        ) || null
      );
    },
  });
};
