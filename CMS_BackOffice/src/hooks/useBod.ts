import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { bodService } from "../services/bod.service";
import { fileService } from "../services/file.service";
import Swal from "sweetalert2";

const BOD_KEY = ["bods"];

export const useGetBodsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: [...BOD_KEY, page, q],
    queryFn: async () => {
      const response = await bodService.getbods(page, q);
      return response.data;
    },
  });
};

export const useGetAllBodsQuery = () => {
  return useQuery({
    queryKey: BOD_KEY,
    queryFn: bodService.getAllbods,
  });
};

export const useCreateBodMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (formData: FormData) =>
      bodService.createbod(formData),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BOD_KEY });

      Swal.fire("Success", "Bod created successfully", "success");
    },

  });
};

export const useUpdateBodMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, formData }: { id: number; formData: FormData }) =>
      bodService.updatebod(id, formData),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BOD_KEY });

      Swal.fire("Success", "Bod updated successfully", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Update failed", "error");
    },
  });
};

export const useDeleteBodMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: bodService.deletebod,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BOD_KEY });

      Swal.fire("Deleted", "Bod removed", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Delete failed", "error");
    },
  });
};

//Image Delete
export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["bods"] });

      queryClient.refetchQueries({ queryKey: ["bods"] });
    },
  });
};