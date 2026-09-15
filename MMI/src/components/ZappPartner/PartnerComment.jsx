import { ArrowBigLeft } from "lucide-react";
import React, { useState } from "react";
import { FaArrowAltCircleLeft } from "react-icons/fa";
import { IoMdArrowRoundBack, IoMdArrowRoundForward } from "react-icons/io";
import { usePartnerData } from "../../store/usePartnerData";
import { motion } from "framer-motion";
import { fadeUp } from "../../animations";

export default function PartnerComment({ mainTitle, partnerSayItems }) {
  const [currentIndex, setCurrentIndex] = useState(0);
  // Handle slide controls
  const handlePrev = () => {
    setCurrentIndex((prevIndex) =>
      prevIndex === 0 ? partnerSayItems.length - 3 : prevIndex - 1,
    );
  };

  const handleNext = () => {
    setCurrentIndex((prevIndex) =>
      prevIndex >= partnerSayItems.length - 3 ? 0 : prevIndex + 1,
    );
  };

  return (
    <div className="bg-[#00469b] pt-10 px-4  flex flex-col justify-center items-center font-sans overflow-hidden">
      <motion.h2
        variants={fadeUp(0.3)}
        initial="hidden"
        whileInView="show"
        className="text-white text-3xl md:text-4xl font-semibold mb-12 text-center">
        {mainTitle?.Title || "What Our Partners Say"}
      </motion.h2>
      {/* Carousel Wrapper */}
      <div className="relative flex items-center justify-center w-full max-w-6xl gap-4">
        {/* Left Arrow Button */}
        <button
          onClick={handlePrev}
          className="bg-gradient-to-b from-[#9d4edd] to-[#7b2cbf] text-white p-2 rounded-md hover:opacity-90 active:scale-95 transition-all focus:outline-none flex-shrink-0 z-10 mb-20">
          <IoMdArrowRoundBack />
        </button>

        {/* Viewport Window for Sliding Content */}
        <div className="w-full overflow-hidden px-2">
          {/* Moving Container */}
          <div
            className="flex gap-6 transition-transform duration-500 ease-out"
            style={{
              transform: `translateX(-${currentIndex * (100 / 3)}%)`,
            }}>
            {partnerSayItems.map((item, index) => (
              <motion.div
                variants={fadeUp(0.2 * index)}
                initial="hidden"
                whileInView="show"
                key={index}
                className="bg-white rounded-xl p-8 text-center shadow-lg flex flex-col justify-between min-h-[200px] relative w-full md:w-[calc(33.333%-16px)] flex-shrink-0 mb-20 backdrop-blur-4xl [--webkit-box-reflect:below_0px_linear-gradient(to_bottom,transparent_40%,rgba(255,255,255,0.15))]"
                style={{
                  WebkitBoxReflect:
                    "below 0px linear-gradient(to bottom, transparent 40%, rgba(255,255,255,0.15))",
                }}>
                {/* Quote Text */}
                <p className="text-gray-600 text-sm md:text-base leading-relaxed italic mb-6">
                  {item.Title}
                </p>
                {/* Author Info */}
                <div>
                  <h4 className="text-gray-900 font-bold text-sm">
                    {item.Text}
                  </h4>
                  <p className="text-gray-400 text-xs mt-0.5">
                    {item.Location}
                  </p>
                </div>
              </motion.div>
            ))}
          </div>
        </div>

        {/* Right Arrow Button */}
        <button
          onClick={handleNext}
          className="bg-gradient-to-b from-[#9d4edd] to-[#7b2cbf] text-white p-2 rounded-md hover:opacity-90 active:scale-95 transition-all focus:outline-none flex-shrink-0 z-10 mb-20">
          <IoMdArrowRoundForward />
        </button>
      </div>
    </div>
  );
}
