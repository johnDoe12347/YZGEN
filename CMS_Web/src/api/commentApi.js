import { apiClient } from "./apiClient";

export const commentApi = {
  createComment: async (commentData) => {
    const response = await apiClient.post("/comment", commentData);
    return response.data;
  },
};
