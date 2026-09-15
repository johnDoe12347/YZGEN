import {
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";

import { profileService } from "../services/profile.service";
import Swal from "sweetalert2";

export const useProfileQuery = () =>
  useQuery({
    queryKey: ["profile"],
    queryFn: profileService.getProfile,
  });

export const useUpdateProfileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: profileService.updateProfile,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["profile"] });
      Swal.fire({
        icon: "success",
        title: "Updated",
        text: "Profile updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },

    onError: (err: any) => {
      Swal.fire({
        icon: "error",
        title: "Error",
        text:
          err?.response?.data?.message ||
          err?.message ||
          "Update failed.",
      });
    },
  });
};

export const useResetPasswordMutation = () =>
  useMutation({
    mutationFn: profileService.resetPassword,

    onSuccess: () => {
      Swal.fire({
        icon: "success",
        title: "Success",
        text: "Password reset successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },

    onError: (error: any) => {
      Swal.fire({
        icon: "error",
        title: "Error",
        text:
          error?.response?.data?.message ||
          error?.message ||
          "Password reset failed!",
      });
    },
  });

export const useChangePasswordMutation = () =>
  useMutation({
    mutationFn: profileService.changePassword,

    onSuccess: () => {
      Swal.fire({
        icon: "success",
        title: "Success",
        text: "Password changed successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },

    onError: (error: any) => {
      Swal.fire({
        icon: "error",
        title: "Error",
        text:
          error?.response?.data?.message ||
          error?.message ||
          "Password change failed!",
      });
    },
  });