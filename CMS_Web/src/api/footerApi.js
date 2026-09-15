import { apiClient } from "./apiClient";

export const footerApi = {
  getfooterItems: async (params = {}) => {
    const lng = params.lng || "en";
    const response = await apiClient.get(
      `/menu/parent_child_footer?lng=${lng}`,
    );
    return response.data;
  },
};
