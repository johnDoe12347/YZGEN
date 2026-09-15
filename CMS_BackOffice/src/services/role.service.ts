import api from "./api";

export const roleService = {
  getRole: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/role?page=${page}${qs}`);
  },
  getAllRole: async () => {const res = await api("/role?q=all");return res.data?.data ?? res.data;},
  createRole: async (data: any) => {const res = await api("/role", "POST", data);return res.data;},
  updateRole: async ({id,data,}: {id: number;data: any;}) => {data.append("_method", "PUT");const res = await api(`/role/${id}`, "POST", data);return res.data;},
  deleteRole: async (id: number) => {const res = await api(`/role/${id}`, "DELETE");return res.data;},
};