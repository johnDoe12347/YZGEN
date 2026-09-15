import React from "react";
import { cn } from "../../utils";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp, scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo26 = ({ blockData, className }) => {
  return (
    <section className="bg-nude py-12  px-4 sm:px-6 md:px-4 lg:px-0  overflow-hidden">
      <div
        className={cn(
          "cusContainer mx-auto flex flex-col md:flex-row items-center justify-between gap-8 md:gap-12 w-full",
          className,
        )}>
        {/* Left Side: Portrait Image (Desktop Left) */}
        <div className=" w-full flex justify-center order-1">
          <motion.div
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="relative overflow-hidden rounded-tl-xl rounded-tr-[80px] sm:rounded-tr-[100px] rounded-bl-[80px] sm:rounded-bl-[100px] rounded-br-xl w-full">
            <img
              src={
                blockData?.featured_desktop_image_left ||
                blockData?.featured_desktop_image_right ||
                " "
              }
              alt={"Chairman"}
              className="w-full h-full rounded-tl-xl rounded-tr-[80px] sm:rounded-tr-[100px] rounded-bl-[80px] sm:rounded-bl-[100px] rounded-br-xl"
            />
          </motion.div>
        </div>

        {/* Right Side: Message Content (Desktop Right) */}
        <div className=" w-full text-left order-2">
          {/* Quote Icon */}
          <motion.img
            variants={fadeInFR(0.1)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            src="aboutImg/messageIcon.svg"
            alt="message icon"
            className="mb-2 h-8 w-auto md:h-10"
          />

          {/* Heading */}
          <HeaderText text={blockData?.title} />
          <BodyText text={blockData?.content} />
          {/* <motion.h2
            variants={fadeInFR(0.2)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="text-2xl sm:text-3xl font-bold mb-4 md:mb-6"
            dangerouslySetInnerHTML={{ __html: blockData?.title }}></motion.h2> */}

          {/* Quote Text */}
          {/* <motion.p
            variants={fadeInFR(0.3)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="text-sm md:text-lg leading-relaxed mb-6 font-medium dynamic-content"
            dangerouslySetInnerHTML={{
              __html: blockData?.content,
            }}></motion.p> */}

          {/* Sign-off */}
          <div className="text-right mt-4">
            <BodyText text={blockData?.short_description} className="font-bold dynamic-content text-sm md:text-lg" />
            {/* <motion.p
              variants={fadeInFR(0.4)}
              initial="hidden"
              whileInView="show"
              viewport={{ once: true }}
              className="font-bold dynamic-content text-sm md:text-lg"
              dangerouslySetInnerHTML={{
                __html: blockData?.short_description,
              }}></motion.p> */}
          </div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo26;
