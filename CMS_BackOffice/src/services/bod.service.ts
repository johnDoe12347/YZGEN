import api from "./api";

export const bodService = {

  getbods: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/bod?page=${page}${qs}`);
  },

  getAllbods: async () => {const res = await api("/bod?q=all");return res.data?.data ?? res.data;},

  createbod: async (formData: FormData) => {const res = await api("/bod", "POST", formData);return res.data;},

  updatebod: async (id: number, formData: FormData) => {const res = await api(`/bod/${id}`, "POST", formData);return res.data;},

  deletebod: async (id: number) => {const res = await api(`/bod/${id}`, "DELETE");return res.data;},
};