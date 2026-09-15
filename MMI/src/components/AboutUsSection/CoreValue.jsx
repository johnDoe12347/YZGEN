import React from "react";
import { useAboutData } from "../../store/useAboutData";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { fadeUp } from "../../animations";

const CoreValue = () => {
  const coreValueText = useAboutData((state) => state.coreValueText);
  const navigate = useNavigate();
  return (
    <>
      <div className="bg-[url('/AboutUsPageImg/CoreValueBg.svg')] bg-cover min-h-screen flex items-center overflow-hidden">
        <div className="w-full cusContainer flex items-center relative mx-auto md:px-10 lg:px-20 ">
          {/* LEFT CONTENT */}
          <div className="w-full xl:max-w-[40%] text-center lg:text-left px-5 md:px-0 z-10">
            <motion.h1
              variants={fadeUp(0.2)}
              initial="hidden"
              whileInView="show"
              className="text-white text-3xl md:text-4xl lg:text-5xl font-bold xl:leading-snug">
              Our <span className="text-blue">Core Value</span> for your
              Business
            </motion.h1>
            <motion.p
              variants={fadeUp(0.3)}
              initial="hidden"
              whileInView="show"
              className="text-white py-6 md:py-8 text-sm md:text-base">
              {coreValueText}
            </motion.p>
            <button
              onClick={() => navigate("/contact-us")}
              className="px-5 py-2 text-purple rounded-lg bg-white cursor-pointer">
              Contact Us
            </button>
          </div>

          {/* RIGHT IMG - Pinned strictly to the right edge */}
          <div className="absolute -right-70 top-1/2 mt-30 -translate-y-1/2 hidden xl:block w-4xl ">
            <img
              src="/AboutUsPageImg/OurCoreValue.svg"
              alt="MMI core value image"
              className="w-full h-auto object-contain"
            />
          </div>
        </div>
      </div>
    </>
  );
};

export default CoreValue;
