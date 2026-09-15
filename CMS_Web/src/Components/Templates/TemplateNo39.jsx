import React from "react";
import { HiCheckCircle } from "react-icons/hi";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo39 = ({ blockData, blockDataArray }) => {
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  // console.log(blockData);
  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // Fallback array if no dynamic post lists are returned
  const defaultFeatures = ["Malesuada Ipsum", "Vestibulum", "Parturient Lorem"];

  return (
    <div className="bg-dark-red lg:p-12 p-8 ">
      <div className=" cusContainer flex mx-auto flex-col  md:flex-row items-center justify-between gap-12  overflow-hidden  selection:text-black">
        {/* LEFT: Mobile Device Mockup Container */}
        <motion.div
          variants={fadeInFL(0.1)}
          initial="hidden"
          whileInView="show"
          className=" overflow-hidden flex-shrink-0">
          <img
            src={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right ||
              "/smartBankingImg/cardManagement.svg"
            }
            alt={"card management img"}
            className="w-full h-full object-cover"
          />
        </motion.div>

        {/* RIGHT: Text Content & Presentation Features */}
        <div className="flex flex-col lg:w-1/2 2xl:mr-30 mr-0 text-white text-justify">
          <motion.span
            variants={fadeInFR(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-white text-sm font-semibold tracking-wider uppercase mb-1"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.category?.name || "Cards",
            }}
          />
          <HeaderText text={activeBlock?.title} className="text-white" />
          {/* <motion.h2
            variants={fadeInFR(0.2)}
            initial="hidden"
            whileInView="show"
            className="text-3xl text-nude md:text-4xl font-bold tracking-tight mb-4 leading-[1.1]"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.title || "Manage <br /> your cards",
            }}
          /> */}
          <BodyText text={activeBlock?.content} className="text-white" />
          <BodyText
            text={activeBlock?.short_description}
            className="text-white"
          />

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
      </div>
    </div>
  );
};

export default TemplateNo39;
