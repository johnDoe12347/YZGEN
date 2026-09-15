import api from "./api";

export const menuItemService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/menu-item?page=${page}${qs}`);
  },
  getAllMenuItem: async () => {const res = await api("/menu-item?q=all");return res.data || [];},
  create: (data: any) =>api("/menu-item", "POST", data),
  update: (id: number, data: FormData) =>
    api(`/menu-item/${id}`, "POST", data), // 🔥 IMPORTANT (NOT PUT)
  delete: (id: number) =>api(`/menu-item/${id}`, "DELETE"),
};