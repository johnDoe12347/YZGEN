import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { roleService } from "../services/role.service";
import Swal from "sweetalert2";

const ROLES_KEY = ["roles"];

  export const useGetRolesQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["roles", page, q],
          queryFn: async () => {
            const response = await roleService.getRole(page, q);
            return response.data;
          },
        });
      };

export const useGetAllRolesQuery = () => {
  return useQuery({
    queryKey: ROLES_KEY,
    queryFn: roleService.getAllRole,
  });
};

export const useCreateRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await roleService.createRole(formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ROLES_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New role has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to create role";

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

export const useUpdateRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...payload }: { id: number; [key: string]: any }) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await roleService.updateRole({
        id: id,
        data: formData,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ROLES_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Role has been updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to update role";

      if (rawMessage && typeof rawMessage === "object") {
        errorMessage = Object.entries(rawMessage)
          .map(([_, messages]) => Array.isArray(messages) ? messages.join(", ") : String(messages))
          .join("\n");
      } else if (typeof rawMessage === "string") {
        errorMessage = rawMessage;
      }

      Swal.fire({
        icon: "error",
        title: "Update Failed",
        html: errorMessage.replace(/\n/g, "<br />"),
        confirmButtonColor: "#2563eb",
      });
    }
  });
};

export const useDeleteRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: roleService.deleteRole,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ROLES_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Role deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.message || err?.response?.data?.message || err?.data?.message || "Failed to delete role";
      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,    
        confirmButtonColor: "#2563eb",
      });
    },
  });
};