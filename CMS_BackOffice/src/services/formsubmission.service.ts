import api from "./api";

export const formSubmissionService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/formsubmission?page=${page}${qs}`);
  },
  getAllFormSubmission: async () => { const res = await api("/formsubmission?q=all");return res.data || [];},
  getById: (id: number) =>api(`/formsubmission/${id}`),
  update: (id: number, data: any) =>api(`/formsubmission/${id}`, "PUT", data),
  delete: (id: number) =>api(`/formsubmission/${id}`, "DELETE"),
};