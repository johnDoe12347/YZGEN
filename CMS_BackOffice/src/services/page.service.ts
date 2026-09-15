import api from "./api";

export const pageService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/page?page=${page}${qs}`);
  },
  getAllPage: async () => {const res = await api("/page?q=all");return res.data?.data ?? res.data;},
  createPage: async (data: any) => {const res = await api("/page", "POST", data);return res.data;},
  updatePage: async ({id,data}: {id: number;data: any;}) => {data.append("_method", "PUT");const res = await api(`/page/${id}`, "POST", data);return res.data;},
  deletePage: async (id: number) => {const res = await api(`/page/${id}`, "DELETE");return res.data;},
};