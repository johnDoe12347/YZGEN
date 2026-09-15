import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { loanCalculatorRuleService } from "../services/loanCalculatorRule.service";
import Swal from "sweetalert2";

const LOAN_CALCULATOR_RULE_KEY = ["LoanCalculatorRule"];
const RULE_TYPE = ['ruletypes'];

  export const useGetLoanCalculatorRule = (page: number = 1, q: string = "") => {
    return useQuery({
      queryKey: ["LoanCalculatorRule", page, q],
      queryFn: async () => {
        const response = await loanCalculatorRuleService.getLoanCalculatorRule(page, q);
        return response.data;
      },
    });
  };

export const getAllLoanCalculatorRule = () => {
  return useQuery({
    queryKey: LOAN_CALCULATOR_RULE_KEY,
    queryFn: loanCalculatorRuleService.getAllLoanCalculatorRule,
  });
};

export const getLoanCalculatorRuleTypeMutale = () => {
  return useQuery({
    queryKey: RULE_TYPE,
    queryFn: loanCalculatorRuleService.getLoanCalculatorRuleType,
  });
};

export const createLoanCalculatorRule = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      return await loanCalculatorRuleService.createLoanCalculatorRule(payload);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: LOAN_CALCULATOR_RULE_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "Loan Calculator Rule has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to create Loan Calculator Rule";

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

export const updateLoanCalculatorRule = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, payload }: { id: number; payload:any}) => {
      return await loanCalculatorRuleService.updateLoanCalculatorRule({
        id: id,
        data: payload,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: LOAN_CALCULATOR_RULE_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Loan Calculator Rule has been updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const rawMessage = err?.message || err?.response?.data?.message || err?.data?.message;
      let errorMessage = "Failed to update Loan Calculator Rule";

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
    }
  });
};

export const deleteLoanCalculatorRule = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: loanCalculatorRuleService.deleteLoanCalculatorRule,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: LOAN_CALCULATOR_RULE_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Loan Calculator Rule deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.message || err?.response?.data?.message || err?.data?.message || "Failed to delete Loan Calculator Rule";
      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,    
        confirmButtonColor: "#2563eb",
      });
    },
  });
};