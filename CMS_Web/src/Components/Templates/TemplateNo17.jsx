import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo17 = ({ blockData }) => {
  const displayImage =
    blockData?.featured_desktop_image_left ||
    blockData?.featured_desktop_image_right ||
    "/aboutImg/city.png";

  return (
    <div className="bg-nude max-h-screen 2xl:py-30 lg:py-20 py-10">
      <motion.div
        variants={fadeIn(0.1)}
        initial="hidden"
        whileInView="show"
        viewport={{ once: true }}
        className="cusContainer mx-auto px-5 flex flex-col md:flex-row items-center justify-between gap-10 md:gap-16">
        {/* Left Column: Text Content */}
        <div className="w-full md:w-1/2 flex flex-col justify-center">
          <HeaderText text={blockData.title} className="uppercase " />
          <BodyText text={blockData.short_description} />
          {/* {blockData?.title && (
            <motion.p
              variants={fadeInFL(0.1)}
              initial="hidden"
              whileInView="show"
              viewport={{ once: true }}
              className="text-3xl sm:text-4xl font-black py-4 leading-tight text-gray-900"
              dangerouslySetInnerHTML={{ __html: blockData.title }}
            />
          )} */}

          {/* {blockData?.short_description && (
            <motion.p
              variants={fadeInFL(0.3)}
              initial="hidden"
              whileInView="show"
              viewport={{ once: true }}
              className="font-medium text-sm sm:text-base lg:text-lg text-gray-800 leading-relaxed mt-2"
              dangerouslySetInnerHTML={{
                __html: blockData.short_description,
              }}
            />
          )} */}
        </div>

        {/* Right Column: Display Image */}
        <div className="w-full md:w-1/2 flex justify-center items-center">
          <motion.img
            variants={scaleUp(0.2)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            src={displayImage}
            alt="Featured visual"
            className="w-full max-h-[500px] object-cover rounded-2xl shadow-lg border border-gray-100"
          />
        </div>
      </motion.div>
    </div>
  );
};

export default TemplateNo17;
