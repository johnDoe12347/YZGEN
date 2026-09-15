import api from "./api";
interface ResetPasswordPayload {
  id: number;
  email: string;
  password: string;
  confirm_password: string;
}
export const userService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/user?page=${page}${qs}`);
  },
  getAllUser: async () => { const res = await api("/user?q=all");return res.data || [];},
  create: (data: any) => api("/user", "POST", data),
  update: ({id,data,}: { id: number; data: any;}) =>api(`/user/${id}`, "PUT", data),
  delete: (id: number) =>api(`/user/${id}`, "DELETE"),
  resetPassword: async (data: ResetPasswordPayload) => {const res = await api("/reset_password", "POST", data);return res.data;},
};