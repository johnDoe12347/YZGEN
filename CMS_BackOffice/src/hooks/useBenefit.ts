import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { benefitService } from "../services/benefit.service"; // Ensure your relative path to benefitService is correct
import Swal from "sweetalert2";
import { fileService } from "../services/file.service";
const BENEFITS_KEY = ["benefits"];

export const useGetBenefitsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["benefits", page, q],
    queryFn: async () => {
      const response = await benefitService.getBenefit(page, q);
      return response.data;
    },
  });
};

export const useGetBenefitsDropdownQuery = () => {
  return useQuery({
    queryKey: BENEFITS_KEY,
    queryFn: benefitService.getAllBenefit,
  });
};

// 3. CREATE BENEFIT MUTATION
export const useCreateBenefitMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    // Just pass the payload through as-is
    mutationFn: async (formData: FormData) => {
      return await benefitService.createBenefit(formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BENEFITS_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New benefit has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    }
  });
};

// 4. UPDATE BENEFIT MUTATION
export const useUpdateBenefitMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    // Accept the object containing id and the already-prepared formData
    mutationFn: async ({ id, formData }: { id: number; formData: FormData }) => {
      return await benefitService.updateBenefit(id, formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BENEFITS_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Benefit entry has been updated.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to update benefit.";

      if (rawMessage && typeof rawMessage === "object") {
        errorMessage = Object.entries(rawMessage)
          .map(([_, messages]) => Array.isArray(messages) ? messages.join(", ") : String(messages))
          .join("\n");
      } else if (typeof rawMessage === "string") {
        errorMessage = rawMessage;
      }

      Swal.fire({
        icon: "error",
        title: "Update Failed",
        html: errorMessage.replace(/\n/g, "<br />"),
        confirmButtonColor: "#2563eb",
      });
    },
  });
};

// 5. DELETE BENEFIT MUTATION
export const useDeleteBenefitMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: benefitService.deleteBenefit,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BENEFITS_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Benefit deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.message || err?.response?.data?.message || err?.data?.message || "Failed to delete benefit";

      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,    
        confirmButtonColor: "#2563eb",
      });
    },
  });
};

// REMOVE FILE
export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BENEFITS_KEY });
    },
  });
};
