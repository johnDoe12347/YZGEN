import api from "./api";

export const formsubmissionattachmentService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/formsubmissionattachment?page=${page}${qs}`);
  },
  getAllFormSubmissionAttachment: async () => {const res = await api("/formsubmissionattachment?q=all");return res.data || [];},
  updateFormSubmissionAttachment: ({id,data,}: {id: number;data: any;}) =>api(`/formsubmissionattachment/${id}`, "PUT", data),
  deleteFormSubmissionAttachment: (id: number) =>api(`/formsubmissionattachment/${id}`, "DELETE"),
};