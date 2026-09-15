import { apiClient } from "./apiClient";

export const departmentApi = {
  getDepartments: async (params) => {
    const response = await apiClient.get("/department", {
      params,
    });

    return response.data;
  },
};