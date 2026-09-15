import React, { useEffect, useState } from "react";
import Banner from "../components/Banner";
import { useTranslation } from "react-i18next";
import Button from "../shared/Button";
import Navbar from "../components/Navbar";
import { u } from "framer-motion/client";
import WhoWeAre from "../components/AboutUsSection/WhoWeAre";
import CoreValue from "../components/AboutUsSection/CoreValue";
import Collaboration from "../components/AboutUsSection/Collaboration";
import Progress from "../components/AboutUsSection/Progress";
import BottomBanner from "../shared/BottomBanner";
import { useAboutData } from "../store/useAboutData";
import Loading from "../components/Loading";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";
const AboutUs = () => {
  const { i18n } = useTranslation();
  const aboutRawData = useAboutData((state) => state.aboutRawData);
  const bannerContent = useAboutData((state) => state.bannerContent);
  const isLoading = useAboutData((state) => state.isLoading);
  const error = useAboutData((state) => state.error);
  const fetchAboutData = useAboutData((state) => state.actions.fetchAboutData);
  useEffect(() => {
    fetchAboutData(i18n.language);
  }, [i18n.language, fetchAboutData]);

  // 4. Local scroll state management for navigation styling stays local
  const [isScrolled, setIsScrolled] = useState(false);
  useEffect(() => {
    const handleScroll = () => {
      if (window.scrollY > 300) {
        setIsScrolled(true);
      } else {
        setIsScrolled(false);
      }
    };
    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);
  if (isLoading) {
    return <Loading />;
  }

  return (
    <>
      <Banner
        img={
          bannerContent?.Img
            ? getDriveImageUrl(bannerContent.Img)
            : "/AboutUsPageImg/Background.png"
        }
        text={bannerContent.text}
        longtext={bannerContent.longtext}
      />
      <WhoWeAre />
      <CoreValue />
      <Collaboration />
      <Progress />
    </>
  );
};

export default AboutUs;
