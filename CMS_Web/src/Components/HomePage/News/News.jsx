import React from "react";
import Hero from "./Hero";
import BreakingNews from "./BreakingNews";
import AnnouncementSection from "./AnnouncementSection";
import Promotion from "./Promotion";
import CsrActivities from "../../AboutPage/CsrActivities";

const News = () => {
  return (
    <>
      <Hero />
      <BreakingNews />
      <AnnouncementSection />
      <Promotion />
      <CsrActivities />
    </>
  );
};

export default News;
