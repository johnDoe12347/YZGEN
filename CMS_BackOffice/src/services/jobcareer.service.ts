import api from "./api";

export const jobCareerService = {
  getJobCareer: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/jobcareer?page=${page}${qs}`);
  },
  getAllJobCareer: async () => { const res = await api("/jobcareer?q=all"); return res.data?.data ?? res.data; },
  createJobCareer: async (data: any) => { const res = await api("/jobcareer", "POST", data); return res.data; },
  
  updateJobCareer: async ({ id, data }: { id: number; data: FormData; }) => {
    data.append("_method", "PUT");
    const res = await api(`/jobcareer/${id}`, "POST", data);
    return res; 
  },

  deleteJobCareer: async (id: number) => { const res = await api(`/jobcareer/${id}`, "DELETE"); return res.data; },
  getJobPosition: async () => { const res = await api("/lookup/job-career-position"); return res.data?.data ?? res.data; },
  getJobStatus: async () => { const res = await api("/lookup/job-career-status"); return res.data?.data ?? res.data; },
  getJobTypes: async () => { const res = await api("/lookup/job-career-job-type"); return res.data?.data ?? res.data; },
};