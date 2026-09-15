import { apiClient } from "./apiClient";

export const branchApi = {
  getBranches: async () => {
    const response = await apiClient.get("/branch?lng=en");
    return response.data;
  },
};
