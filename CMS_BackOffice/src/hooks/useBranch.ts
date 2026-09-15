import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { branchService } from "../services/branch.service";
import Swal from "sweetalert2";

const BRANCHES_KEY = ["branches"];
const BRANCH_TYPES_KEY = ["branch-types"];   
const BRANCH_STATUS_KEY = ["branch-statuses"];
const BRANCH_ONLY_TYPES_KEY = ["branch-only-types"]; 

export const useGetBranchesQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["branches", page, q],
    queryFn: async () => {
      const response = await branchService.getBranch(page, q);
      return response.data;
    },
  });
};

export const useGetAllBranchesQuery = () => {
  return useQuery({
    queryKey: BRANCHES_KEY,
    queryFn: branchService.getAllBranch,
  });
};

export const useGetBranchType = () => {
  return useQuery({
    queryKey: BRANCH_TYPES_KEY,
    queryFn: branchService.getBranchType,
  });
};

export const useGetOnlyBranchType = () => {
  return useQuery({
    queryKey: BRANCH_ONLY_TYPES_KEY,
    queryFn: branchService.getOnlyBranchType,
  });
};

export const useGetBranchStatus = () => {
  return useQuery({
    queryKey: BRANCH_STATUS_KEY,
    queryFn: branchService.getBranchStatus,
  });
};

export const useCreateBranchMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      const formData = new FormData();
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await branchService.createBranch(formData);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BRANCHES_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New branch/service has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message;
      let errorMessage = "Failed to create branch/service";

      if (rawMessage && typeof rawMessage === "object") {
        errorMessage = Object.entries(rawMessage)
          .map(([_, messages]) => Array.isArray(messages) ? messages.join(", ") : String(messages))
          .join("\n");
      } else if (typeof rawMessage === "string") {
        errorMessage = rawMessage;
      }

      Swal.fire({
        icon: "error",
        title: "Creation Failed",
        html: errorMessage.replace(/\n/g, "<br />"),
        confirmButtonColor: "#2563eb",
      });
    }
  });
};

export const useUpdateBranchMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...payload }: { id: number; [key: string]: any }) => {
      const formData = new FormData();
      
      Object.keys(payload).forEach((key) => {
        if (payload[key] !== null && payload[key] !== undefined) {
          formData.append(key, String(payload[key]));
        }
      });
      return await branchService.updateBranch({
        id: id,
        data: formData,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BRANCHES_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Branch/Service has been updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      
      let errorMessage = "Failed to update branch";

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


export const useDeleteBranchMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: branchService.deleteBranch,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: BRANCHES_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Branch/Service deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.message || err?.response?.data?.message || err?.data?.message || "Failed to delete branch";

      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,    
        confirmButtonColor: "#2563eb",
      });
    },
  });
};