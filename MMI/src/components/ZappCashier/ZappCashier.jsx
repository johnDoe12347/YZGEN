import React, { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import Banner from "../Banner";
import AboutSection from "../ZappPartner/AboutSection";
import Reason from "../../shared/Reason";
import WhyChooseUs from "../ZappPartner/WhyChooseUs";
import BottomBanner from "../../shared/BottomBanner";
import PartnerComment from "../ZappPartner/PartnerComment";
import FAQSection from "../ZappPartner/FAQSection";
import { useCashierData } from "../../store/useCashierData";
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
const icons = [
  "/ZappCashierImg/WorkWithMajor.svg",
  "/ZappCashierImg/Instant.svg",
  "/ZappCashierImg/Reliable.svg",
  "/ZappCashierImg/Perfect.svg",
];
const reasonIcons = [
  "/ZappCashierImg/Cafes.svg",
  "/ZappCashierImg/Retail.svg",
  "/ZappCashierImg/Clinics.svg",
  "/ZappCashierImg/Fuel.svg",
];
const whyChooseUsIcons = [
  "/ZappCashierImg/Increase.svg",
  "/ZappCashierImg/RealTime.svg",
  "/ZappCashierImg/Trusted.svg",
];
const ZappCashier = () => {
  const { i18n } = useTranslation();
  const navigate = useNavigate();
  const state = useCashierData();
  const { fetchCashierData } = useCashierData((s) => s.actions);
  console.log(state.cashierDownloadLink?.Text);
  useEffect(() => {
    fetchCashierData(i18n.language);
  }, [i18n.language, fetchCashierData]);

  if (state.isLoading) {
    return <Loading />;
  }
  return (
    <>
      <Banner
        img={
          state.bannerItem?.Img
            ? getDriveImageUrl(state.bannerItem?.Img)
            : "/ZappCashierImg/CashierBanner.svg"
        }
        text={state.bannerItem?.Title}
        longtext={state.bannerItem?.Text}
      />

      {/* About Section - Bound to spreadsheet lists */}
      <AboutSection
        miniHeader={state.qrPaymentMiniTitle?.Title}
        mainTitle={
          state.qrPaymentMainTitle?.Title || "Effortless QR Payment Acceptance"
        }
        listContent={state.qrPaymentLists}
        icons={icons}
        image={
          state.qrPaymentMainTitle?.Img
            ? getDriveImageUrl(state.qrPaymentMainTitle?.Img)
            : "ZappCashierImg/Effortless.svg"
        }
      />

      {/* Sectors Section - Bound to useZappCashierStepLists */}
      <Reason
        mainTitle={
          state.useZappCashierMainTitle?.Title || "Who Can Use Zapp Cashier?"
        }
        subTitle={
          state.useZappCashierMiniTitle?.Title || "In your business sectors"
        }
        reasonData={state.useZappCashierStepLists}
        className="xl:grid-cols-4 md:grid-cols-2 gap-10 sm:grid-cols-2 grid-cols-1 xl:mx-5"
        icons={reasonIcons}
        downlaodTitle={state.cashierDownload?.[0]?.Title || "Zapp Cashier"}
        downloadLink={state.cashierDownloadLink?.Text || "#"}
      />

      {/* Combine Left and Right elements if required by WhyChooseUs */}
      <WhyChooseUs
        title={state.leftSideChooseZapp[0]?.Title}
        text={state.leftSideChooseZapp[0]?.Text}
        whyChooseData={state.rightSideChooseZapp}
        icons={whyChooseUsIcons}
      />

      <BottomBanner
        title={
          state.modernizeData?.Title || "Ready to Modernize Your Business?"
        }
        text={
          state.modernizeData?.Text ||
          "Let us help you choose the right tools to drive your business forward."
        }>
        <button
          className="py-3 px-10 bg-gradient-to-b from-[#d38de9] to-[#ab56c6] rounded-full text-white cursor-pointer"
          onClick={() => navigate("/contact-us")}>
          Contact Sales
        </button>
      </BottomBanner>

      <PartnerComment
        title={
          state.partnerMainTitle?.Title || "Trusted by Merchants Across Myanmar"
        }
        partnerSayItems={state.partnerComments}
      />

      <FAQSection
        title={state.faqMainTitle?.Title || "Frequently Asked Questions"}
        faqData={state.faqItems}
      />
    </>
  );
};

export default ZappCashier;
