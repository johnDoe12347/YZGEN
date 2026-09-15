import React, { useEffect } from "react";
import { useTranslation } from "react-i18next";
import Banner from "../components/Banner";
import ContactDetails from "../components/ContactSection/ContactDetails";
import GetInTouch from "../components/ContactSection/GetInTouch";
import { useContactUsData } from "../store/useContactData";
import Loading from "../components/Loading";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";

const ContactUs = () => {
  const { i18n } = useTranslation();

  // Bind Zustand selectors
  const state = useContactUsData();
  const { fetchContactUsData } = useContactUsData((s) => s.actions);

  // Synchronize loading data whenever language changes
  useEffect(() => {
    fetchContactUsData(i18n.language);
  }, [i18n.language, fetchContactUsData]);

  if (state.isLoading) {
    return <Loading />;
  }

  return (
    <>
      <Banner
        img={state.bannerItem?.Img? getDriveImageUrl(state.bannerItem?.Img) :"/ZappPartnerImg/serviceBannerBg.png"}
        text={state.bannerItem?.Title || "Contact Us"}
        longtext={state.bannerItem?.Text || "Get in touch with our team."}
      />
      <ContactDetails
        miniTitle={state.contactDetailMiniTitle}
        mainTitle={state.contactDetailMainTitle}
        phone={state.contactDetailPhoneNumber}
        branch={state.contactDetailMainBranch}
        address={state.contactDetailAddress}
        rawData={state.contactUsRawData} 
        mail={state.contactDetailMail}
        hours={state.hours}
      />

      <GetInTouch
        title={state.getInTouchTitle}
        hours={state.hours}
        mail={state.mail}
        question={state.question}
        rawData={state.contactUsRawData} // Kept for legacy array matchers if needed
      />
    </>
  );
};

export default ContactUs;
