import { apiClient } from "./apiClient";

export const postDetailApi = {
  getPostDetail: async ({ id, lng }) => {
    const response = await apiClient.get(`/post/${id}`, {
      params: { lng },
    });
    return response.data;
  },
};
