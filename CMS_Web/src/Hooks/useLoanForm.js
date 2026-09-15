// import { useQuery, useMutation } from "@tanstack/react-query";
// import { loanFormApi } from "../api/loanFormApi";

// // Hook to pull all form structures available
// export const useFormSchemas = (lng = "en") => {
//   return useQuery({
//     queryKey: ["formSchemas", lng],
//     queryFn: () => loanFormApi.getFormSchemas(lng),
//     staleTime: 1000 * 60 * 5,
//   });
// };

// // Hook to dynamically parse structural elements for individual forms
// export const useFormFields = (schemaId, lng = "en") => {
//   return useQuery({
//     queryKey: ["formFields", schemaId, lng],
//     queryFn: () => loanFormApi.getFormFields(schemaId, lng),
//     enabled: !!schemaId,
//     staleTime: 1000 * 60 * 5,
//   });
// };

// // Mutation tracking network submissions securely
// export const useSubmitForm = () => {
//   return useMutation({
//     // Receives the exact payload format passed by component: .mutate({ schemaId, formData })
//     mutationFn: ({ schemaId, formData }) =>
//       loanFormApi.submitForm({ schemaId, formData }),

//     onSuccess: (data) => {
//       console.log("Form submission response payload:", data);
//     },
//     onError: (error) => {
//       console.error("Network error occurred during submission:", error);
//     },
//   });
// };

import { useQuery, useMutation } from "@tanstack/react-query";
import { loanFormApi } from "../api/loanFormApi";

// Hook to pull all form structures available
export const useFormSchemas = (lng = "en") => {
  return useQuery({
    queryKey: ["formSchemas", lng],
    queryFn: () => loanFormApi.getFormSchemas(lng),
    staleTime: 1000 * 60 * 5,
  });
};

// Hook to dynamically parse structural elements for individual forms
export const useFormFields = (schemaId, lng = "en") => {
  return useQuery({
    queryKey: ["formFields", schemaId, lng],
    queryFn: () => loanFormApi.getFormFields(schemaId, lng),
    enabled: !!schemaId,
    staleTime: 1000 * 60 * 5,
  });
};

// Mutation tracking network submissions securely
// Hooks/useLoanForm.js

export const useSubmitForm = () => {
  return useMutation({
    mutationFn: async ({ schemaId, formData }) => {
      // 1. Separate actual binary File objects from standard JSON payload properties
      const cleanDynamicData = { ...formData.dynamic_data };
      const filesToUpload = [];

      Object.keys(cleanDynamicData).forEach((key) => {
        if (cleanDynamicData[key] instanceof File) {
          filesToUpload.push({
            field_key: key,
            file: cleanDynamicData[key],
          });
          // Replace binary with filename string so it doesn't break JSON conversion
          cleanDynamicData[key] = cleanDynamicData[key].name;
        }
      });

      const primaryPayload = {
        ...formData,
        dynamic_data: cleanDynamicData,
      };

      // 2. Submit primary form details
      const formResponse = await loanFormApi.submitForm({
        schemaId,
        formData: primaryPayload,
      });

      // Extract generated form submission ID safely
      const formSubmissionId = formResponse?.data?.id || formResponse?.id;

      if (!formSubmissionId) {
        throw new Error(
          "Could not resolve a valid formSubmissionId from API response.",
        );
      }

      // 3. If files exist, upload them sequentially using form-data payloads
      if (filesToUpload.length > 0) {
        for (const item of filesToUpload) {
          const attachmentData = new FormData();
          attachmentData.append("form_submission_id", Number(formSubmissionId));
          attachmentData.append("field_key", item.field_key);
          attachmentData.append("file_path", item.file);

          // Execute attachment endpoint upload
          await loanFormApi.uploadAttachment(attachmentData);
        }
      }
      return formResponse;
    },
    onSuccess: (data) => {
      console.log("Form submission and all attachments completed:", data);
    },
    onError: (error) => {
      console.error("Network error occurred during submission:", error);
    },
  });
};
