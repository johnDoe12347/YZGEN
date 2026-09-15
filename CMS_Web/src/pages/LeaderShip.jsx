import React from "react";
import BoardOfDirectors from "../Components/LeaderShip/BoardOfDirectors";
import OrganizationStructure from "../Components/LeaderShip/OrganizationStructure";
import ChairmansMessage from "../Components/AboutPage/ChairmansMessage";
import QuestionsBanner from "../Components/HomePage/QuestionsBanner";

const LeaderShip = () => {
  return (
    <>
      <BoardOfDirectors />
      <div className="w-full h-[500px] bg-black flex justify-center items-center">
        <p className="text-white text-2xl">
          Senior Management Here (Need to provide by MOB)
        </p>
      </div>
      
      <ChairmansMessage
        title="Chairman’s Message"
        text="MOB bank is in the process of modernizing its technology platform
            with the launch of Temenos's core banking system (T24) across all
            branches in 2018. This allows the bank to improve operations
            efficiency and customer service delivery. Off the T24 platform, we
            will be able to reduce manual work and also launch internet banking,
            mobile banking and mobile wallet, bringing convenience to our
            customers."
        name="Daw Kyi Kyi Than"
        position="Chairman, MOB Bank"
        img="/leadersImg/chairMan.png"
      />
      <ChairmansMessage
        title="CEO's Message"
        text="“MOB bank is in the process of modernizing its technology platform with the launch of Temenos’s core banking system (T24) across all branches in 2018. This allows the bank to improve operations efficiency and customer service delivery. Off the T24 platform, we will be able to reduce manual work and also launch internet banking, mobile banking and mobile wallet, bringing convenience to our customers.”"
        name="Kaung Htet (Neo) Zaw"
        position="CEO, MOB Bank"
        img="/leadersImg/CEO.png"
        className="md:flex-row-reverse md:px-0 lg:px-0"
      />
      <QuestionsBanner />
    </>
  );
};

export default LeaderShip;
