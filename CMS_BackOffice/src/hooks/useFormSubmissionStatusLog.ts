import { useQuery } from "@tanstack/react-query";
import { formsubmissionstatuslogService } from "../services/formsubmissionstatuslog.service";

export const useGetFormSubmissionStstusLogQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["formsubmissionattachment", page, q],
    queryFn: async () => {
      const response = await formsubmissionstatuslogService.getAll(page, q);
      return response.data;
    },
  });
};

export const useGetAllFormSubmissionAttachmentsQuery = () => {
  return useQuery({
    queryKey: ["formsubmissionattachment-all"],
    queryFn: () =>
      formsubmissionstatuslogService.getAllFormSubmissionStatusLog(),
  });
};