import api from "./api";

export const formsubmissionstatuslogService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/form-submission-status-log?page=${page}${qs}`);
  },
  getAllFormSubmissionStatusLog: async () => {const res = await api("/formsubmissionstatuslog?q=all");return res.data || [];},//   deleteInquiry: (id: number) =>api(`/inquiry/${id}`, "DELETE"),
};