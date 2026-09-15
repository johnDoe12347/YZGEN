import React, { useState, useEffect } from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";

export default function TemplateNo21({ blockData }) {
  const hasRealData = blockData && blockData.length > 0;
  console.log(blockData, "blockData in TemplateNo21");
  return (
    <section className="bg-nude 2xl:py-30 xl:py-24 lg:py-16 py-8 px-4 sm:px-6 lg:px-8 ">
      <div className="cusContainer mx-auto">
        {/* Section Heading */}
        <HeaderText
          text={blockData?.category?.name}
          className="text-center mb-15"
        />
        {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-center text-2xl font-bold text-black uppercase mb-16"
          dangerouslySetInnerHTML={{
            __html:
              blockData[0]?.category?.name || "Statement of Financial Position",
          }}></motion.h2> */}

        {/* Grid Container */}
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-x-6 gap-y-16">
          {blockData.documents.map((item, index) => (
            <motion.div
              variants={fadeUp(0.1 * index, item.id)}
              initial="hidden"
              whileInView="show"
              key={item.id}
              className="relative bg-white rounded-3xl shadow-[0_10px_30px_rgba(0,0,0,0.1)] pt-12 pb-8 px-6 flex flex-col items-center justify-between border border-gray-100/50 text-center min-h-[220px] transform transition-colors duration-300 ease-in-out hover:-translate-y-0.5 hover:bg-dark-red group ">
              {/* Floating Circular Icon */}
              <div className="absolute -top-8 left-1/2 -translate-x-1/2 w-16 h-16 bg-black rounded-full flex items-center justify-center shadow-md">
                {/* Clean SVG alternative to the document icon */}
                <img
                  src={
                    item.featured_desktop_image
                      ? item.featured_desktop_image
                      : "aboutImg/financialIcon.svg"
                  }
                  alt="icon"
                  className="p-4"
                />
              </div>

              {/* Card Title */}
              <div className="flex-grow flex items-center justify-center">
                <p
                  className="text-dark-blue group-hover:text-white font-semibold text-lg leading-snug max-w-[180px]"
                  dangerouslySetInnerHTML={{ __html: item.posted_year }}
                />
              </div>

              {/* Action Button */}
              <a
                href={item.file_path}
                target="_blank"
                className="mt-6 inline-block group-hover:bg-white group-hover:text-dark-red bg-[#800020] text-white text-sm font-medium py-2.5 px-6 rounded-3xl transition-colors duration-200 cursor-pointer">
                View Statement
              </a>
            </motion.div>
          ))}
        </div>
      </div>
    </section>
  );
}
