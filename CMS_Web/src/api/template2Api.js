import { apiClient } from "./apiClient";

export const templateApi2 = {
  getTemplateApi2: async (templateNo, params) => {
    const response = await apiClient.get(`/page/template_no/${templateNo}`, {
      params,
    });
    return response.data;
  },
};
