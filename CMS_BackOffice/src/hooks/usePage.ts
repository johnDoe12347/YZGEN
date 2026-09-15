import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import Swal from "sweetalert2";
import { pageService } from "../services/page.service";
import { fileService } from "../services/file.service";


const PAGE_KEY = ["pages"];

  export const useGetPagesQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["pages", page, q],
          queryFn: async () => {
            const response = await pageService.getAll(page, q);
            return response.data;
          },
        });
      };

export const useGetAllPagesQuery = () =>
  useQuery({
    queryKey: PAGE_KEY,
    queryFn: pageService.getAllPage,
  });

export const useCreatePageMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: pageService.createPage,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PAGE_KEY });

      Swal.fire(
        "Created",
        "Page created successfully",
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

export const useUpdatePageMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: pageService.updatePage,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PAGE_KEY });

      Swal.fire(
        "Updated",
        "Page updated successfully",
        "success"
      );
    },

    onError: (err: any) => {
      const errors =  err?.message || err?.response?.data?.message || err?.data?.message;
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

export const useDeletePageMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: pageService.deletePage,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PAGE_KEY });

      Swal.fire(
        "Deleted",
        "Page deleted successfully",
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
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PAGE_KEY });
    },
  });
};

export const useRemoveVideoFileMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: PAGE_KEY});
      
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