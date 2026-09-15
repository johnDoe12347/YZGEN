import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { postDetailApi } from "../api/postDetailApi";

export const postQueryKeys = {
  all: ["posts"],
  detail: (id, params) => [...postQueryKeys.all, "detail", id, params],
};

export const usePostDetail = (id) => {
  const { i18n } = useTranslation();
  const lang = i18n.language || "en";

  return useQuery({
    queryKey: postQueryKeys.detail(id, { lng: lang }),
    queryFn: () => postDetailApi.getPostDetail({ id, lng: lang }),
    enabled: !!id,
    staleTime: 5 * 60 * 1000,
  });
};
