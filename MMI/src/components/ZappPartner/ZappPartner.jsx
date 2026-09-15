import React, { useEffect, useState } from "react";
import Banner from "../Banner";
import Solution from "./Solution";
import Text from "../../shared/Text";
import HeaderT from "../../shared/HeaderT";
import SeconaryText from "../../shared/SeconaryText";
import "../../i18n";
import { useTranslation } from "react-i18next";
import About from "../HomeSection/About";
import Establishment from "../AboutUsSection/Establishment";
import { RemarkText, ZappPartnerChoice } from "../../constants";
import Remark from "../Remark";
import { delay } from "framer-motion";
import { img } from "framer-motion/client";
import AboutSection from "./AboutSection";
import Reason from "../../shared/Reason";
import WhyChooseUs from "./WhyChooseUs";
import BottomBanner from "../../shared/BottomBanner";
import PartnerComment from "./PartnerComment";
import FAQSection from "./FAQSection";
import { usePartnerData } from "../../store/usePartnerData";
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
const icons = [
  "ZappPartnerImg/homeIcon.svg",
  "ZappPartnerImg/lockIcon.svg",
  "ZappPartnerImg/rewardIcon.svg",
  "ZappPartnerImg/chatIcon.svg",
];
const aboutSectionIcons = [
  "/ZappPartnerImg/expand.svg",
  "/ZappPartnerImg/track.svg",
  "/ZappPartnerImg/Seamless.svg",
  "/ZappPartnerImg/Mutual.svg",
  "/ZappPartnerImg/Cost.svg",
  "/ZappPartnerImg/Build.svg",
];
const reasonIcons = [
  "/ZappPartnerImg/Onboard.svg",
  "/ZappPartnerImg/manage.svg",
  "/ZappPartnerImg/earn.svg",
];
const ZappPartner = () => {
  const { i18n } = useTranslation();
  const bannerContent = usePartnerData((state) => state.bannerItem);
  const fetchPartnerData = usePartnerData(
    (state) => state.actions.fetchPartnerData,
  );
  const miniTitle = usePartnerData((state) => state.strategicMiniTitle);
  const mainTitle = usePartnerData((state) => state.strategicMainTitle);
  const listContent = usePartnerData((state) => state.strategicLists);
  //partner work
  const partnerWorkMainTitle = usePartnerData(
    (state) => state.partnerWorkMainTitle,
  );
  const partnerWorkMiniTitle = usePartnerData(
    (state) => state.partnerWorkMiniTitle,
  );
  const partnerWorkLists = usePartnerData((state) => state.partnerWorkLists);
  // why choose zapp partner
  const leftSideChooseZappItems = usePartnerData(
    (state) => state.leftSideChooseZappItems,
  );
  const whyChooseData = usePartnerData(
    (state) => state.rightSideChooseZappItems,
  );
  const downloadLink = usePartnerData((state) => state.partnerDownlaodLink);
  const downloadItemsTitle = usePartnerData(
    (state) => state.partnerDownloadItems,
  );
  const isLoading = usePartnerData((state) => state.isLoading);
  // faq
  const faqMainTitle = usePartnerData((state) => state.faqMainTitle);
  const faqItems = usePartnerData((state) => state.faqItems);
  const partnerSayMainTitle = usePartnerData(
    (state) => state.partnerSayMainTitle,
  );
  const partnerSayItems = usePartnerData((state) => state.partnerSayItems);
  useEffect(() => {
    fetchPartnerData(i18n.language);
  }, [i18n.language, fetchPartnerData]);
  if (isLoading) {
    return <Loading />;
  }
  return (
    <>
      <Banner
        img={
          bannerContent?.Img
            ? getDriveImageUrl(bannerContent.Img)
            : "/ZappPartnerImg/Banner.png"
        }
        text={bannerContent.Title}
        longtext={bannerContent.Text}
      />
      {/* About Section */}
      <AboutSection
        miniHeader={miniTitle.Title}
        mainTitle={mainTitle.Title}
        listContent={listContent}
        image={
          miniTitle.Img
            ? getDriveImageUrl(miniTitle.Img)
            : "ZappPartnerImg/ValuedStrategic.svg"
        }
        icons={aboutSectionIcons}
      />
      {/* How Partner Work */}
      <Reason
        mainTitle={partnerWorkMainTitle}
        subTitle={partnerWorkMiniTitle}
        reasonData={partnerWorkLists}
        className="lg:grid-cols-3 md:grid-cols-2 grid-cols-1 xl:gap-20 gap-10 xl:mx-25"
        icons={reasonIcons}
        downloadLink={downloadLink.Text}
        downlaodTitle={downloadItemsTitle[0]?.Title}
      />
      {/* Why Choose Zapp Partner */}
      <WhyChooseUs
        title={leftSideChooseZappItems[0]?.Title}
        text={leftSideChooseZappItems[0]?.Text}
        whyChooseData={whyChooseData}
        icons={icons}
      />
      <PartnerComment
        mainTitle={partnerSayMainTitle}
        partnerSayItems={partnerSayItems}
      />
      <FAQSection title={faqMainTitle} faqData={faqItems} />
    </>
  );
};

export default ZappPartner;
