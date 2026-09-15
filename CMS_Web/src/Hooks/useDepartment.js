import { useQuery } from "@tanstack/react-query";
import { departmentApi } from "../api/departmentApi";
import { useTranslation } from "react-i18next";

export const departmentQueryKeys = {
  all: ["departments"],
  list: (params) => [...departmentQueryKeys.all, params],
};

export const useDepartments = () => {
  const { i18n } = useTranslation();

  return useQuery({
    queryKey: departmentQueryKeys.list({
      lng: i18n.language || "en",
    }),
    queryFn: () =>
      departmentApi.getDepartments({
        lng: i18n.language || "en",
      }),
    staleTime: 5 * 60 * 1000,
  });
};