import React from "react";
import List from "../shares/List";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR } from "../../animation";
const listData = [
  "A definite and practical biometric login.",
  "Two-factor authentication for access and transaction security.",
  "Encryption system that protects data and information.",
];
export default function BusinessAwards() {
  return (
    <motion.div className="cusContainer mx-auto flex flex-col md:flex-row overflow-hidden justify-between items-center gap-10 md:gap-20 py-10 md:py-20 px-5 md:px-10">
      {/* Image Wrapper */}
      <motion.div
        variants={fadeInFL(0.5)}
        initial="hidden"
        whileInView="show"
        className="w-full md:w-1/2 max-w-md md:max-w-none">
        <img
          src="awardsImg/awardImg.png"
          alt="award image"
          className="w-full h-auto object-cover"
        />
      </motion.div>

      {/* Content Wrapper */}
      <motion.div
        variants={fadeInFR(0.5)}
        initial="hidden"
        whileInView="show"
        className="w-full md:w-1/2 text-center md:text-left">
        <p className="text-2xl md:text-3xl text-red-100 font-bold leading-snug md:leading-10">
          AWARD AND <br className="hidden md:inline" /> ACHIEVEMENT
        </p>
        <p className="py-5 md:py-10 text-gray-600">Loren loren loren loren</p>
        <div className="text-left inline-block md:block">
          <List listData={listData} />
        </div>

        <div className="mt-5">
          <RedButton text="View MOB Achievement" className="w-full md:w-auto" />
        </div>
      </motion.div>
    </motion.div>
  );
}
