import { apiClient } from "./apiClient";

export const cityApi = {
  // Ensure `params = {}` is passed as an argument here
  getCities: async (params = {}) => {
    const response = await apiClient.get("/city", { params });
    return response.data;
  },
};
