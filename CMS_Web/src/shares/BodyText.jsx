import React from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../animation";
import { cn } from "../utils";

const BodyText = ({ text, className }) => {
  return (
    <div>
      <motion.p
        variants={fadeUp(0.6)}
        initial="hidden"
        whileInView="show"
        className={cn(
          "text-sm md:text-lg text-gray-800 leading-relaxed dynamic-content text-justify",
          className,
        )}
        dangerouslySetInnerHTML={{
          __html: text,
        }}></motion.p>
    </div>
  );
};

export default BodyText;
