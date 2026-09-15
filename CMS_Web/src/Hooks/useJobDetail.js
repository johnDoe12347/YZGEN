import { useQuery } from "@tanstack/react-query";
import { menuApi } from "../api/menuApi";

export const useJobDetail = (id, lng = "en") => {
  return useQuery({
    queryKey: ["jobDetail", id, lng],
    queryFn: () => menuApi.getJobDetail(id, lng),
    enabled: !!id,
    staleTime: 1000 * 60 * 5, // Cache data for 5 minutes
  });
};
