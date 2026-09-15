import {
  useQuery,
  useMutation,
  useQueryClient,
} from "@tanstack/react-query";

import { inquiryService } from "../services/inquiry.service";

  export const useGetInquiriesQuery = (page: number = 1, q: string = "") => {
    return useQuery({
      queryKey: ["inquiries", page, q],
      queryFn: async () => {
        const response = await inquiryService.getAll(page, q);
        return response.data;
      },
    });
  };

export const useGetAllInquiriesQuery = () =>
  useQuery({
    queryKey: ["inquiries"],
    queryFn: inquiryService.getAllInquiry,
  });

export const useUpdateInquiryMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: inquiryService.updateInquiry,
    onSuccess: () => {
      qc.invalidateQueries({
        queryKey: ["inquiries"],
      });
    },
  });
};

export const useDeleteInquiryMutation = () => {
  const qc = useQueryClient();

  return useMutation({
    mutationFn: inquiryService.deleteInquiry,
    onSuccess: () => {
      qc.invalidateQueries({
        queryKey: ["inquiries"],
      });
    },
  });
};