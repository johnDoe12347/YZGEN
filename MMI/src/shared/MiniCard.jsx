import React from "react";
import { cn } from "../utils";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";
import { motion } from "framer-motion";
import { fadeUpSlow } from "../animations";

const MiniCard = ({
  className,
  icon,
  title,
  text,
  className2,
  index,
  icons,
  delay,
}) => {
  return (
    <motion.div
      variants={fadeUpSlow(delay)}
      initial="hidden"
      whileInView="show"
      className={cn(
        "py-5 px-10 bg-white hover:bg-gradient-to-b from-purple-200 to-purple-300 group border border-gray-100 rounded-lg shadow-lg ",
        className,
      )}>
      <div
        className={cn("flex  items-center gap-3 mb-4 flex-wrap", className2)}>
        <img
          src={icon ? getDriveImageUrl(icon) : icons[index % icons.length]}
          alt="MMI about services image"
        />
        <p className="text-xl font-bold group-hover:text-white">{title}</p>
      </div>
      <p className="text-gray-600 group-hover:text-white">{text}</p>
    </motion.div>
  );
};

export default MiniCard;
