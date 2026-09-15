import api from "./api";

export const permissionRoleService = {
  getpermissionRole: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/permission-role?page=${page}${qs}`);
  },
  getAllPermissionRole: async () => {const res = await api("/permission-role?q=all");return res.data?.data ?? res.data;},
  createPermissionRole: async (data: any) => {const res = await api("/permission-role", "POST", data);return res.data;},
  updatePermissionRole: async ({id,data,}: {id: number;data: any;}) => {data.append("_method", "PUT");const res = await api(`/permission-role/${id}`, "POST", data);return res.data;},
  deletePermissionRole: async (id: number) => {const res = await api(`/permission-role/${id}`, "DELETE");return res.data;},
};