import React from "react";
import RedButton from "../RedButton";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

export default function HeroSection({ data }) {
  return (
    // Explicit heights set across responsive breakpoints
    <div className="w-full h-auto  2xl:min-h-[550px]  md:h-[500px]  overflow-hidden relative bg-[#eae6e5]">
      {/* Main Container using Flexbox */}
      <main className="cusContainer mx-auto w-full h-full flex flex-col lg:flex-row justify-between items-center gap-8 relative px-4 lg:px-0 py-8 lg:py-0">
        {/* Left Side Copy */}
        <div className="w-full lg:w-1/2 flex flex-col justify-center items-start space-y-6 z-10">
          <HeaderText text={data?.name} />
          {/* <h1
            className="text-2xl md:text-4xl font-extrabold leading-tight text-dark-red tracking-tight"
            dangerouslySetInnerHTML={{
              __html: data?.name || "Unlock the Door to Your Dream Home",
            }}
          /> */}
          <BodyText text={data?.content} />
          {/* <p
            className="text-sm md:text-lg text-gray-800 max-w-md font-medium leading-relaxed"
            dangerouslySetInnerHTML={{
              __html:
                data?.content ||
                "Get pre-approved in minutes. Our dedicated team guides you through every step of your home-buying journey with zero hidden fees.",
            }}
          /> */}

          {data?.link_uri && (
            <div>
              <RedButton text={data?.short_description || "Apply Loan"} />
            </div>
          )}
        </div>

        {/* Right Side Visual Block */}
        <div className="w-full lg:w-1/2 h-full flex items-center justify-center lg:justify-end overflow-hidden">
          <ImageCard
            Img={data?.image_desktop_url || "homeImg/heroFamilyImg.png"}
            className="lg:w-[500px] lg:h-[500px] "
          />
          {/* <img
            src={data?.image_desktop_url || "homeImg/heroFamilyImg.png"}
            alt="Hero Visual"
            className="w-full max-h-[450px] lg:max-h-full object-cover lg:object-contain pointer-events-none transition-all duration-500"
          /> */}
        </div>
      </main>
    </div>
  );
}
