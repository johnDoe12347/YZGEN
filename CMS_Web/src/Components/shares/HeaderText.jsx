import React from "react";
import { cn } from "../../utils";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";

const HeaderText = ({ className, text }) => {
  return (
    <motion.p
      variants={fadeUp(0.5)}
      initial="hidden"
      whileInView="show"
      className={cn(
        "text-3xl xl:text-4xl font-bold text-dark-red py-2 lg:py-4",
        className,
      )}
      dangerouslySetInnerHTML={{ __html: text }}></motion.p>
  );
};

export default HeaderText;
