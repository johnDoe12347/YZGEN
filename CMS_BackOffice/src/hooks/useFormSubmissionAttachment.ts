import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { formsubmissionattachmentService } from "../services/formsubmissionattachment.service";
import Swal from "sweetalert2";

export const useGetFormSubmissionAttachmentsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["formsubmissionattachment", page, q],
    queryFn: async () => {
      const response = await formsubmissionattachmentService.getAll(page, q);
      return response.data;
    },
  });
};


export const useGetAllFormSubmissionAttachmentsQuery = () => {
  return useQuery({
    queryKey: ["formsubmissionattachment-all"],
    queryFn: () =>
      formsubmissionattachmentService.getAllFormSubmissionAttachment(),
  });
};

export const useUpdateFormSubmissionAttachmentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: number;
      data: FormData;
    }) =>
      formsubmissionattachmentService.updateFormSubmissionAttachment({
        id,
        data,
      }),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["formsubmissionattachment"],
      });
    },
  });
};

export const useDeleteFormSubmissionAttachmentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: formsubmissionattachmentService.deleteFormSubmissionAttachment,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey:  ["formsubmissionattachment"]});
      Swal.fire("Deleted", "FormSubmissionAttachment deleted", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Delete failed", "error");
    },
  });
};