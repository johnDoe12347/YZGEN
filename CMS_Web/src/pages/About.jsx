import React from "react";
import AboutBank from "../Components/AboutPage/AboutBank";
import BusinessProfile from "../Components/AboutPage/BusinessProfile";
import DashboardGrid from "../Components/AboutPage/DashboardGrid";
import QuestionsBanner from "../Components/HomePage/QuestionsBanner";
import ClientRelationshipSection from "../Components/HomePage/ClientRelationshipSection";
import Breadcrumbs from "../Components/Breadcrumbs";
import BankHistory from "../Components/AboutPage/BankHistory";
import MissionVision from "../Components/MissionVision";
import ChairmansMessage from "../Components/AboutPage/ChairmansMessage";
import OurPurpose from "../Components/AboutPage/OurPurpose";
import OurValues from "../Components/AboutPage/OurValues";
import OurApproach from "../Components/AboutPage/OurApproach";
import AwardAndAchievement from "../Components/AboutPage/AwardAndAchievement";
import CsrActivities from "../Components/AboutPage/CsrActivities";
import FinancialPositionSection from "../Components/AboutPage/FinancialPositionSection";
import CorrespondentBanks from "../Components/AboutPage/CorrespondentBanks";

const About = () => {
  return (
    <>
      {/* <Breadcrumbs /> */}
      <AboutBank />
      <BankHistory />
      <MissionVision />
      {/* <ChairmansMessage /> */}
      <BusinessProfile />
      {/* <OurPurpose /> */}
      <FinancialPositionSection />
      <CorrespondentBanks />
      {/* <OurValues /> */}
      {/* <DashboardGrid /> */}
      {/* <OurApproach /> */}
      {/* <AwardAndAchievement /> */}
      <CsrActivities />
      <QuestionsBanner />
    </>
  );
};

export default About;
