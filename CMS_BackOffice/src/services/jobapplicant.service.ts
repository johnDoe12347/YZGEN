import api from "./api";

export const jobApplicantService = {
  getAll: (page: number = 1, q: string = "") => {
    const qs = q ? `&q=${encodeURIComponent(q)}` : "";
    return api(`/job-applicant?page=${page}${qs}`);
  },
  update: (id: number, data: any) =>api(`/job-applicant/${id}`, "PUT", data),
  delete: (id: number) =>api(`/job-applicant/${id}`, "DELETE"),
};