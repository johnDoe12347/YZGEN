import { useQuery } from "@tanstack/react-query";
import { branchApi } from "../api/branchApi";

export const useBranches = () => {
  return useQuery({
    // Adding searchKeyword to the queryKey ensures automatic refetching when the keyword updates
    queryKey: ["branches"],
    queryFn: () => branchApi.getBranches(),
    select: (response) => {
      // Safely access data arrays matching your backend JSON structure
      if (response?.success && Array.isArray(response?.data)) {
        return response.data;
      }
      return [];
    },
    staleTime: 5 * 60 * 1000, // Keep data fresh for 5 minutes
  });
};
