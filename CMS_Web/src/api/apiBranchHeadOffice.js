import { apiClient } from "./apiClient";

export const headOfficeBranchApi = {
  getHeadOffice: async (params) => {
    const response = await apiClient.get("/branch/head-office", {
      params,
    });

    return response.data;
  },
};
