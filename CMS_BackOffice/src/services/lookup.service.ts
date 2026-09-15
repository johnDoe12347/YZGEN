import api from "./api";

export const lookupService = {
  getMenuItemStatus: async () => { const res = await api("/lookup/menu-item-status"); return res.data || []; },
  getPageStatus: async () => { const res = await api("/lookup/page-status"); return res.data || []; },
  getBannerStatus: async () => { const res = await api("/lookup/banner-status"); return res.data || []; },
  getPostStatus: async () => { const res = await api("/lookup/post-status"); return res.data || []; },
  getCommentStatus: async () => { const res = await api("/lookup/comment-status"); return res.data || []; },
  getInquiryStatus: async () => { const res = await api("/lookup/inquire-status"); return res.data || []; },
  getMenuStatus: async () => { const res = await api("/lookup/menu-status"); return res.data || []; },
  getJobApplicantStatus: async () => { const res = await api("/lookup/job-applicant-status"); return res.data || []; },
  getFormSubmissionStatus: async () => { const res = await api("/lookup/form-sibmission-status"); return res.data || []; },
  getFormFieldType: async () => { const res = await api("/lookup/form-field-type"); return res.data || []; },
  getMenuRoute: async () => { const res = await api("/lookup/menu-route"); return res.data || []; },
  getTemplate: async () => { const res = await api("/lookup/templateno"); return res.data || []; },
};