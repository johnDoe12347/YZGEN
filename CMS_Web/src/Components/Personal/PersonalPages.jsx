import React from "react";
import List from "../shares/List";
import RedButton from "../RedButton";
import TermsAndConditions from "./TermsAndConditions";
import FAQSection from "./FAQSection";

const PersonalPages = ({
  firstTitle,
  aboutTitle,
  aboutText1,
  aboutText2,
  termsData,
  listData = [],
}) => {
  return (
    <>
      <div className="cusContainer mx-auto px-4 py-12 md:py-20 flex flex-col lg:flex-row items-center justify-center gap-8 lg:gap-16">
        {/* Left / Top Section: Image container */}
        <div className="w-full  max-w-xl">
          <img
            src="/awardsImg/awardImg.png"
            alt="award image"
            className="w-full h-auto p-10 object-cover"
          />
        </div>

        {/* Right / Bottom Section: Content container */}
        <div className="w-full flex flex-col items-start text-left max-w-xl">
          <p className="text-2xl sm:text-3xl text-red-100 font-bold leading-tight sm:leading-10 max-w-[300px]">
            {firstTitle}
          </p>
          <p className="py-4 sm:py-5 text-gray-600">Loren loren loren loren</p>

          <div className="w-full">
            <List listData={listData} iconClassName="bg-blue" />
          </div>

          <RedButton text="Apply Now" className="mt-5 bg-blue" />
        </div>
      </div>
      {/* About Current Deposite */}
      <div className="bg-nude p-15">
        
        <TermsAndConditions termsData={termsData} />
        <FAQSection />
      </div>
    </>
  );
};

export default PersonalPages;
