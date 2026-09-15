import { useQuery } from "@tanstack/react-query";
import { searchApi } from "../api/searchApi";

export const useSearch = (query, lng = "en") => {
  return useQuery({
    queryKey: ["search", query, lng],
    queryFn: () => searchApi.getSearchResults({ query, lng }),
    // Only run the query when there are at least 2 characters
    enabled: Boolean(query && query.trim().length >= 2),
    staleTime: 1000 * 60 * 5,
  });
};
