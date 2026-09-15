// src/hooks/useFormField.ts
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { formFieldService } from "../services/formfield.service";

// GET: Paginated list view (with optional schema filtration)
export const useGetFormFieldsQuery = (page: number = 1, formSchemaId?: number) => {
  return useQuery({
    queryKey: ["form-fields", page, formSchemaId],
    queryFn: async () => {
      const response = await formFieldService.getAll(page, formSchemaId);
      return response.data;
    },
  });
};

// GET: Single detail view (enabled only when an explicit ID exists)
export const useGetFormFieldDetailQuery = (id: number) => {
  return useQuery({
    queryKey: ["form-fields", "detail", id],
    queryFn: () => formFieldService.getById(id),
    enabled: !!id,
  });
};

// POST: Creation mutation matching your architecture signature
export const useCreateFormFieldMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: any) => formFieldService.create(data),
    onSuccess: () => {
      // Invalidates lists, tracking metrics, and details matching "form-fields"
      queryClient.invalidateQueries({
        queryKey: ["form-fields"],
      });
    },
  });
};

// EDIT: Update mutation matching your custom signature syntax ({ id, data })
export const useUpdateFormFieldMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: any }) =>
      formFieldService.update({ id, data }),
    onSuccess: () => {
      // Smoothly cascades cache clear down to all related field lists
      queryClient.invalidateQueries({
        queryKey: ["form-fields"],
      });
    },
  });
};

// DELETE: Destruction operational execution mutation
export const useDeleteFormFieldMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: number) => formFieldService.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["form-fields"],
      });
    },
  });
};