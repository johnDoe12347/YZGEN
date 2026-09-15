import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { footerApi } from "../api/footerApi";

export const footerMenuQueryKeys = {
  all: ["footer-menu-items"],
  list: (params) => [...footerMenuQueryKeys.all, { ...params }],
};

export const usefooterItems = (params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: footerMenuQueryKeys.list(queryParams),
    queryFn: () => footerApi.getfooterItems(queryParams),
    select: (response) => {
      // Safely access data arrays matching your backend JSON structure
      if (response?.success && Array.isArray(response?.data)) {
        return response.data;
      }
      return [];
    },
    staleTime: 5 * 60 * 1000, // Keep data fresh for 5 minutes
    placeholderData: (previousData) => previousData,
  });
};
