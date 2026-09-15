import {useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { cityService} from "../services/city.service";
import Swal from "sweetalert2";

const  CITY_KEY =["city"];

export const useGetCityQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["city", page, q],
    queryFn: async () => {
      const response = await cityService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllCityQuery = () => {
    return useQuery({
        queryKey: CITY_KEY,
        queryFn: cityService.getAllCity,
    });
};

export const useCreateCityMutation = () => {
    const queryClient = useQueryClient();
    
        return useMutation({
            mutationFn: cityService.create,
           onSuccess: () => {
                 queryClient.invalidateQueries({ queryKey: CITY_KEY });
                 Swal.fire("Created", "City created successfully", "success");
               },
           
               onError: (err: any) => {
                 Swal.fire("Error", err?.response?.data?.message || "Create failed", "error");
               },
             });
           };

export const useUpdateCityMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: cityService.update,
        onSuccess: () => {
             queryClient.invalidateQueries({ queryKey: CITY_KEY });
             Swal.fire("Updated", "City updated successfully", "success");
           },
       
           onError: (err: any) => {
             Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
           },
         });
       };

export const useDeleteCityMutation = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: cityService.delete,
        onSuccess: () => {
              queryClient.invalidateQueries({ queryKey: CITY_KEY });
              Swal.fire("Deleted", "City deleted", "success");
            },
        
            onError: (err: any) => {
              Swal.fire("Error", err?.message || "Delete failed", "error");
            },
          });
        };