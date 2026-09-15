import React, { useEffect } from "react";
import { useTranslation } from "react-i18next";
import { useHomeData } from "../store/useHomeData";

import HeroSection from "../components/HomeSection/HeroSection";
import FutureSection from "../components/HomeSection/FutureSection";
import ThreeSteps from "../components/HomeSection/ThreeSteps";
import Service from "../components/HomeSection/Service";
import Business from "../components/HomeSection/Business";
import { useShallow } from "zustand/shallow";
import Loading from "../components/Loading";
import BottomBanner from "../shared/BottomBanner";
import { useNavigate } from "react-router-dom";
const icons = [
  "/HomeImg/ThreeSteps/Register.svg",
  "/HomeImg/ThreeSteps/Setup.svg",
  "HomeImg/ThreeSteps/Grow.svg",
];
const Home = () => {
  const { i18n } = useTranslation();
  const navigate = useNavigate();
  // 1. Grab isLoading separately, and fetchHomeData out of actions
  const isLoading = useHomeData((state) => state.isLoading);
  const { fetchHomeData } = useHomeData((state) => state.actions);
  const threeSteps = useHomeData(useShallow((state) => state.threeSteps));
  useEffect(() => {
    fetchHomeData(i18n.language);
  }, [i18n.language, fetchHomeData]);
  if (isLoading) {
    return <Loading />;
  }
  return (
    <>
      <HeroSection />
      <FutureSection />
      <ThreeSteps
        title="Get Started in 3 Simple Steps"
        threeStepsDataList={threeSteps}
        icons={icons}
      />
      <Service />
      <div className="mt-20">
        <BottomBanner
          className="bg-[#00469b] text-center text-white text-xl font-medium px-20 "
          title="Explore exciting career oppotunities and became part of a team dedicated to innovation growth and excellence">
          <button
            className="py-3 px-10 bg-gradient-to-b from-[#d38de9] to-[#ab56c6] rounded-full text-white cursor-pointer"
            onClick={() => navigate("/vacancy")}>
            Apply Vacancy Now
          </button>
        </BottomBanner>
      </div>
      <Business />
    </>
  );
};

export default Home;
