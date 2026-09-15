import React from "react";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR, fadeUp } from "../animations";
import { text } from "framer-motion/client";
import { cn } from "../utils";

const BottomBanner = ({ children, title, text, className }) => {
  return (
    <div
      className={cn(
        "w-full h-[320px] bg-[url(/Rows.svg)] _radial-gradient(circle_at_center,_#ab56c6_0%,_#faf5ff_10%,_#fafbff_30%,_transparent_100%)]  xl:mt-0 px-4",
        className,
      )}>
      <div className="container mx-auto lg:px-20 h-full lg:flex-nowrap flex flex-col justify-center items-center overflow-x-hidden gap-5 ">
        <div className="">
          {/* <motion.p
            variants={fadeInFL(0, 3)}
            initial="hidden"
            whileInView="show"
            className="xl:text-5xl text-2xl  font-bold  text-white">
            {title}
          </motion.p> */}
          <p className="xl:text-[40px] text-[30px]  font-bold ">{title}</p>
          <motion.p
            variants={fadeUp(0.3)}
            initial="hidden"
            whileInView="show"
            className=" text-gray-500 text-center pt-5 text-lg  w-full">
            {text}
          </motion.p>
        </div>
        <motion.div
          variants={fadeInFR(0.3)}
          initial="hidden"
          whileInView="show">
          {children}
        </motion.div>
      </div>
    </div>
  );
};

export default BottomBanner;
