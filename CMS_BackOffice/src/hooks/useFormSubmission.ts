import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { formSubmissionService } from "../services/formsubmission.service";

export const useGetFormSubmissionsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["form-submissions", page, q],
    queryFn: async () => {
      const response = await formSubmissionService.getAll(page, q);
      return response.data;
    },
  });
};

// GET: Single detail view (enabled only when we have an ID)
export const useGetFormSubmissionDetailQuery = (id: number) => {
  return useQuery({
    queryKey: ["form-submissions", "detail", id],
    queryFn: () => formSubmissionService.getById(id),
    enabled: !!id,
  });
};

// EDIT: Update mutation matching your signature
export const useUpdateFormSubmissionMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: any }) =>
      formSubmissionService.update(id, data),

    onSuccess: () => {
      // Invalidates both list and detail queries matching "form-submissions"
      queryClient.invalidateQueries({
        queryKey: ["form-submissions"],
      });
    },
  });
};