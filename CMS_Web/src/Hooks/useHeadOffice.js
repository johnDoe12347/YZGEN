import { useQuery } from "@tanstack/react-query";
import { branchApi } from "../api/branchApi";
import { useTranslation } from "react-i18next";
import { headOfficeBranchApi } from "../api/apiBranchHeadOffice";

export const branchQueryKeys = {
  all: ["branches"],
  headOffice: (params) => [...branchQueryKeys.all, "head-office", params],
};

export const useHeadOffice = () => {
  const { i18n } = useTranslation();

  return useQuery({
    queryKey: branchQueryKeys.headOffice({
      lng: i18n.language || "en",
    }),
    queryFn: () =>
      headOfficeBranchApi.getHeadOffice({
        lng: i18n.language || "en",
      }),
    staleTime: 5 * 60 * 1000,
    select: (data) => data?.data?.[0] || null,
  });
};
