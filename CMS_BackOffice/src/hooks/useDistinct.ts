import {useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { distinctService} from "../services/distinct.service";
import Swal from "sweetalert2";

const DISTINCT_EKY =["distinct"];

export const useGetDistinctQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["distinct", page, q],
    queryFn: async () => {
      const response = await distinctService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllDistinctQuery = () => {
    return useQuery({
        queryKey: DISTINCT_EKY,
        queryFn: distinctService.getAllDistinct,
    });
};

export const useCreateDistinctMutation = () => {
    const queryClient = useQueryClient();
    
        return useMutation({
            mutationFn: distinctService.create,
            onSuccess: () => {
                  queryClient.invalidateQueries({ queryKey: DISTINCT_EKY });
                  Swal.fire("Created", "District created successfully", "success");
                },
            
                onError: (err: any) => {
                  Swal.fire("Error", err?.response?.data?.message || "Create failed", "error");
                },
              });
            };

export const useUpdateDistinctMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: distinctService.update,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: DISTINCT_EKY });
              Swal.fire("Updated", "District updated successfully", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
            },
          });
        };

export const useDeleteDistinctMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: distinctService.delete,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: DISTINCT_EKY });
              Swal.fire("Deleted", "District deleted", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.message || "Delete failed", "error");
            },
          });
        };