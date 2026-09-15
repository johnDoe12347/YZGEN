import React from "react";
import { cn } from "../utils";
import { motion } from "framer-motion";
import { fadeUp } from "../animations";

const HeaderT = ({ className, children }) => {
  return (
    <>
      <motion.h1
        variants={fadeUp(0.3)}
        initial="hidden"
        whileInView="show"
        className={cn("text-color-1  md:text-xl text-sm font-bold", className)}>
        {children}
      </motion.h1>
    </>
  );
};

export default HeaderT;
