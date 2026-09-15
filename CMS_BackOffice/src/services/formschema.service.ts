import api from "./api";

export const formSchemaService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/formschema?page=${page}${qs}`);
  },
  getAllFormSchema: async () => {const res = await api("/formschema?q=all");return res.data || [];},
  create: (data: any) =>api("/formschema", "POST", data),
  update: (id: number, data: any) =>api(`/formschema/${id}`, "PUT", data),
  delete: (id: number) =>api(`/formschema/${id}`, "DELETE"),
};