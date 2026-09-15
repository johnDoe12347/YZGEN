import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { faqService } from "../services/faq.service";
import Swal from "sweetalert2";

const FAQ_KEY = ["faqs"];

export const useGetFaqsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["faqs", page, q],
    queryFn: async () => {
      const response = await faqService.getAll(page, q);
      return response.data;
    },
  });
};

export const useCreateFaqMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (typeof payload[key] === 'object' && payload[key] !== null) {
          Object.keys(payload[key]).forEach(subKey => {
            formData.append(`${key}[${subKey}]`, payload[key][subKey]);
          });
        } else if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await faqService.create(formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: FAQ_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New FAQ has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => handleSwalError(err, "Failed to create FAQ"),
  });
};

export const useUpdateFaqMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: faqService.update,
   onSuccess: () => {
         queryClient.invalidateQueries({ queryKey: FAQ_KEY });
         Swal.fire("Updated", "FAQ updated successfully", "success");
       },
   
       onError: (err: any) => {
         Swal.fire("Error", err?.response?.data?.message || "Update failed", "error");
       },
     });
   };

export const useDeleteFaqMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: faqService.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: FAQ_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "FAQ deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => handleSwalError(err, "Failed to delete FAQ"),
  });
};

const handleSwalError = (err: any, defaultMsg: string) => {
  const rawMessage = err?.message || err?.response?.data?.errors || err?.response?.data?.message || err?.data?.message;
  let errorMessage = defaultMsg;

  if (rawMessage && typeof rawMessage === "object") {
    errorMessage = Object.entries(rawMessage)
      .map(([_, messages]) => (Array.isArray(messages) ? messages.join(", ") : String(messages)))
      .join("\n");
  } else if (typeof rawMessage === "string") {
    errorMessage = rawMessage;
  }

  Swal.fire({
    icon: "error",
    title: "Action Failed",
    html: errorMessage.replace(/\n/g, "<br />"),
    confirmButtonColor: "#2563eb",
  });
};