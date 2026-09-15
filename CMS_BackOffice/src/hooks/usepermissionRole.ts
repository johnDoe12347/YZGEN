import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { permissionRoleService } from "../services/permissionRole.service";
import Swal from "sweetalert2";

const PERMISSION_ROLE_KEY = ["PermissionRoles"];

export const useGetPermissionRolesQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["PermissionRoles", page, q],
    queryFn: async () => {
      const response = await permissionRoleService.getpermissionRole(page, q);
      return response.data;
    },
  });
};

export const useGetAllPermissionRolesQuery = () => {
  return useQuery({
    queryKey: PERMISSION_ROLE_KEY,
    queryFn: async () => {
      try {
        const res = await permissionRoleService.getAllPermissionRole();
        if (Array.isArray(res)) return res;
        if (res && Array.isArray((res as any).data)) return (res as any).data;
      } catch (e) {
      }

      // Fallback: fetch pages until last_page
      const firstPage = await permissionRoleService.getpermissionRole(1);
      const firstItems = firstPage?.data?.data || firstPage?.data || [];
      const lastPage = firstPage?.last_page || 1;
      const allItems: any[] = Array.isArray(firstItems) ? [...firstItems] : [];

      for (let p = 2; p <= lastPage; p++) {
        try {
          const res = await permissionRoleService.getpermissionRole(p);
          const items = res?.data?.data || res?.data || [];
          if (Array.isArray(items)) allItems.push(...items);
        } catch (err) {
          // stop on error
          break;
        }
      }

      return allItems;
    },
  });
};

export const useCreatePermissionRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await permissionRoleService.createPermissionRole(formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PERMISSION_ROLE_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New Permission Role has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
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

export const useUpdatePermissionRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...payload }: { id: number; [key: string]: any }) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await permissionRoleService.updatePermissionRole({
        id: id,
        data: formData,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PERMISSION_ROLE_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Permission Role has been updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to update Permission Role";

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

export const useDeletePermissionRoleMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: permissionRoleService.deletePermissionRole,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: PERMISSION_ROLE_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Permission Role deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.message || err?.response?.data?.message || err?.data?.message || "Failed to delete Permission Role";
      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,    
        confirmButtonColor: "#2563eb",
      });
    },
  });
};