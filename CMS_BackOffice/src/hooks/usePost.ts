import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { postService } from "../services/post.service";
import Swal from "sweetalert2";
import { fileService } from "../services/file.service";

  export const useGetPostsQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["pages", page, q],
          queryFn: async () => {
            const response = await postService.getAll(page, q);
            return response.data;
          },
        });
      };

export const useGetAllPostsQuery = () =>
    useQuery({
      queryKey: ["posts"],
      queryFn: postService.getAllPost,
    });

export const useCreatePostMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: postService.createPost,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["posts"] });
      qc.invalidateQueries({ queryKey: ["pages"] }); // Added to update datatables/paginated lists
            Swal.fire(
              "Created",
              "Post created successfully",
              "success"
            );
    },

    onError: (err: any) => {
          const errors =  err?.message || err?.response?.data?.message || err?.data?.message;
          let errorMessage = "Create failed";
          if (errors && typeof errors === "object") {
            errorMessage = Object.values(errors)
              .flat()
              .join("\n");
          }
          Swal.fire("Error", errorMessage, "error");
        },
  });
};

export const useUpdatePostMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: postService.updatePost,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["posts"] });
      qc.invalidateQueries({ queryKey: ["pages"] });

      Swal.fire(
        "Updated",
        "Post updated successfully",
        "success"
      );
    },
    onError: (err: any) => {
      const errors = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Update failed";
      if (errors && typeof errors === "object") {
        errorMessage = Object.values(errors)
          .flat()
          .join("\n");
      }
      Swal.fire("Error", errorMessage, "error");
    },
  });
};

export const useDeletePostMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: postService.deletePost,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["posts"] });
      qc.invalidateQueries({ queryKey: ["pages"] }); // Fixed: Invalidates pagination cache so the datatable updates immediately
       Swal.fire(
            "Deleted",
            "Post deleted successfully",
            "success"
          );
    },

    onError: (err: any) => {
          Swal.fire(
            "Error",
            err?.message || err?.response?.data?.message || err?.data?.message || "Delete failed",
            "error"
          );
        },
  });
};

export const useRemoveFileMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["posts"] });
      qc.invalidateQueries({ queryKey: ["pages"] });
      
      Swal.fire("Deleted", "Video file removed successfully", "success");
    },
    onError: (err: any) => {
      Swal.fire(
        "Error",
        err?.response?.data?.message || "Failed to remove video file",
        "error"
      );
    },
  });
};

export const useRemoveImgFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["posts"] });
      queryClient.invalidateQueries({ queryKey: ["pages"] });
    },
  });
};