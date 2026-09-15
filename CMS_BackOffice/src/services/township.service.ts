import api from "./api";

export const townshipService ={
    getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/township?page=${page}${qs}`);
  },
    getAllTownship: async () => {const res = await api("/township?q=all");return res.data || [];},
    create: (data: any) => api("/township", "POST", data),
    update: ({ id ,data}: {id: number;data:any}) => api(`/township/${id}`, "PUT", data),
    delete: (id: number) => api (`/township/${id}`, "DELETE"),
}