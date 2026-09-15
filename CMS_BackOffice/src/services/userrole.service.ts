import api from "./api";

export const userRoleService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/user-role?page=${page}${qs}`);
  },
  getAllUserRoles: async () => {const res = await api("/user-role?q=all");return res.data || [];},
  create: (data: any) =>api("/user-role", "POST", data),
  update: ({id,data,}: {id: number;data: any;}) => api(`/user-role/${id}`, "PUT", data),
  delete: (id: number) =>api(`/user-role/${id}`, "DELETE"),
  getRBAC: (userId: number) => api(`/menu/rbac/user_id/${userId}`, "GET"),
};