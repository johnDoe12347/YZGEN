// src/service/departmentService.ts
import api from "./api";

export const departmentService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/department?page=${page}${qs}`);
  },
  getAllDepartment: async () => {const res = await api("/department?q=all");return res.data || [];},
  create: (data: any) => api("/department", "POST", data),
  update: ({ id, data }: { id: number; data: any }) =>api(`/department/${id}`, "PUT", data),
  delete: (id: number) => api(`/department/${id}`, "DELETE"),
};
