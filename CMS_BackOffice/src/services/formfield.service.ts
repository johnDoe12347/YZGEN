// src/service/formfield.service.ts
import api from "./api";

export const formFieldService = {
  getAll: (page: number = 1, formSchemaId?: number) => {
    const params = new URLSearchParams({ page: page.toString() });
    if (formSchemaId) {
      params.append("form_schema_id", formSchemaId.toString());
    }
    return api(`/formfield?${params.toString()}`);
  },

  getById: (id: number) => api(`/formfield/${id}`),
  create: (data: any) => api("/formfield", "POST", data),
  update: ({ id, data }: { id: number; data: any }) => api(`/formfield/${id}`, "PUT", data),
  delete: (id: number) => api(`/formfield/${id}`, "DELETE"),
};