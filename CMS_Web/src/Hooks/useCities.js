// // Path: src/Hooks/useCities.js
// import { useQuery } from "@tanstack/react-query";
// import { cityApi } from "../api/apiCities";

// export const useCities = () => {
//   return useQuery({
//     queryKey: ["cities", "all"],
//     queryFn: async () => {
//       const response = await cityApi.getCities();
//       return response;
//     },
//     staleTime: 10 * 60 * 1000, // 10 minutes cache
//   });
// };

// Path: src/Hooks/useCities.js
import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { cityApi } from "../api/apiCities";

export const cityQueryKeys = {
  all: ["cities"],
  list: (params) => [...cityQueryKeys.all, { ...params }],
};

export const useCities = (params = {}) => {
  const { i18n } = useTranslation();

  const queryParams = {
    lng: i18n.language || "en",
    ...params,
  };

  return useQuery({
    queryKey: cityQueryKeys.list(queryParams),
    queryFn: () => cityApi.getCities(queryParams),
    select: (response) => {
      // Safely access data arrays matching your backend JSON structure
      if (response?.success && Array.isArray(response?.data)) {
        return response.data;
      }
      return response?.data || [];
    },
    staleTime: 10 * 60 * 1000, // 10 minutes cache
    placeholderData: (previousData) => previousData,
  });
};
