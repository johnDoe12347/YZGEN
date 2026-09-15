import React from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../animations";
import { Link } from "react-router-dom";
const IconComponent = ({ icon: Icon, delay, to }) => {
  return (
    <Link to={to} target="_blank">
      <motion.div
        variants={fadeUp(delay)}
        initial="hidden"
        whileInView="show"
        className=" rounded-full flex justify-center items-center  transition-colors cursor-pointer">
        <Icon className="text-white text-3xl hover:text-purple-100" />
      </motion.div>
    </Link>
  );
};

export default IconComponent;
