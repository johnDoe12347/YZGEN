import React from "react";
import { cn } from "../utils";
import { motion } from "framer-motion";
import { fadeInFR } from "../animations";

const MiniHeader = ({ image, children, className, classNameImg }) => {
  return (
    <>
      <motion.div
        variants={fadeInFR(0.2)}
        initial="hidden"
        whileInView="show"
        className={cn(
          "flex bg-white md:w-fit md:px-5  py-2 w-[200px] justify-center items-center",
          className,
        )}>
        {/* <img
          src={image}
          alt=""
          className={cn("", classNameImg)}
          style={{ width: "50px" }}
        /> */}
        <p className="pl-2 font-bold text-[12px] pt-1.5">{children}</p>
      </motion.div>
    </>
  );
};

export default MiniHeader;
