import React from "react";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";

// Feature fallback array data to keep the layout clean if post payload collections are empty
const defaultFeatures = [
  {
    title: "Instant transactions",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge.svg",
  },
  {
    title: "Saving accounts",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge1.svg",
  },
  {
    title: "Mobile banking",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge2.svg",
  },
  {
    title: "Advanced statistics",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge3.svg",
  },
  {
    title: "Virtual cards",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge4.svg",
  },
  {
    title: "Contactless payments",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge5.svg",
  },
];

const TemplateNo36 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();
  // console.log(blockData, "template no 36");
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // 3. Normalise array records matching feature grid properties
  const displayItems =
    postsData.length > 0
      ? postsData.map((post, i) => ({
          id: post.id,
          title: post.title,
          description: post.content || post.short_description,
          icon: post.featured_desktop_image || post.featured_mobile_image,
          rawData: post,
        }))
      : "";

  return (
    <section className="bg-nude py-16 ">
      <div className="cusContainer mx-auto overflow-hidden flex flex-wrap justify-center lg:justify-between items-center">
        {/* Mockups Container */}
        <motion.div
          variants={fadeInFL(0.1)}
          initial="hidden"
          whileInView="show"
          className={`lg:w-1/2  ${
            !activeBlock?.featured_desktop_image_left
              ? "lg:order-last"
              : "lg:order-first"
          }`}>
          {/* <ImageCard
            Img={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right ||
              "/smartBankingImg/mobileImg.svg"
            }
            className={
              activeBlock?.featured_desktop_image_left
                ? "-ml-10"
                : "xl:ml-30 ml-0"
            }
          /> */}
          <div
            className={`w-full flex items-center ${!activeBlock?.featured_desktop_image_left ? "justify-end" : "justify-start"} overflow-hidden`}>
            <img
              src={
                activeBlock?.featured_desktop_image_left ||
                activeBlock?.featured_desktop_image_right ||
                "/smartBankingImg/mobileImg.svg"
              }
              alt={"Internet banking Img"}
            />
          </div>
        </motion.div>

        {/* Header and Feature Grid */}
        <div
          className={`lg:w-1/2 flex flex-col space-y-8 ${
            !activeBlock?.featured_desktop_image_left
              ? "lg:order-first"
              : "lg:order-last"
          }`}>
          {/* Main Typography Header */}
          <div className="space-y-2 text-left pt-6 md:pt-0">
            {/* <motion.h2
              variants={fadeInFR(0.2)}
              initial="hidden"
              whileInView="show"
              className="text-3xl sm:text-4xl font-extrabold text-zinc-900 tracking-tight leading-none"
              dangerouslySetInnerHTML={{
                __html: activeBlock?.title || "One app.<br />One banking.",
              }}
            />  */}
            <HeaderText text={activeBlock?.title} />
          </div>

          {/* Feature Grid layout */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 text-left">
            {displayItems.map((item, idx) => (
              <motion.div
                variants={fadeIn(0.2 * idx, item.id)}
                initial="hidden"
                whileInView="show"
                key={item.id || idx}
                className={`bg-[#FFFDF6]/60 hover:bg-[#FFFDF6] p-5 rounded-2xl border border-orange-100/30 shadow-xs flex flex-col space-y-2.5 transition-all duration-300 hover:shadow-md group`}>
                {/* Micro Icon Frame */}
                <img
                  src={item.icon}
                  alt=""
                  className="w-10 h-10 object-contain"
                />

                {/* Feature Title */}
                <h3
                  className="font-bold text-zinc-800 text-lg tracking-tight pt-1"
                  dangerouslySetInnerHTML={{ __html: item.title }}
                />

                {/* Description Body */}
                <p
                  className="text-base text-zinc-500 leading-relaxed font-light dynamic-content text-justify"
                  dangerouslySetInnerHTML={{ __html: item.description }}
                />
              </motion.div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo36;
