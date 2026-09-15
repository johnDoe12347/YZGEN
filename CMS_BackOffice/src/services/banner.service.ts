import api from "./api";

export const bannerService = {
  getBanner: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/banner?page=${page}${qs}`);
  },
  getAllBanner: async () => {const res = await api("/banner?q=all");return res.data?.data ?? res.data;},
  createBanner: async (data: any) => {const res = await api("/banner", "POST", data);return res.data;},
  updateBanner: async ({id,data,}: {id: number;data: any;}) => {data.append("_method", "PUT");const res = await api(`/banner/${id}`, "POST", data);return res.data;},
  deleteBanner: async (id: number) => {const res = await api(`/banner/${id}`, "DELETE");return res.data;},
};