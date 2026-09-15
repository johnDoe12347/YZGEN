import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { bannerService } from "../services/banner.service";
import { fileService } from "../services/file.service";
import Swal from "sweetalert2";

const BANNERS_KEY = ["banners"];

export const useGetBannersQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["banners", page, q],
    queryFn: async () => {
      const response = await bannerService.getBanner(page, q);
      return response.data;
    },
  });
};

export const useGetAllBannersQuery = () => {
  return useQuery({
    queryKey: BANNERS_KEY,
    queryFn: bannerService.getAllBanner,
  });
};

// CREATE
export const useCreateBannerMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: bannerService.createBanner,
    onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: BANNERS_KEY });
         Swal.fire({
           icon: "success",
           title: "Created Successfully!",
           text: "Banner has been created successfully.",
           timer: 2000,
           showConfirmButton: false,
         });
       },
       onError: (err: any) => {
         const errorMessage = err?.response?.data?.message || err?.message || "Failed to create job career";
         Swal.fire({
           icon: "error",
           title: "Creation Failed",
           text: errorMessage,
           confirmButtonColor: "#2563eb",
         });
       },
     });
   };

// UPDATE
export const useUpdateBannerMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: bannerService.updateBanner,
    onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: BANNERS_KEY });
          Swal.fire({
            icon: "success",
            title: "Updated Successfully!",
            text: "Banner has been updated successfully.",
            timer: 2000,
            showConfirmButton: false,
          });
        },
        onError: (err: any) => {
          const errorMessage =
            err?.response?.data?.message ||
            err?.data?.message ||
            err?.message ||
            "Failed to update banner";
          Swal.fire({
            icon: "error",
            title: "Update Failed",
            text: errorMessage,
            confirmButtonColor: "#2563eb",
          });
        },
      });
    };

// DELETE
export const useDeleteBannerMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: bannerService.deleteBanner,
     onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: BANNERS_KEY });
          Swal.fire({
            icon: "success",
            title: "Deleted!",
            text: "Banner deleted successfully!",
            timer: 2000,
            showConfirmButton: false,
          });
        },
        onError: (err: any) => {
          const errorMessage =
            err?.response?.data?.message ||
            err?.data?.message ||
            err?.message ||
            "Failed to delete banner";
          Swal.fire({
            icon: "error",
            title: "Delete Failed",
            text: errorMessage,
            confirmButtonColor: "#2563eb",
          });
        },
      });
    };

//Image Delete
export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["banners"] });

      // IMPORTANT: also refetch immediately
      queryClient.refetchQueries({ queryKey: ["banners"] });
    },
  });
};