import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { jobApplicantService } from "../services/jobapplicant.service";

  export const useGetJobApplicantsQuery = (page: number = 1, q: string = "") => {
    return useQuery({
      queryKey: ["job-applicants", page, q],
      queryFn: async () => {
        const response = await jobApplicantService.getAll(page, q);
        return response.data;
      },
    });
  };

export const useUpdateJobApplicantMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: number;
      data: any;
    }) => jobApplicantService.update(id, data),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["job-applicants"],
      });
    },
  });
};

export const useDeleteJobApplicantMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: number) =>
      jobApplicantService.delete(id),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["job-applicants"],
      });
    },
  });
};