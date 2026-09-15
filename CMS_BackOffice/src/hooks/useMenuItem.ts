import {
  useQuery,
  useMutation,
  useQueryClient,
} from "@tanstack/react-query";

import { menuItemService } from "../services/menuItem.service";
import { fileService } from "../services/file.service";
import Swal from "sweetalert2";


const MENU_ITEM_KEY = ["menu-items"];

    export const useGetMenuItemsQuery = (page: number = 1, q: string = "") => {
      return useQuery({
        queryKey: ["menu-items", page, q],
        queryFn: async () => {
          const response = await menuItemService.getAll(page, q);
          return response.data;
        },
      });
    };

export const useGetAllMenuItemsQuery = () => {
  return useQuery({
    queryKey: MENU_ITEM_KEY,
    queryFn: menuItemService.getAllMenuItem,
  });
};


export const useCreateMenuItemMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: menuItemService.create,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: MENU_ITEM_KEY,
      });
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

export const useUpdateMenuItemMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: FormData }) => {
      data.append("_method", "PUT"); 
      return menuItemService.update(id, data);
    },

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["menu-items"] });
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

export const useDeleteMenuItemMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: menuItemService.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: MENU_ITEM_KEY,
      });
    },
     onError: (err: any) => {
          Swal.fire("Error", err?.message || "Delete failed", "error");
        },
  });
};

export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: MENU_ITEM_KEY });
    },
  });
};