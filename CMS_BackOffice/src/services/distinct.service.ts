import api from "./api";

export const distinctService ={
    getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/distinct?page=${page}${qs}`);
  },
    getAllDistinct: async () => {const res = await api("/distinct?q=all");return res.data || [];},
    create: (data: any) => api("/distinct", "POST", data),
    update: ({ id ,data}: {id: number;data:any}) => api(`/distinct/${id}`, "PUT", data),
    delete: (id: number) => api (`/distinct/${id}`, "DELETE"),
}