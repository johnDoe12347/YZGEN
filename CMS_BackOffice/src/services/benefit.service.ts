import api from "./api";

export const benefitService = {
  getBenefit: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/benefit?page=${page}${qs}`);
  },
  getAllBenefit: async () => {const res = await api("/benefit?q=all");return res.data?.data ?? res.data;},
  updateBenefit: async (id: number, data: FormData) => {
  const res = await api(`/benefit/${id}`, "POST", data); 
  return res.data;
  },
  deleteBenefit: async (id: number) => {const res = await api(`/benefit/${id}`, "DELETE");return res.data;},
  createBenefit: async (data: any) => {const res = await api("/benefit", "POST", data);return res.data;},
};