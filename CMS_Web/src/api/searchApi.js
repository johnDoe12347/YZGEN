import { apiClient } from "./apiClient";

export const searchApi = {
  getSearchResults: async ({ query, lng = "en" }) => {
    if (!query) return [];
    const response = await apiClient.get(
      `/search?q=${encodeURIComponent(query)}&lng=${lng}`,
    );
    return response.data;
  },
};
