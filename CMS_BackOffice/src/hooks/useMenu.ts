import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import Swal from "sweetalert2";
import { menuService } from "../services/menu.service";
import { fileService } from "../services/file.service";

const MENUS_KEY = ["menus"];
const MENUS_FOR_PERMISSIONROLE_KEY = ["menus"];

const prepareFormData = (data: any) => {
  const formData = new FormData();

  const buildFormData = (obj: any, parentKey?: string) => {
    Object.entries(obj).forEach(([key, value]) => {
      const fieldName = parentKey ? `${parentKey}[${key}]` : key;

      if (value === null || value === undefined) return;

      // If it's a nested object (and not a File), recurse
      if (typeof value === "object" && !(value instanceof File)) {
        buildFormData(value, fieldName);
      } 
      // If it's a boolean, convert to 1 or 0
      else if (typeof value === "boolean") {
        formData.append(fieldName, value ? "1" : "0");
      } 
      // If it's a File, append directly
      else if (value instanceof File) {
        formData.append(fieldName, value);
      } 
      // Otherwise, append the string value
      else if (!(key === "icon_class_name" && typeof value === "string")) {
        formData.append(fieldName, String(value));
      }
    });
  };

  buildFormData(data);
  return formData;
};

    export const useGetMenusQuery = (page: number = 1, q: string = "") => {
      return useQuery({
        queryKey: ["menus", page, q],
        queryFn: async () => {
          const response = await menuService.getAll(page, q);
          return response.data;
        },
      });
    };

// GET ALL
export const useGetAllMenusQuery = () =>
  useQuery({
    queryKey: MENUS_KEY,
    queryFn: menuService.getAllMenu,
  });

// CREATE
export const useCreateMenuMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: any) =>
      menuService.create(prepareFormData(data)),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: MENUS_KEY });
      Swal.fire("Created", "Menu created successfully", "success");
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

// UPDATE
export const useUpdateMenuMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: any) => {
      const formData = prepareFormData(data);
      formData.append("_method", "PUT");

      return menuService.update({ id, data: formData });
    },

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: MENUS_KEY });
      Swal.fire("Updated", "Menu updated successfully", "success");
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

// DELETE
export const useDeleteMenuMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: menuService.delete,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: MENUS_KEY });
      Swal.fire("Deleted", "Menu deleted", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Delete failed", "error");
    },
  });
};

// REMOVE FILE
export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: MENUS_KEY });
    },
  });
};

export const getMenuForPermissionRole = () =>
  useQuery({
    queryKey: MENUS_FOR_PERMISSIONROLE_KEY,
    queryFn: menuService.getMenuForPermissionRole,
  });