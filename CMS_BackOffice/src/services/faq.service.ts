import api from "./api";

export const faqService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/faq?page=${page}${qs}`);
  },
  getAllFaq: async () => {const res = await api("/faq?q=all");return res.data || [];},
  create: (data: any) => api("/faq", "POST", data),
  update: ({id,data,}: {id: number;data: any;}) =>api(`/faq/${id}`, "PUT", data),
  delete: (id: number) => api(`/faq/${id}`, "DELETE"),
};