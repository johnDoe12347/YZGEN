import { useQuery } from "@tanstack/react-query";
import { menuApi } from "../api/menuApi";
import { useTranslation } from "react-i18next";

export const menuQueryKeys = {
  all: ["menu-items"],
  list: (params) => [...menuQueryKeys.all, { ...params }],
};

export const useMenuItems = (params = {}) => {
  const { i18n } = useTranslation();
  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    // queryParams ensures the cache resets cleanly when changing languages
    queryKey: menuQueryKeys.list(queryParams),
    queryFn: () => menuApi.getMenuItems(queryParams),
    staleTime: 5 * 60 * 1000,
    placeholderData: (previousData) => previousData,
  });
};
