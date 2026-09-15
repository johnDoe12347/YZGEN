import api from "./api";

export const postService = {

  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/post?page=${page}${qs}`);
  },
  getAllPost: async () => {const res = await api("/post?q=all");return res.data || [];},
  createPost: async (data: any) => {const res = await api("/post", "POST", data);return res.data;},
  updatePost: async ({ id, data }: { id: number; data: any }) => {data.append("_method", "PUT");const res = await api(`/post/${id}`, "POST", data);return res.data;},
  deletePost: async (id: number) => {const res = await api(`/post/${id}`, "DELETE");return res.data;},
};