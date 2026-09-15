import { apiClient } from "./apiClient";

export const menuApi = {
  getMenuItems: async (queryParams) => {
    const response = await apiClient.get("/menu/parent_child", {
      params: queryParams,
    });
    return response.data;
  },
  submitApplication: async (formData) => {
    const response = await apiClient.post("job-applicant", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });
    return response.data;
  },
  getJobDetail: async (id, lng = "en") => {
    const response = await apiClient.get(`jobcareer/${id}`, {
      params: { lng },
    });
    return response.data;
  },
};
