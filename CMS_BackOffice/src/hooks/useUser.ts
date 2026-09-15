import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { userService } from "../services/user.service";
import Swal from "sweetalert2";

  export const useGetUsersQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["users", page, q],
          queryFn: async () => {
            const response = await userService.getAll(page, q);
            return response.data;
          },
        });
      };

export const useGetAllUsersQuery = () =>
  useQuery({
    queryKey: ["users"],
    queryFn: userService.getAllUser,
  });

export const useCreateUserMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: userService.create,

    onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: ["users"] });
   
         Swal.fire(
           "Created",
           "User created successfully",
           "success"
         );
       },
   
       onError: (err: any) => {
         Swal.fire(
           "Error",
           err?.response?.data?.message || "Create failed",
           "error"
         );
       },
     });
   };

export const useUpdateUserMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: userService.update,

   onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: ["users"] });
   
         Swal.fire(
           "Updated",
           "User updated successfully",
           "success"
         );
       },
   
       onError: (err: any) => {
         Swal.fire(
           "Error",
           err?.response?.data?.message || "Update failed",
           "error"
         );
       },
     });
   };

export const useDeleteUserMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: userService.delete,

     onSuccess: () => {
          queryClient.invalidateQueries({ queryKey:  ["users"] });
    
          Swal.fire(
            "Deleted",
            "User deleted successfully",
            "success"
          );
        },
    
        onError: (err: any) => {
          Swal.fire(
            "Error",
            err?.response?.data?.message || "Delete failed",
            "error"
          );
        },
      });
    };

export const useResetPasswordMutation = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: userService.resetPassword,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["users"] });
      Swal.fire(
        "Updated",
        "Password has been reset successfully",
        "success"
      );
    },
    onError: (err: any) => {
      Swal.fire(
        "Error",
        err?.response?.data?.message || "Password reset failed",
        "error"
      );
    },
  });
};