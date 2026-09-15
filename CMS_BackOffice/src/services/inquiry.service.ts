import api from "./api";

export const inquiryService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/inquiry?page=${page}${qs}`);
  },
  getAllInquiry: async () => {const res = await api("/inquiry?q=all");return res.data || [];},
  updateInquiry: ({id,data,}: {id: number;data: any;}) =>api(`/inquiry/${id}`, "PUT", data),
  deleteInquiry: (id: number) =>api(`/inquiry/${id}`, "DELETE"),
};