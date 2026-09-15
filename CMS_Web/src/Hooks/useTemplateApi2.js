import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { pageApi } from "../api/pageApi";
import { templateApi2 } from "../api/template2Api";

export const pageQueryKeys = {
  all: ["pages"],
  byMenuItem: (templateNo, params) => [
    ...pageQueryKeys.all,
    templateNo,
    params,
  ],
};

export const useTemplateApi2 = (templateNo, params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: pageQueryKeys.byMenuItem(templateNo, queryParams),
    queryFn: () => templateApi2.getTemplateApi2(templateNo, queryParams),
    enabled: !!templateNo,
    staleTime: 5 * 60 * 1000,
    placeholderData: (previousData) => previousData,

    // 2. Filter down to only get the object where menu name is "Home"
    // select: (apiResponse) => {
    //   if (!apiResponse?.data) return null;

    //   // Find the specific item matching your home menu definition
    //   return apiResponse.data.find((page) => page.template_no === 1) || null;
    // },
  });
};
