import api from "./api";

export const loanCalculatorRuleService = {
  getLoanCalculatorRule: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/loan-calculator-rule?page=${page}${qs}`);
  },
  getAllLoanCalculatorRule: async () => {const res = await api("/loan-calculator-rule?q=all");return res.data?.data ?? res.data;},
  createLoanCalculatorRule: async (data: any) => {const res = await api("/loan-calculator-rule", "POST", data);return res.data;},
  updateLoanCalculatorRule: ({ id, data }: { id: number; data: any }) =>api(`/loan-calculator-rule/${id}`, "PUT", data),
  deleteLoanCalculatorRule: async (id: number) => {const res = await api(`/loan-calculator-rule/${id}`, "DELETE");return res.data;},
  getLoanCalculatorRuleType: async () => { const res = await api("/lookup/loan-calculator-rule-type"); return res.data?.data ?? res.data;},
};