import React from "react";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeUp, scaleUp } from "../../animation";
import { useNavigate } from "react-router-dom";
import ImageCard from "../shares/ImageCard";
import BodyText from "../../shares/BodyText";
import HeaderText from "../shares/HeaderText";

// 1. Accept blockData directly from the parent engine wrapper loop
const TemplateNo3 = ({ blockData }) => {
  const navigate = useNavigate();

  // Safeguard if data hasn't fully propagated or is missing
  if (!blockData) return null;

  // Derive target routing path if user clicks your custom button
  const buttonPath =
    blockData.route_url && blockData.route_url !== "-"
      ? `/${blockData.route_url}`
      : null;

  return (
    <>
      <div className="bg-nude py-0 lg:py-20">
        <motion.div className="flex w-2/5  flex-col lg:flex-row justify-between items-center overflow-hidden cusContainer mx-auto gap-6 lg:gap-15 px-6 lg:px-0 py-10 lg:py-0">
          {/* Left Side: Image Wrapper */}
          {/* <motion.div
            variants={scaleUp()}
            initial="hidden"
            whileInView="show"
            className=" lg:w-[600px] lg:h-[600px] flex justify-center rounded-4xl overflow-hidden">
            <img
              src={
                blockData.featured_desktop_image_left
                  ? blockData.featured_desktop_image_left
                  : "homeImg/oritentalImg.png"
              }
              alt="Myanmar Oriental Bank"
              className="w-full h-full max-w-md lg:max-w-none object-contain"
            />
          </motion.div> */}
          <div className="">
            <ImageCard
              Img={
                blockData.featured_desktop_image_left
                  ? blockData.featured_desktop_image_left
                  : "homeImg/oritentalImg.png"
              }
            />
          </div>

          {/* Right Side: Text Content Wrapper */}
          <motion.div className="xl:w-3/5 lg:w-1/2 text-left">
            {/* <motion.p
              variants={fadeUp(0.5)}
              initial="hidden"
              whileInView="show"
              className="text-3xl font-bold text-dark-red uppercase py-2 lg:py-4"
              dangerouslySetInnerHTML={{ __html: blockData.title }}></motion.p> */}
            <HeaderText text={blockData.title} className="uppercase " />
            <BodyText text={blockData.short_description} />
            {/* <motion.p
              variants={fadeUp(0.6)}
              initial="hidden"
              whileInView="show"
              className="text-sm md:text-lg text-gray-800 leading-relaxed dynamic-content text-justify"
              dangerouslySetInnerHTML={{
                __html: blockData.short_description,
              }}></motion.p> */}

            <div className="mt-6 lg:mt-10">
              {/* If route_url contains text like "View More", use it as button label */}
              <RedButton
                text="View More"
                className="w-full sm:w-auto text-sm "
                onClick={() => {
                  if (buttonPath) navigate(buttonPath);
                }}
              />
            </div>
          </motion.div>
        </motion.div>
      </div>
    </>
  );
};

export default TemplateNo3;
