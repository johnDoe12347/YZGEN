import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { categoryService } from "../services/category.service";
import Swal from "sweetalert2";

const CATEGORY_KEY = ["categories"];

export const useGetCategoriesQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["categories", page, q],
    queryFn: async () => {
      const response = await categoryService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllCategoriesQuery = () => {
  return useQuery({
    queryKey: CATEGORY_KEY,
    queryFn: categoryService.getAllCategory,
  });
};

export const useCreateCategoryMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: categoryService.create,
    onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: CATEGORY_KEY });
          Swal.fire("Created", "Category created successfully", "success");
        },
    
        onError: (err: any) => {
          Swal.fire("Error", err?.response?.data?.message || "Create failed", "error");
        },
      });
    };
    

export const useUpdateCategoryMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: categoryService.update,
   onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: CATEGORY_KEY });
         Swal.fire("Updated", "Category updated successfully", "success");
       },
   
       onError: (err: any) => {
         Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
       },
     });
   };

export const useDeleteCategoryMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: categoryService.delete,
    onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: CATEGORY_KEY });
         Swal.fire("Deleted", "Category deleted", "success");
       },
   
       onError: (err: any) => {
         Swal.fire("Error", err?.message || "Delete failed", "error");
       },
     });
   };