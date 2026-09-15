import { useQuery } from "@tanstack/react-query";
import { loanCalculatorApi } from "../api/loanCalculatorApi";

export const useLoanCalculator = () => {
  return useQuery({
    queryKey: ["loanCalculatorRules"],
    queryFn: () => loanCalculatorApi.getRules(),
    select: (response) => {
      if (response?.success && Array.isArray(response?.data)) {
        return response.data;
      }
      return [];
    },
    staleTime: 5 * 60 * 1000, // 5 minutes cache
  });
};
