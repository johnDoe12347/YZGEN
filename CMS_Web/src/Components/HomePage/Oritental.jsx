import React from "react";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeUp, scaleUp } from "../../animation";
import { useTemplateApi3 } from "../../Hooks/useTemplateApi3";
const Oritental = () => {
  const { data: template3Data, isLoading, error } = useTemplateApi3(3);
  if (isLoading) return <div>Loading layout...</div>;
  if (error) return <div>Error loading data...</div>;
  if (!template3Data?.data);
  // console.log(template3Data);
  return (
    <>
      <motion.div className="flex flex-col lg:flex-row justify-center items-center overflow-hidden cusContainer mx-auto gap-6 lg:gap-10 px-6 lg:px-0 py-10 lg:py-0">
        {/* Left Side: Image Wrapper */}
        <motion.div
          variants={scaleUp()}
          initial="hidden"
          whileInView="show"
          className="w-full lg:w-1/2 p-4 lg:p-10 flex justify-center">
          <img
            src={
              template3Data?.data[0].featured_desktop_image_left
                ? template3Data?.data[0].featured_desktop_image_left
                : "homeImg/oritentalImg.png"
            }
            alt="Myanmar Oriental Bank"
            className="w-full h-auto max-w-md lg:max-w-none object-contain"
          />
        </motion.div>

        {/* Right Side: Text Content Wrapper */}
        <motion.div className="w-full lg:w-1/2 text-left">
          <motion.p
            variants={fadeUp(0.5)}
            initial="hidden"
            whileInView="show"
            p
            className="text-2xl text-dark-red uppercase  py-2 lg:py-4">
            {template3Data?.data[0].title}
          </motion.p>
          <motion.p
            variants={fadeUp(0.6)}
            initial="hidden"
            whileInView="show"
            className="text-sm md:text-base  text-gray-800 leading-relaxed">
            {template3Data?.data[0].short_description}
          </motion.p>

          <div className="mt-6 lg:mt-10">
            <RedButton text="View More" className="w-full sm:w-auto" />
          </div>
        </motion.div>
      </motion.div>
    </>
  );
};

export default Oritental;
