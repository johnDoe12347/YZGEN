import React from "react";
import Flex from "../shared/Flex";
import { motion } from "framer-motion";
import { fadeUp } from "../animations";

const Banner = ({ text, img, longtext }) => {
  return (
    <>
      <Flex
        className=" mx-auto h-[500px] top-0 bg-cover bg-center flex flex-col gap-4 justify-center items-center -mt-10 "
        style={{ backgroundImage: `url(${img})` }}>
        <motion.h1
          variants={fadeUp(0.3)}
          initial="hidden"
          whileInView="show"
          className="md:text-5xl text-3xl text-white font-bold text-center px-2">
          {text}
        </motion.h1>
        <p className="text-gray-100 text-lg text-center px-5">{longtext}</p>
      </Flex>
    </>
  );
};

export default Banner;
