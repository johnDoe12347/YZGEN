import { create } from "zustand";

const SHEET_URL = import.meta.env.VITE_SHEET_URL_CONTACT_EN;
const MM_SHEET_URL = import.meta.env.VITE_SHEET_URL_CONTACT_MM;
export const useContactUsData = create((set) => ({
  contactUsRawData: [],
  bannerItem: null,
  contactDetailMiniTitle: null,
  contactDetailMainTitle: null,
  contactDetailPhoneNumber: null,
  contactDetailMail: null,
  contactDetailMainBranch: null,
  contactDetailAddress: null,
  hours: null,
  mail: null,
  question: null,
  getInTouchTitle: null,
  isLoading: false,
  error: null,

  actions: {
    fetchContactUsData: async (language) => {
      set({ isLoading: true, error: null });
      const url = language === "mm" ? MM_SHEET_URL : SHEET_URL;
      try {
        const res = await fetch(url);
        if (!res.ok) throw new Error("Failed to pull contact us data");

        // Fixed: Added critical missing await keyword here
        const resData = await res.json();

        const bannerItem = resData.find((item) => item.Section === "banner");

        // contact details parsing
        const contactDetailData = resData.filter(
          (item) => item.Section === "contactDetails",
        );
        const contactDetailMiniTitle = contactDetailData.find(
          (item) => item.Type === "miniTitle",
        );
        const contactDetailMainTitle = contactDetailData.find(
          (item) => item.Type === "mainTitle",
        );
        const contactDetailPhoneNumber = contactDetailData.find(
          (item) => item.Type === "phoneNumber",
        );
        const contactDetailMail = contactDetailData.find(
          (item) => item.Type === "mail",
        );
        const contactDetailMainBranch = contactDetailData.find(
          (item) => item.Type === "mainBranch",
        );
        const contactDetailAddress = contactDetailData.find(
          (item) => item.Type === "address",
        );

        // Contact Form processing
        const contactFormData = resData.filter(
          (item) => item.Section === "contactForm",
        );
        const hours = contactFormData.find((item) => item.Type === "hours");
        const mail = contactFormData.find((item) => item.Type === "mail");
        const question = contactFormData.find(
          (item) => item.Type === "question",
        );

        // Find main title inside form section context
        const getInTouchTitle = contactFormData.find(
          (item) => item.Type === "mainTitle",
        );

        set({
          contactUsRawData: resData,
          bannerItem,
          contactDetailMiniTitle,
          contactDetailMainTitle,
          contactDetailPhoneNumber,
          contactDetailMail,
          contactDetailMainBranch,
          contactDetailAddress,
          hours,
          mail,
          question,
          getInTouchTitle,
          isLoading: false,
        });
      } catch (error) {
        set({ error: error.message, isLoading: false });
      }
    },
  },
}));
