import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo42 = ({ blockData, blockDataArray }) => {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  // console.log(blockData, "templae no 42");
  return (
    <div className="cusContainer mx-auto bg-nude overflow-hidden py-12 md:py-16 px-6 md:px-16 lg:px-0  flex flex-col lg:flex-row items-center justify-between gap-8 lg:gap-12">
      {/* Left Column: Phone Mockup and Floating Cards */}
      <div className="lg:w-1/2">
        <motion.div
          variants={fadeInFL(0.1)}
          initial="hidden"
          whileInView="show"
          className="w-full flex items-center justify-center overflow-hidden">
          <img
            src={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right ||
              "/smartBankingImg/orientalPay.svg"
            }
            alt={"Internet banking Img"}
            className=" w-full h-full object-contain "
          />
        </motion.div>

        {/* <ImageCard
          Img={
            activeBlock?.featured_desktop_image_left ||
            activeBlock?.featured_desktop_image_right ||
            "/smartBankingImg/orientalPay.svg"
          }
        /> */}
      </div>

      {/* Right Column: Text Content */}
      <div className="lg:w-1/2 cusContainer mx-auto text-center lg:text-left">
        <HeaderText text={activeBlock?.title} />
        <BodyText text={activeBlock?.content || activeBlock?.short_description} />
        {/* <motion.h2
          variants={fadeInFR(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-2xl sm:text-3xl md:text-4xl font-extrabold tracking-wide text-dark-red mb-5"
          dangerouslySetInnerHTML={{
            __html: activeBlock?.title || "ORIENTAL PAY",
          }}
        />

        <motion.p
          variants={fadeInFR(0.2)}
          initial="hidden"
          whileInView="show"
          className="text-zinc-700 text-xs sm:text-sm lg:text-lg leading-relaxed text-justify lg:text-left font-normal opacity-90 dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.content ||
              activeBlock?.short_description ||
              "Myanmar Oriental Bank Limited was incorporated as a private limited bank under the Financial Institutions of Myanmar Law and started its operations on 18th November 1993. Its founding members were prominent bankers retired from state-owned banks, family members holding the majority of shares, and their close friends and relatives from the business circle. Over the past 24 years, the bank has played an important role in the stability and success of domestic banking in Myanmar by contributing its efficient and reliable banking services and promoting financial intermediation in the country.",
          }}
        /> */}
      </div>
    </div>
  );
};

export default TemplateNo42;
