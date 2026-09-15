import api from "./api";

export const permissionService = {
  getAll: (page: number = 1) =>api(`/permission?page=${page}`),
  getAllPermisson: async () => {const res = await api("/permission?q=all");return res.data || [];},
  create: async (data: any) => {const res = await api("/permission","POST",data);return res.data;},
  update: async ({id,data, }: {id: number;data: any;}) => {const res = await api(`/permission/${id}`,"PUT",data);return res.data;},
  delete: async (id: number) => {const res = await api(`/permission/${id}`,"DELETE");return res.data;},
};