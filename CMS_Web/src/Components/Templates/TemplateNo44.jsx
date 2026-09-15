import React from "react";
import { HiCheckCircle } from "react-icons/hi";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo44 = ({ blockData, blockDataArray }) => {
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  // console.log(blockData, "template no 44");
  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // Fallback array if no dynamic post lists are returned
  const defaultFeatures = ["Malesuada Ipsum", "Vestibulum", "Parturient Lorem"];

  return (
    <div className="bg-dark-red lg:p-12 p-8 ">
      <div className=" cusContainer flex mx-auto flex-col lg:flex-row items-center justify-between overflow-hidden 2xl:h-[600px] xl:h-[500px]  gap-12 ">
        {/* RIGHT: Text Content & Presentation Features */}
        <div className="flex flex-col lg:w-1/2 text-white text-left">
          {/* <motion.h2
            variants={fadeInFL(0.2)}
            initial="hidden"
            whileInView="show"
            className="text-3xl text-nude md:text-4xl font-bold tracking-tight mb-4 leading-[1.1]"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.title || "Manage <br /> your cards",
            }}
          />
          <motion.p
            variants={fadeInFL(0.3)}
            initial="hidden"
            whileInView="show"
            className="text-nude text-sm lg:text-lg leading-relaxed mb-6 font-light dynamic-content"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.content,
            }}
          />  */}
          <HeaderText text={activeBlock?.title} className="text-white" />
          <BodyText text={activeBlock?.content} className="text-white" />
          <BodyText
            text={activeBlock?.short_description}
            className="text-white"
          />
          {/* {!activeBlock.short_description === "-" && ( */}
          {/* <motion.p
            variants={fadeInFL(0.4)}
            initial="hidden"
            whileInView="show"
            className="text-nude text-sm lg:text-lg leading-relaxed mb-6 font-light dynamic-content"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.short_description,
            }}
          /> */}
          {/* )} */}

          {/* Dynamic Feature List via database post collection */}
          {/* <ul className="flex flex-col gap-3.5">
            {postsData.length > 0
              ? postsData.map((post) => (
                  <li
                    key={post.id}
                    className="flex items-center gap-3 text-sm font-medium text-amber-50/90 text-left">
                    <HiCheckCircle
                      size={20}
                      className="text-slate-100 flex-shrink-0"
                    />
                    <span dangerouslySetInnerHTML={{ __html: post.title }} />
                  </li>
                ))
              : defaultFeatures.map((item, index) => (
                  <li
                    key={index}
                    className="flex items-center gap-3 text-sm font-medium text-amber-50/90 text-left">
                    <HiCheckCircle
                      size={20}
                      className="text-slate-100 flex-shrink-0"
                    />
                    <span>{item}</span>
                  </li>
                ))}
          </ul> */}
        </div>
        {/* LEFT: Mobile Device Mockup Container */}
        {/* <ImageCard
          Img={
            activeBlock?.featured_desktop_image_left ||
            activeBlock?.featured_desktop_image_right
          }
        /> */}
        <motion.div
          variants={fadeInFR(0.1)}
          initial="hidden"
          whileInView="show"
          className="rounded-[45px] overflow-hidden  flex justify-end">
          <img
            src={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right
            }
            alt={"internet banking img"}
            className="w-full h-full object-cover"
          />
        </motion.div>
      </div>
    </div>
  );
};

export default TemplateNo44;
