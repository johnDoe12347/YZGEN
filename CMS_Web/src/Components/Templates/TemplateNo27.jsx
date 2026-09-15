import React from "react";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR, fadeUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo27 = ({ blockData = {} }) => {
  const posts = blockData?.posts || [];

  return (
    <section className="bg-nude text-gray-800">
      {/* Header Section */}
      <div className="cusContainer mx-auto px-4 sm:px-8 md:px-16  ">
        <HeaderText text={blockData?.title} />
        <BodyText text={blockData?.short_description} />
        {/* {blockData?.title && (
          <motion.p
            variants={fadeUp(0.1)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="text-3xl font-bold pb-5"
            dangerouslySetInnerHTML={{ __html: blockData.title }}
          />
        )} */}
        {/* {blockData?.short_description && (
          <motion.p
            variants={fadeUp(0.2)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="indent-6 sm:indent-10 text-justify text-sm md:text-lg sm:text-left leading-relaxed"
            dangerouslySetInnerHTML={{ __html: blockData.short_description }}
          />
        )} */}
      </div>

      {/* Terms & Conditions Dual Card Container */}
      <div className="cusContainer mx-auto px-4 sm:px-0 mt-12 md:mt-16 overflow-hidden lg:overflow-visible">
        <div className="relative w-full flex flex-col xl:block ">
          {/* Left Block (Floating on XL screens) */}
          <div className="bg-nude text-gray-800 h-[600px]   sm:p-8 md:p-12 w-full xl:w-[35%] xl:absolute xl:top-[-30px] xl:left-6 shadow-[0_0_25px_rgba(0,0,0,0.15)] z-20 rounded-2xl border border-gray-200/50 flex flex-col justify-start">
            {/* Inner wrapper with bottom padding to ensure spacing before overflow ends */}
            {/* <div className="my-10"> */}
            <div className="h-[550px] overflow-y-auto [&::-webkit-scrollbar]:w-1 [&::-webkit-scrollbar-track]:bg-transparent [&::-webkit-scrollbar-thumb]:bg-gray-400/0 hover:[&::-webkit-scrollbar-thumb]:bg-gray-400/50 [&::-webkit-scrollbar-thumb]:rounded-full">
              <motion.span
                variants={fadeInFL(0.3)}
                initial="hidden"
                whileInView="show"
                viewport={{ once: true }}
                className="text-yellow-600 text-sm md:text-lg font-semibold tracking-wider uppercase block mb-3"
                dangerouslySetInnerHTML={{
                  __html:
                    blockData?.category?.name || "Account Opening Requirements",
                }}
              />
              <motion.h2
                variants={fadeInFL(0.4)}
                initial="hidden"
                whileInView="show"
                viewport={{ once: true }}
                className="text-2xl sm:text-3xl font-bold mb-4 leading-tight"
                dangerouslySetInnerHTML={{
                  __html: posts[1]?.title || "Opening Requirements",
                }}
              />
              {posts[1]?.content && (
                <motion.div
                  variants={fadeInFL(0.5)}
                  initial="hidden"
                  whileInView="show"
                  viewport={{ once: true }}
                  className="text-gray-700 text-sm md:text-lg space-y-2 dynamic-content"
                  dangerouslySetInnerHTML={{ __html: posts[1].content }}
                />
              )}
            </div>
            {/* </div> */}
          </div>

          {/* Right Main Red Card */}
          <motion.div
            variants={fadeInFR(0.3)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="bg-dark-red text-white lg:h-[550px] h-auto  rounded-2xl p-6 sm:p-8 md:p-12 pt-10 xl:pt-16 w-full xl:pl-[40%] shadow-2xl flex flex-col justify-start mt-6 xl:mt-0">
            <div className="lg:h-[500px] overflow-y-auto  [&::-webkit-scrollbar]:w-1 [&::-webkit-scrollbar-track]:bg-transparent [&::-webkit-scrollbar-thumb]:bg-gray-400/0 hover:[&::-webkit-scrollbar-thumb]:bg-gray-400/50 [&::-webkit-scrollbar-thumb]:rounded-full">
              <h1
                className="text-2xl sm:text-3xl  font-bold mb-6 md:mb-8"
                dangerouslySetInnerHTML={{
                  __html: posts[2]?.title || "Terms & Conditions",
                }}
              />
              {posts[2]?.content && (
                <div
                  className="space-y-4 text-sm md:text-lg leading-relaxed text-white/90 dynamic-content"
                  dangerouslySetInnerHTML={{ __html: posts[2].content }}
                />
              )}
            </div>
          </motion.div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo27;
