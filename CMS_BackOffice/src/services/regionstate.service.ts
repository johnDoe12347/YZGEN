import api from "./api";

export const regionstateService ={
    getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/regionstate?page=${page}${qs}`);
  },
    getAllRegionState: async () => {const res = await api("/regionstate?q=all");return res.data || [];},
    create: (data: any) => api("/regionstate", "POST", data),
    update: ({ id ,data}: {id: number;data:any}) => api(`/regionstate/${id}`, "PUT", data),
    delete: (id: number) => api (`/regionstate/${id}`, "DELETE"),
}