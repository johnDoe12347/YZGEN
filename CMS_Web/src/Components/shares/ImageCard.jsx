import React from "react";
import { motion } from "framer-motion";
import { scaleUp } from "../../animation";
import { cn } from "../../utils";

const ImageCard = ({ Img, className }) => {
  return (
    <motion.div
      variants={scaleUp()}
      initial="hidden"
      whileInView="show"
      className={cn(
        // Default container dimensions and rounded corners
        "w-full  lg:w-[550px] lg:h-[550px] flex justify-center items-center overflow-hidden rounded-3xl",
        className,
      )}>
      <img
        src={Img}
        alt="Myanmar Oriental Bank"
        className="w-full h-full object-cover rounded-3xl"
      />
    </motion.div>
  );
};

export default ImageCard;
