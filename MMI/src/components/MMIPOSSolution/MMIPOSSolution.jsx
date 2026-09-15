import React, { useEffect } from "react";
import { useTranslation } from "react-i18next";
import Banner from "../Banner";
import AboutSection from "../ZappPartner/AboutSection";
import Reason from "../../shared/Reason";
import WhyChooseUs from "../ZappPartner/WhyChooseUs";
import ThreeSteps from "../HomeSection/ThreeSteps";
import FAQSection from "../ZappPartner/FAQSection";
import PartnerComment from "../ZappPartner/PartnerComment";
import { useMMIPosData } from "../../store/useMMIPosData"; 
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
const icons = [
  "/MMIPOSImg/Cloud.svg",
  "MMIPOSImg/Works.svg",
  "MMIPOSImg/Local.svg",
];
const aboutSectionIcons = [
  "/MMIPOSImg/Inventory.svg",
  "/MMIPOSImg/Fast.svg",
  "/MMIPOSImg/Sales.svg",
  "/MMIPOSImg/Customer.svg",
];
const reasonIcons = [
  "/MMIPOSImg/RetailShops.svg",
  "/MMIPOSImg/Restaurants.svg",
  "/MMIPOSImg/Supermarkets.svg",
  "/MMIPOSImg/Fashion.svg",
];
const threeStepIcons = [
  "HomeImg/ThreeSteps/Setup.svg",
  "HomeImg/Vector.svg",
  "HomeImg/ThreeSteps/Grow.svg",
];
const MMIPOSSolution = () => {
  const { i18n } = useTranslation();

  // Connect Zustand selectors
  const state = useMMIPosData();
  const { fetchMMIPosData } = useMMIPosData((s) => s.actions);

  // Hook into components lifecycle to handle sheet data fetching
  useEffect(() => {
    fetchMMIPosData(i18n.language);
  }, [i18n.language, fetchMMIPosData]);

  if (state.isLoading) {
    return <Loading />;
  }

  return (
    <>
      <Banner
        img={
          state.bannerItem?.Img
            ? getDriveImageUrl(state.bannerItem.Img)
            : "/MMIPOSImg/MMIBanner.svg"
        }
        text={state.bannerItem?.Title || "MMI POS Solutions"}
        longtext={
          state.bannerItem?.Text ||
          "Your complete business command center for retail & F&B"
        }
      />

      {/* About Section */}
      <AboutSection
        miniHeader={state.qrPaymentMiniTitle?.Title || "About MMInvest"}
        mainTitle={
          state.qrPaymentMainTitle?.Title || "Effortless QR Payment Acceptance"
        }
        listContent={state.qrPaymentLists}
        image={
          state.qrPaymentMiniTitle?.Img
            ? getDriveImageUrl(state.qrPaymentMiniTitle?.Img)
            : "/MMIPOSImg/POS.svg"
        }
        icons={aboutSectionIcons}
      />

      {/* How Partner Work */}
      <Reason
        mainTitle={
          state.builtBusinessMainTitle?.Title || "Built for Every Business"
        }
        subTitle={
          state.builtBusinessMiniTitle?.Title || "In your business sectors"
        }
        reasonData={state.builtBusinessLists}
        className="xl:grid-cols-4 md:grid-cols-2 gap-10 sm:grid-cols-2 grid-cols-1 xl:mx-5"
        icons={reasonIcons}
      />

      {/* Why Choose Zapp Partner */}
      <WhyChooseUs
        title={
          state.chooseMMILeftSideItems[0]?.Title ||
          "Why Choose MMI POS Solutions?"
        }
        text={
          state.chooseMMILeftSideItems[0]?.Text ||
          "Access your data anytime, anywhere with secure cloud storage..."
        }
        whyChooseData={state.chooseMMIRightSideItems}
        icons={icons}
      />

      {/* How It Works Steps Component */}
      <ThreeSteps
        title={state.howItWorksMainTitle?.Title}
        threeStepsDataList={state.howItWorksSetup}
        className="text-black"
        icons={threeStepIcons}
      />

      {/* Testimonials Panel */}
      <PartnerComment
        mainTitle={
          state.partnerSayMainTitle?.Title ||
          "Trusted by Merchants Across Myanmar"
        }
        partnerSayItems={state.partnerSayItems}
      />

      {/* Frequently Asked Questions */}
      <FAQSection
        title={state.faqMainTitle?.Title || "Frequently Asked Questions"}
        faqData={state.faqItems}
      />
    </>
  );
};

export default MMIPOSSolution;
