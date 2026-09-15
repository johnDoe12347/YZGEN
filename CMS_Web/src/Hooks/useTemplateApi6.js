import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { pageApi } from "../api/pageApi";
import { templateApi3 } from "../api/template3Api";
import { templateApi4 } from "../api/template4Api";
import { templateApi5 } from "../api/template5Api";
import { templateApi6 } from "../api/template6Api";

export const pageQueryKeys = {
  all: ["pages"],
  byMenuItem: (templateNo, params) => [
    ...pageQueryKeys.all,
    templateNo,
    params,
  ],
};

export const useTemplateApi6 = (templateNo, params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: pageQueryKeys.byMenuItem(templateNo, queryParams),
    queryFn: () => templateApi6.getTemplateApi6(templateNo, queryParams),
    enabled: !!templateNo,
    staleTime: 5 * 60 * 1000,
    placeholderData: (previousData) => previousData,
  });
};
