import api from "./api";

export const cityService ={
    getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/city?page=${page}${qs}`);
  },
    getAllCity: async () => {const res = await api("/city?q=all");return res.data || [];},
    create: (data: any) => api("/city", "POST", data),
    update: ({ id ,data}: {id: number;data:any}) => api(`/city/${id}`, "PUT", data),
    delete: (id: number) => api (`/city/${id}`, "DELETE"),
}