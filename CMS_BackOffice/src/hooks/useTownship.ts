import {useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { townshipService} from "../services/township.service";
import Swal from "sweetalert2";

const  TOWNSHIP_KEY =["township"];

  export const useGetTownshipQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["township", page, q],
          queryFn: async () => {
            const response = await townshipService.getAll(page, q);
            return response.data;
          },
        });
      };

export const useGetAllTownshipQuery = () => {
    return useQuery({
        queryKey: TOWNSHIP_KEY,
        queryFn: townshipService.getAllTownship,
    });
};

export const useCreateTownshipMutation = () => {
    const queryClient = useQueryClient();
    
        return useMutation({
            mutationFn: townshipService.create,
            onSuccess: () => {
                 queryClient.invalidateQueries({ queryKey: TOWNSHIP_KEY });
                 Swal.fire("Created", "Township created successfully", "success");
               },
           
               onError: (err: any) => {
                 Swal.fire("Error", err?.response?.data?.message || "Create failed", "error");
               },
             });
           };

export const useUpdateTownshipMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: townshipService.update,
         onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: TOWNSHIP_KEY });
              Swal.fire("Updated", "Township updated successfully", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
            },
          });
        };

export const useDeleteTownshipMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: townshipService.delete,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: TOWNSHIP_KEY });
              Swal.fire("Deleted", "Township deleted", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.message || "Delete failed", "error");
            },
          });
        };