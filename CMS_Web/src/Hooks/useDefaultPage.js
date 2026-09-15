import { useQuery } from "@tanstack/react-query";
import { defaultApi } from "../api/defaultApi";

export const useDefaultPage = (menuItemId, categoryId, lng = "en") => {
  return useQuery({
    // Keeps unique cache buckets for every unique page combination
    queryKey: ["pageDetails", menuItemId, categoryId, lng],
    queryFn: () => defaultApi.getPageDetails(menuItemId, categoryId, lng),
    // Disable automatic running if IDs aren't present yet
    enabled: !!menuItemId && !!categoryId, 
    staleTime: 1000 * 60 * 5, // 5 minutes cache stability
  });
};