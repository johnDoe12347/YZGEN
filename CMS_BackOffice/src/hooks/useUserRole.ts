import {
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import Swal from "sweetalert2";
import { userRoleService } from "../services/userrole.service";

  export const useGetUserRolesQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["userRoles", page, q],
          queryFn: async () => {
            const response = await userRoleService.getAll(page, q);
            return response.data;
          },
        });
      };

  export const useGetAllUserRolesQuery = () =>
    useQuery({
      queryKey: ["userRoles"],
      queryFn: userRoleService.getAllUserRoles,
    });

  export const useCreateUserRoleMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: userRoleService.create,

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["userRoles"],
        });
      },
      onError: (err: any) => {
            const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
            let errorMessage = "Failed to create Permission Role";
      
            if (rawMessage && typeof rawMessage === "object") {
              errorMessage = Object.entries(rawMessage)
                .map(([_, messages]) => Array.isArray(messages) ? messages.join(", ") : String(messages))
                .join("\n");
            } else if (typeof rawMessage === "string") {
              errorMessage = rawMessage;
            }
      
            Swal.fire({
              icon: "error",
              title: "Creation Failed",
              html: errorMessage.replace(/\n/g, "<br />"),
              confirmButtonColor: "#2563eb",
            });
          }
    });
  };

  export const useUpdateUserRoleMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: userRoleService.update,

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["userRoles"],
        });
      },
    });
  };

  export const useDeleteUserRoleMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: userRoleService.delete,

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["userRoles"],
        });
      },
    });
};