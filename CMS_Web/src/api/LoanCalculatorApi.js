import { apiClient } from "./apiClient";

export const loanCalculatorApi = {
  getRules: async () => {
    const response = await apiClient.get("/loan-calculator-rule?lng=en");
    return response.data;
  },
};
