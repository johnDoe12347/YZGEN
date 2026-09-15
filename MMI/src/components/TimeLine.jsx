import React from "react";
import { IoMdArrowDropleft } from "react-icons/io";
import { motion } from "framer-motion";
import { fadeInFR, fadeUp } from "../animations";
import "../i18n";
import { useTranslation } from "react-i18next";

const Timeline = ({ data }) => {
  const { t, i18n } = useTranslation();
  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng);
  };
  return (
    <motion.div
      variants={fadeUp(0.2)}
      initial="hidden"
      whileInView="show"
      className="relative border-l-4 border-dotted border-white ml-4">
      {data.map((item, index) => (
        <div key={index} className="mb-15 ml-6 relative">
          {/* Timeline Icon */}
          {/* Timeline Icon with Inner Border */}

          <motion.div
            variants={fadeUp(0.3)}
            initial="hidden"
            whileInView="show"
            className="absolute -left-[34px] top-10 w-4 h-4 bg-white border-2 border-dark-blue rounded-full flex items-center justify-center before:content-[''] before:w-2 before:h-2 before:bg-[#3f1f6c] before:rounded-full"></motion.div>

          {/* Timeline Card with Angled Border */}
          <motion.div
            variants={fadeInFR(0.3)}
            initial="hidden"
            whileInView="show"
            className=" bg-white p-3 border border-gray-300">
            <div
              className="-mt-11 bg-gradient-to-r from-[#4d3274] to-[#3f1f6c]
             text-white -ml-1 py-1 px-8 w-fit font-bold text-lg">
              {item.year}
            </div>
            <p className="text-gray mt-3 px-2">{t(item.text)}</p>
            <div className="absolute top-8 left-[-21px] ">
              <div className="relative">
                <IoMdArrowDropleft className="text-4xl left-[-1px] absolute text-gray-300" />
                <IoMdArrowDropleft className="text-4xl absolute text-white " />
              </div>
            </div>
          </motion.div>
        </div>
      ))}
    </motion.div>
  );
};

export default Timeline;
