import { apiClient } from "./apiClient";

export const inquiryApi = {
  createInquiry: async (inquiryData) => {
    // Inject the default status required by the backend documentation
    const payload = {
      ...inquiryData,
      status: "new",
    };
    const response = await apiClient.post("/inquiry", payload);
    return response.data;
  },
};
