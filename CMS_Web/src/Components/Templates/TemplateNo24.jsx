import React from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo24 = ({ blockData }) => {
  return (
    <div className="bg-nude pt-10 px-4 lg:px-0">
      <div className="cusContainer mx-auto flex flex-col justify-center items-center">
        <HeaderText text={blockData?.title} />
        <BodyText text={blockData?.short_description} className="text-center" />
        {/* <motion.p
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="uppercase font-semibold text-2xl"
          dangerouslySetInnerHTML={{
            __html: blockData?.title || "ORGANIZATION STRUCTURE",
          }}
        /> */}
        {/* <motion.p
          variants={fadeUp(0.2)}
          initial="hidden"
          whileInView="show"
          className="text-center text-sm md:text-lg mt-3 max-w-3xl"
          dangerouslySetInnerHTML={{
            __html: blockData?.short_description || "Governance Committees",
          }}
        /> */}

        {/* 1. Ensure motion.div has full width/display */}
        <motion.div
          variants={fadeUp(0.3)}
          initial="hidden"
          whileInView="show"
          className="w-full flex justify-center py-5">
          {/* 2. Force explicit width, height, and display on the image */}
          <img
            src={
              blockData?.featured_desktop_image_left ||
              blockData?.featured_desktop_image_right ||
              "leadersImg/graph.svg"
            }
            alt="Organization Structure"
            referrerPolicy="no-referrer"
            className=""
            // style={{ minWidth: "200px", minHeight: "150px" }}
          />
        </motion.div>
      </div>
    </div>
  );
};

export default TemplateNo24;
