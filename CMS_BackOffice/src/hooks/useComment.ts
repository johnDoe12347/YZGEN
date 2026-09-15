import {
  useQuery,
  useMutation,
  useQueryClient,
} from "@tanstack/react-query";

import { commentService } from "../services/comment.service";

export const useGetCommentsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["comments", page, q],
    queryFn: async () => {
      const response = await commentService.getAll(page, q);
      return response.data;
    },
  });
};

export const useUpdateCommentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: commentService.update,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["comments"],
      });
    },
  });
};

export const useDeleteCommentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: commentService.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["comments"],
      });
    },
  });
};