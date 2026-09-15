import {
  useQuery,
  useMutation,
  useQueryClient,
} from "@tanstack/react-query";
import { formSchemaService } from "../services/formschema.service";

export const useGetFormSchemasQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["form-schemas", page, q],
    queryFn: async () => {
      const response = await formSchemaService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllFormSchemasQuery =
  () => {
    return useQuery({
    queryKey: ["form-schemas"],
      queryFn:
        formSchemaService.getAllFormSchema,
    });
  };

export const useCreateFormSchemaMutation =
  () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: (data: any) =>
        formSchemaService.create(data),

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["form-schemas"],
        });
      },
    });
  };

export const useUpdateFormSchemaMutation =
  () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: ({
        id,
        data,
      }: {
        id: number;
        data: any;
      }) =>
        formSchemaService.update(id, data),

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["form-schemas"],
        });
      },
    });
  };

export const useDeleteFormSchemaMutation =
  () => {
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: (id: number) =>
        formSchemaService.delete(id),

      onSuccess: () => {
        queryClient.invalidateQueries({
          queryKey: ["form-schemas"],
        });
      },
    });
  };