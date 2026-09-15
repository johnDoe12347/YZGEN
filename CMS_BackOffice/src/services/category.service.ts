import api from "./api";

export const categoryService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/category?page=${page}${qs}`);
  },
  getAllCategory: () => api("/category?q=all"),
  create: (data: any) =>api("/category", "POST", data),
  update: ({id,data,}: {id: number;data: any;}) =>api(`/category/${id}`, "PUT", data),
  delete: (id: number) =>api(`/category/${id}`, "DELETE"),
};