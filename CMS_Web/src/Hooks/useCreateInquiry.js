import { useMutation } from "@tanstack/react-query";
import { inquiryApi } from "../api/contactFormApi";

export const useCreateInquiry = (options = {}) => {
  return useMutation({
    mutationFn: (inquiryData) => inquiryApi.createInquiry(inquiryData),
    onSuccess: (data) => {
      console.log("Inquiry submitted successfully:", data);
      if (options.onSuccess) options.onSuccess(data);
    },
    onError: (error) => {
      console.error("Error submitting inquiry:", error);
      if (options.onError) options.onError(error);
    },
  });
};