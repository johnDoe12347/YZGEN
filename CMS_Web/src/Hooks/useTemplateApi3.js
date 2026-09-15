import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { pageApi } from "../api/pageApi";
import { templateApi3 } from "../api/template3Api";

export const pageQueryKeys = {
  all: ["pages"],
  byMenuItem: (templateNo, params) => [
    ...pageQueryKeys.all,
    templateNo,
    params,
  ],
};

export const useTemplateApi3 = (templateNo, params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: pageQueryKeys.byMenuItem(templateNo, queryParams),
    queryFn: () => templateApi3.getTemplateApi3(templateNo, queryParams),
    enabled: !!templateNo,
    staleTime: 5 * 60 * 1000,
    placeholderData: (previousData) => previousData,
  });
};
