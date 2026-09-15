// src/hooks/useDepartments.ts
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { departmentService } from "../services/department.service";
import Swal from "sweetalert2";

// Cache tags grouping
const DEPARTMENTS_KEY = ["departments"];

export const useGetDepartmentsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["departments", page, q],
    queryFn: async () => {
      const response = await departmentService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllDepartmentsQuery = () => {
  return useQuery({
    queryKey: DEPARTMENTS_KEY,
    queryFn: departmentService.getAllDepartment,
  });
};

export const useCreateDepartmentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: departmentService.create,
     onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: DEPARTMENTS_KEY });
          Swal.fire("Created", "Department created successfully", "success");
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

export const useUpdateDepartmentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: departmentService.update,
     onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: DEPARTMENTS_KEY });
          Swal.fire("Updated", "Department updated successfully", "success");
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

export const useDeleteDepartmentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: departmentService.delete,
   onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: DEPARTMENTS_KEY });
         Swal.fire("Deleted", "Department deleted", "success");
       },
   
       onError: (err: any) => {
         Swal.fire("Error", err?.response?.data?.message || err?.message || "Delete failed", "error");
       },
     });
   };
