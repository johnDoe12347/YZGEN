import React from "react";
import TextFloatImg from "./TextFloatImg";
import { delay, motion } from "framer-motion";
import { fadeUp } from "../animation";
import { useNavigate } from "react-router-dom";

const Card = ({ img, title, text, readMore, icon, mainTitle, delay, url }) => {
  const navigate = useNavigate();
  return (
    <>
      <motion.div
        variants={fadeUp(delay)}
        initial="hidden"
        whileInView="show"
        onClick={() => navigate(url)}
        className="bg-white hover:bg-dark-red group rounded-3xl shadow-md w-full transition-all duration-300">
        <TextFloatImg
          img={img}
          title={title}
          className="group-hover:text-red-100 group-hover:bg-nude"
        />
        <div className="px-4 sm:px-5 md:px-6">
          {/* <p className="text-red-100 py-8">{mainTitle}</p> */}
          <p
            className="py-2 text-xs sm:text-sm md:text-base group-hover:text-white leading-relaxed"
            dangerouslySetInnerHTML={{ __html: text }}
          />
          <div className="flex items-center text-red-100 group-hover:text-white font-bold text-xs sm:text-[14px] gap-2.5 sm:gap-4 py-3 sm:py-4">
            View Details
            <span className="flex items-center justify-center transition-transform group-hover:translate-x-1">
              {icon}
            </span>
          </div>
        </div>
      </motion.div>
    </>
  );
};

export default Card;
