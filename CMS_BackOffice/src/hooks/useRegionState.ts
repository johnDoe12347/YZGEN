import {useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { regionstateService } from "../services/regionstate.service";
import Swal from "sweetalert2";

const REGIONSTATE_KEY = ["regionstate"];
  export const useGetRegionStateQuery = (page: number = 1, q: string = "") => {
        return useQuery({
          queryKey: ["regionstate", page, q],
          queryFn: async () => {
            const response = await regionstateService.getAll(page, q);
            return response.data;
          },
        });
      };

export const useGetAllRegionStateQuery = () => {
    return useQuery({
        queryKey: REGIONSTATE_KEY,
        queryFn: regionstateService.getAllRegionState,
    });
};

export const useCreateRegionStateMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: regionstateService.create,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: REGIONSTATE_KEY });
              Swal.fire("Created", "RegionState created successfully", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.response?.data?.message || "Create failed", "error");
            },
          });
        };

export const useUpdateRegionStateMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: regionstateService.update,
         onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: REGIONSTATE_KEY });
              Swal.fire("Updated", "RegionState updated successfully", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
            },
          });
        };

export const useDeleteRegionStateMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: regionstateService.delete,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: REGIONSTATE_KEY });
              Swal.fire("Deleted", "RegionState deleted", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.message || "Delete failed", "error");
            },
          });
        };