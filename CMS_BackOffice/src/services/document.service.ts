import api from "./api";

export const documentService = {
  
  getDocuments: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/document?page=${page}${qs}`);
  },

  getAllDocuments: async () => {const res = await api("/document?q=all");return res.data?.data ?? res.data;},

  createDocument: async (formData: FormData) => {const res = await api("/document", "POST", formData);return res.data;},

  updateDocument: async (id: number, formData: FormData) => {const res = await api(`/document/${id}`, "POST", formData);return res.data;},

  deleteDocument: async (id: number) => {const res = await api(`/document/${id}`, "DELETE");return res.data;},

  getDocumentStatus: async () => { const res = await api("/lookup/document-status"); return res.data?.data ?? res.data;},
};