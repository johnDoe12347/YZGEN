import api from "./api";

export const commentService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/comment?page=${page}${qs}`);
  },
  getAllComments: async () => {const res = await api("/comment?q=all");return res.data || [];},
  update: ({id,data,}: {id: number;data: any;}) =>api(`/comment/${id}`, "PUT", data),
  delete: (id: number) =>api(`/comment/${id}`, "DELETE"),
};