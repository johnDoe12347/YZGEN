import api from "./api";

export const menuService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/menu?page=${page}${qs}`);
  },
  getAllMenu: async () => {const res = await api("/menu?q=all");return res.data || [];},
  create: (data: any) => api("/menu", "POST", data),
  update: ({ id, data }: { id: number; data: any }) =>api(`/menu/${id}`, "POST", data),
  delete: (id: number) => api(`/menu/${id}`, "DELETE"),
  getMenuForPermissionRole : async () => {const res = await api("/menu?p=all");return res.data?.data ?? res.data;},
};