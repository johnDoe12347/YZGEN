import api from "./api";

export const profileService = {
  getProfile: async () => {const res = await api("/profile");return res.data?.data ?? res.data;},
  updateProfile: async (data: any) => {const res = await api("/profile", "PUT", data);return res.data;},
  resetPassword: async (data: {}) => {const res = await api("/reset_password","POST",data);return res.data;},
  changePassword: async (data: {}) => {const res = await api("/change_password","POST",data);return res.data;},
};