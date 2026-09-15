import api from "./api";

export const branchService = {
  getBranch: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/branch?page=${page}${qs}`);
  },
  getAllBranch: async () => {const res = await api("/branch?q=all");return res.data?.data ?? res.data;},
  getOnlyBranchType: async () => {const res = await api("/branch?t=all");return res.data?.data ?? res.data;},
  createBranch: async (data: any) => {const res = await api("/branch", "POST", data);return res.data;},
  updateBranch: async ({id,data,}: {id: number;data: any;}) => {data.append("_method", "PUT");const res = await api(`/branch/${id}`, "POST", data);return res.data;},
  deleteBranch: async (id: number) => {const res = await api(`/branch/${id}`, "DELETE");return res.data;},
  getBranchType: async () => {const res = await api("/lookup/branch-type");return res.data?.data ?? res.data;},
  getBranchStatus: async () => {const res = await api("/lookup/branch-status");return res.data?.data ?? res.data;},
};