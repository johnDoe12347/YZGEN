import { useMutation } from "@tanstack/react-query";
import { commentApi } from "../api/commentApi";

export const useCreateComment = () => {
  return useMutation({
    mutationFn: (commentData) => commentApi.createComment(commentData),
    onSuccess: (data) => {
      // console.log("Comment submitted successfully:", data);
    },
    onError: (error) => {
      // console.error("Error submitting comment:", error);
    },
  });
};
