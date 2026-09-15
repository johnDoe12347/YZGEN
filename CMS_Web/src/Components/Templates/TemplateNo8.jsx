import React from "react";
import List from "../shares/List";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR } from "../../animation";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
const listData = [
  "A definite and practical biometric login.",
  "Two-factor authentication for access and transaction security.",
  "Encryption system that protects data and information.",
];
export default function TemplateNo8({ blockData }) {
  if (!blockData) {
    return <div>No data available for TemplateNo8.</div>;
  }
  return (
    <div
      className="bg-nude lg:py-30 py-5 px-4 lg:px-0
     ">
      <motion.div className="cusContainer mx-auto flex flex-col lg:flex-row overflow-hidden justify-between items-center gap-10 lg:gap-20  px-5 md:px-0">
        {/* Image Wrapper */}
        <motion.div
          variants={fadeInFL(0.5)}
          initial="hidden"
          whileInView="show"
          className="w-full xl:w-2/5 lg:w-1/2 max-w-md md:max-w-none">
          <ImageCard
            Img={
              blockData.featured_desktop_image_left
                ? blockData.featured_desktop_image_left
                : "awardsImg/awardImg.png"
            }
          />
          {/* <img
            src={
              blockData.featured_desktop_image_left
                ? blockData.featured_desktop_image_left
                : "awardsImg/awardImg.png"
            }
            alt="award image"
            className="w-full h-auto object-cover"
          /> */}
        </motion.div>

        {/* Content Wrapper */}
        <motion.div
          variants={fadeInFR(0.5)}
          initial="hidden"
          whileInView="show"
          className="w-full xl:w-3/5 lg:w-1/2 text-center md:text-left">
          {/* <p
            className="text-2xl md:text-3xl text-red-100 font-bold leading-snug md:leading-10"
            dangerouslySetInnerHTML={{ __html: blockData.title }}
          /> */}
          <HeaderText text={blockData.title} />
          <BodyText text={blockData.short_description} />
          {/* <p
            className="py-5 md:py-5 text-gray-600 text-sm md:text-base lg:text-lg dynamic-content dynamic-content"
            dangerouslySetInnerHTML={{ __html: blockData.short_description }}
          /> */}
          <BodyText text={blockData.content} />
          {/* <List listData={listData} /> */}
          {/* {blockData.content} */}

          {/* <div className="mt-5">
          <RedButton text="View MOB Achievement" className="w-full md:w-auto" />
        </div> */}
        </motion.div>
      </motion.div>
    </div>
  );
}
